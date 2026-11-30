using Microsoft.Extensions.Logging.Abstractions;
using Preventivi.Core.Anagrafiche;
using Preventivi.Data.Anagrafiche;
using Xunit;

namespace Preventivi.Data.Tests.Preventivi;

public sealed class LavorazioniImportazioneServiceTests
{
    [Theory]
    [InlineData("codice")] [InlineData("descrizione")] [InlineData("tipo")]
    [InlineData("costoNegativo")] [InlineData("setupNegativo")] [InlineData("pezzoNegativo")]
    [InlineData("costoGrande")] [InlineData("setupGrande")] [InlineData("pezzoGrande")]
    [InlineData("costoPrecisione")] [InlineData("setupPrecisione")] [InlineData("pezzoPrecisione")]
    [InlineData("fornitore")] [InlineData("note")] [InlineData("riga")]
    public async Task DatiNonValidi_NonLeggeENonScriveNelDb(string caso)
    {
        var repo = new Repository(); var service = Servizio(repo);
        Assert.NotEmpty(await service.ValidaAsync([Riga(caso)])); Assert.Equal(0, repo.Validazioni);
        await Assert.ThrowsAsync<LavorazioniImportazioneException>(() => service.ApplicaAsync(Richiesta(caso)));
        Assert.Equal(0, repo.Applicazioni);
    }

    [Fact]
    public async Task Valida_ConservaErroriDbPerDuplicatiOAnagrafiche()
    {
        var repo = new Repository { Errori = [new("Lavorazioni", 2, "Codice", "Codice gia presente anche non attivo.")] };
        Assert.Single(await Servizio(repo).ValidaAsync([Riga("")])); Assert.Equal(1, repo.Validazioni);
    }

    [Fact]
    public async Task Applica_ConservaIdentitaValoriEZero()
    {
        var repo = new Repository(); var richiesta = Richiesta("");
        Assert.Equal(1, await Servizio(repo).ApplicaAsync(richiesta));
        Assert.Same(richiesta, repo.Richiesta); Assert.Equal(0m, repo.Richiesta!.Righe[0].TempoSetupMinDefault);
        Assert.Equal(0, repo.Validazioni); Assert.Equal(1, repo.Applicazioni);
    }

    [Fact]
    public async Task Applica_MetadatiInvalidiONessunaRiga_NonScrive()
    {
        var repo = new Repository(); var service = Servizio(repo);
        await Assert.ThrowsAsync<LavorazioniImportazioneException>(() => service.ApplicaAsync(Richiesta("") with { IdImportazione = Guid.Empty }));
        await Assert.ThrowsAsync<LavorazioniImportazioneException>(() => service.ApplicaAsync(Richiesta("") with { Righe = [] }));
        Assert.Equal(0, repo.Applicazioni);
    }

    [Fact]
    public async Task ValoriAiLimiti_NonVengonoArrotondati()
    {
        var r = Riga("") with { CostoOrarioStandard = 99999999999999.9999m, TempoSetupMinDefault = 9999999999999999.99m, TempoPezzoMinDefault = 99999999999999.9999m, Descrizione = new string('x', 150), Note = new string('x', 500) };
        Assert.Empty(await Servizio(new()).ValidaAsync([r]));
    }

    [Fact]
    public async Task Fornitore_SegueFlagAcquistoAnchePerLavorazioneInterna()
    {
        var r = Riga("") with { InternaEsterna = "Interna", AcquistabileEsterna = true, CodiceFornitore = "F01" };
        Assert.Empty(await Servizio(new()).ValidaAsync([r]));
    }

    private static LavorazioniImportazioneService Servizio(Repository repo) => new(repo, NullLogger<LavorazioniImportazioneService>.Instance);
    private static LavorazioniImportazioneRequest Richiesta(string caso) => new(Guid.NewGuid(), "Lavorazioni.xlsx", new string('A', 64), "admin", [Riga(caso)]);
    private static LavorazioneImportazioneRiga Riga(string caso) => new(caso == "riga" ? 1 : 2,
        caso == "codice" ? new string('x', 51) : "0001", caso == "descrizione" ? new string('x', 151) : "Taglio",
        caso == "tipo" ? "libera" : "Interna",
        caso == "costoNegativo" ? -1 : caso == "costoGrande" ? 100000000000000m : caso == "costoPrecisione" ? 0.00001m : 0,
        caso == "setupNegativo" ? -1 : caso == "setupGrande" ? 10000000000000000m : caso == "setupPrecisione" ? 0.001m : 0,
        caso == "pezzoNegativo" ? -1 : caso == "pezzoGrande" ? 100000000000000m : caso == "pezzoPrecisione" ? 0.00001m : 0,
        false, caso == "fornitore" ? "F01" : null, caso == "note" ? new string('x', 501) : null);

    private sealed class Repository : ILavorazioniImportazioneRepository
    {
        public int Validazioni, Applicazioni;
        public LavorazioniImportazioneRequest? Richiesta;
        public IReadOnlyList<LavorazioniImportazioneErrore> Errori = [];
        public Task<IReadOnlyList<LavorazioniImportazioneErrore>> ValidaAsync(IReadOnlyList<LavorazioneImportazioneRiga> righe, CancellationToken cancellationToken = default)
        { Validazioni++; return Task.FromResult(Errori); }
        public Task<int> ApplicaAsync(LavorazioniImportazioneRequest richiesta, CancellationToken cancellationToken = default)
        { Applicazioni++; Richiesta = richiesta; return Task.FromResult(richiesta.Righe.Count); }
    }
}
