using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging.Abstractions;
using Preventivi.Core.Clienti;
using Preventivi.Data.Clienti;
using Xunit;

namespace Preventivi.Data.Tests.Clienti;

public sealed class ClientiImportazioneServiceTests
{
    [Theory]
    [InlineData("codice")] [InlineData("ragione")] [InlineData("iva")] [InlineData("fiscale")]
    [InlineData("indirizzo")] [InlineData("cap")] [InlineData("citta")] [InlineData("provincia")]
    [InlineData("telefono")] [InlineData("email")]
    [InlineData("codiceVuoto")] [InlineData("ragioneVuota")] [InlineData("riga")]
    public async Task DatiNonValidi_NonLeggeENonScriveNelDb(string campo)
    {
        var repo = new Repository(); var service = Servizio(repo); var r = Riga(campo);
        Assert.NotEmpty(await service.ValidaAsync([r])); Assert.Equal(0, repo.Validazioni);
        await Assert.ThrowsAsync<ClientiImportazioneException>(() => service.ApplicaAsync(Richiesta() with { Righe = [r] }));
        Assert.Equal(0, repo.Applicazioni);
    }

    [Theory]
    [InlineData(null)] [InlineData("")] [InlineData("a@b")]
    [InlineData("prova@example.it")] [InlineData("non-valida")] [InlineData("@example.it")]
    [InlineData("a@")] [InlineData("a@@b.it")] [InlineData("a\r@b.it")] [InlineData("a\n@b.it")]
    public async Task Email_UsaLaStessaValidazioneDellAnagrafica(string? email)
    {
        var errori = await Servizio(new()).ValidaAsync([Riga() with { Email = email }]);
        var atteso = !string.IsNullOrWhiteSpace(email) && !new EmailAddressAttribute().IsValid(email);
        Assert.Equal(atteso, errori.Any(e => e.Campo == "Email"));
    }

    [Fact]
    public async Task ValoriAlLimiteESoliCampiObbligatori_SonoValidi()
    {
        var repo = new Repository(); var service = Servizio(repo);
        Assert.Empty(await service.ValidaAsync([Riga()]));
        var massimo = Riga() with { CodiceCliente = new string('x', 30), RagioneSociale = new string('x', 150),
            PartitaIVA = new string('0', 20), CodiceFiscale = new string('x', 20), Indirizzo = new string('x', 150),
            CAP = new string('0', 10), Citta = new string('x', 100), Provincia = new string('x', 10),
            Telefono = new string('0', 50), Email = new string('x', 139) + "@example.it" };
        Assert.Empty(await service.ValidaAsync([massimo]));
    }

    [Fact]
    public async Task Valida_ConservaErroriDbPerCodiciPresenti()
    {
        var repo = new Repository { Errori = [new("Clienti", 2, "Codice", "Codice gia presente anche non attivo.")] };
        Assert.Single(await Servizio(repo).ValidaAsync([Riga()])); Assert.Equal(1, repo.Validazioni);
    }

    [Fact]
    public async Task Applica_ConservaTuttiIValoriEIdentita()
    {
        var repo = new Repository(); var richiesta = Richiesta() with { Righe = [Riga() with { PartitaIVA = "00123456789", CAP = "00100", Telefono = "0012345" }] };
        Assert.Equal(1, await Servizio(repo).ApplicaAsync(richiesta));
        Assert.Same(richiesta, repo.Richiesta); Assert.Equal("00100", repo.Richiesta!.Righe[0].CAP);
        Assert.Equal(0, repo.Validazioni); Assert.Equal(1, repo.Applicazioni);
    }

    [Theory]
    [InlineData("id")] [InlineData("nome")] [InlineData("estensione")] [InlineData("hash")] [InlineData("utente")] [InlineData("righe")]
    public async Task Applica_MetadatiInvalidi_NonScrive(string campo)
    {
        var r = Richiesta();
        r = campo switch { "id" => r with { IdImportazione = Guid.Empty }, "nome" => r with { NomeFile = "" },
            "estensione" => r with { NomeFile = "Dati.xls" }, "hash" => r with { ImprontaSha256 = new string('Z',64) },
            "utente" => r with { Utente = "" }, _ => r with { Righe = [] } };
        var repo = new Repository(); await Assert.ThrowsAsync<ClientiImportazioneException>(() => Servizio(repo).ApplicaAsync(r));
        Assert.Equal(0, repo.Applicazioni);
    }

    private static ClientiImportazioneService Servizio(Repository repo) => new(repo, NullLogger<ClientiImportazioneService>.Instance);
    private static ClientiImportazioneRequest Richiesta() => new(Guid.NewGuid(), "Clienti.xlsx", new string('A',64), "admin", [Riga()]);
    private static ClienteImportazioneRiga Riga(string campo = "")
    {
        var r = new ClienteImportazioneRiga(2,"0001","Prova",null,null,null,null,null,null,null,null);
        return campo switch { "codice" => r with { CodiceCliente = new string('x',31) }, "ragione" => r with { RagioneSociale = new string('x',151) },
            "iva" => r with { PartitaIVA = new string('x',21) }, "fiscale" => r with { CodiceFiscale = new string('x',21) },
            "indirizzo" => r with { Indirizzo = new string('x',151) }, "cap" => r with { CAP = new string('x',11) },
            "citta" => r with { Citta = new string('x',101) }, "provincia" => r with { Provincia = new string('x',11) },
            "telefono" => r with { Telefono = new string('x',51) }, "email" => r with { Email = new string('x',151) },
            "codiceVuoto" => r with { CodiceCliente = "" },
            "ragioneVuota" => r with { RagioneSociale = "" }, "riga" => r with { RigaExcel = 1 }, _ => r };
    }
    private sealed class Repository : IClientiImportazioneRepository
    {
        public int Validazioni, Applicazioni;
        public ClientiImportazioneRequest? Richiesta;
        public IReadOnlyList<ClientiImportazioneErrore> Errori = [];
        public Task<IReadOnlyList<ClientiImportazioneErrore>> ValidaAsync(IReadOnlyList<ClienteImportazioneRiga> righe, CancellationToken cancellationToken = default)
        { Validazioni++; return Task.FromResult(Errori); }
        public Task<int> ApplicaAsync(ClientiImportazioneRequest richiesta, CancellationToken cancellationToken = default)
        { Applicazioni++; Richiesta = richiesta; return Task.FromResult(richiesta.Righe.Count); }
    }
}
