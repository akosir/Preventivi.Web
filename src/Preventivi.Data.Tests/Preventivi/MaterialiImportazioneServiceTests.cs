using Microsoft.Extensions.Logging.Abstractions;
using Preventivi.Core.Anagrafiche;
using Preventivi.Data.Anagrafiche;
using Xunit;

namespace Preventivi.Data.Tests.Preventivi;

public sealed class MaterialiImportazioneServiceTests
{
    [Theory]
    [InlineData("codice")] [InlineData("descrizione")] [InlineData("um")] [InlineData("tipo")]
    [InlineData("costoNegativo")] [InlineData("costoGrande")] [InlineData("precisione")]
    [InlineData("fornitore")] [InlineData("note")] [InlineData("riga")]
    public async Task Valida_DatiNonValidi_NonInterrogaIlDb(string caso)
    {
        var repo = new Repository(); var service = Servizio(repo);
        var errori = await service.ValidaAsync([Riga(caso)]);
        Assert.NotEmpty(errori); Assert.Equal(0, repo.Validazioni);
        await Assert.ThrowsAsync<MaterialiImportazioneException>(() => service.ApplicaAsync(Richiesta(caso)));
        Assert.Equal(0, repo.Applicazioni);
    }

    [Fact]
    public async Task Valida_DuplicatiENonAttivi_UsaErroriSql()
    {
        var repo = new Repository { Errori = [new("Materiali", 2, "Codice", "Codice gia presente anche se non attivo.")] };
        Assert.Single(await Servizio(repo).ValidaAsync([Riga("")]));
        Assert.Equal(1, repo.Validazioni);
    }

    [Fact]
    public async Task Applica_ConservaContestoEZero_EAffidaLaRivalidazioneAllaTransazione()
    {
        var repo = new Repository(); var richiesta = Richiesta("");
        Assert.Equal(1, await Servizio(repo).ApplicaAsync(richiesta));
        Assert.Same(richiesta, repo.Richiesta); Assert.Equal(0m, repo.Richiesta!.Righe[0].CostoUnitario);
        Assert.Equal(0, repo.Validazioni); Assert.Equal(1, repo.Applicazioni);
    }

    [Fact]
    public async Task Applica_MetadatiInvalidiONessunaRiga_NonScrive()
    {
        var repo = new Repository(); var service = Servizio(repo);
        await Assert.ThrowsAsync<MaterialiImportazioneException>(() => service.ApplicaAsync(Richiesta("") with { IdImportazione = Guid.Empty }));
        await Assert.ThrowsAsync<MaterialiImportazioneException>(() => service.ApplicaAsync(Richiesta("") with { Righe = [] }));
        Assert.Equal(0, repo.Applicazioni);
    }

    private static MaterialiImportazioneService Servizio(Repository repo) => new(repo, NullLogger<MaterialiImportazioneService>.Instance);
    private static MaterialiImportazioneRequest Richiesta(string caso) => new(Guid.NewGuid(), "Materiali.xlsx", new string('A', 64), "admin", [Riga(caso)]);
    private static MaterialeImportazioneRiga Riga(string caso) => new(caso == "riga" ? 1 : 2,
        caso == "codice" ? new string('x', 51) : "0001", caso == "descrizione" ? "" : "Carta",
        caso == "tipo" ? "libero" : "Accessorio", caso == "um" ? new string('x', 11) : "PZ",
        caso == "costoNegativo" ? -1 : caso == "costoGrande" ? 100000000000000m : caso == "precisione" ? 0.00001m : 0,
        false, caso == "fornitore" ? "F01" : null, caso == "note" ? new string('x', 501) : null);

    private sealed class Repository : IMaterialiImportazioneRepository
    {
        public int Validazioni, Applicazioni;
        public MaterialiImportazioneRequest? Richiesta;
        public IReadOnlyList<MaterialiImportazioneErrore> Errori = [];
        public Task<IReadOnlyList<MaterialiImportazioneErrore>> ValidaAsync(IReadOnlyList<MaterialeImportazioneRiga> righe, CancellationToken cancellationToken = default)
        { Validazioni++; return Task.FromResult(Errori); }
        public Task<int> ApplicaAsync(MaterialiImportazioneRequest richiesta, CancellationToken cancellationToken = default)
        { Applicazioni++; Richiesta = richiesta; return Task.FromResult(richiesta.Righe.Count); }
    }
}
