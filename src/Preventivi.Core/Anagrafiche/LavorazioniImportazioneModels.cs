namespace Preventivi.Core.Anagrafiche;

public sealed record LavorazioneImportazioneRiga(
    int RigaExcel, string CodiceLavorazione, string Descrizione,
    string InternaEsterna, decimal CostoOrarioStandard, decimal TempoSetupMinDefault,
    decimal TempoPezzoMinDefault, bool AcquistabileEsterna, string? CodiceFornitore, string? Note);

public sealed record LavorazioniImportazioneErrore(string Foglio, int RigaExcel, string Campo, string Messaggio);

public sealed record LavorazioniImportazioneRequest(
    Guid IdImportazione, string NomeFile, string ImprontaSha256,
    string Utente, IReadOnlyList<LavorazioneImportazioneRiga> Righe);

public sealed class LavorazioniImportazioneException(string messaggio) : Exception(messaggio);

public interface ILavorazioniImportazioneRepository
{
    Task<IReadOnlyList<LavorazioniImportazioneErrore>> ValidaAsync(
        IReadOnlyList<LavorazioneImportazioneRiga> righe, CancellationToken cancellationToken = default);
    Task<int> ApplicaAsync(LavorazioniImportazioneRequest richiesta, CancellationToken cancellationToken = default);
}

public interface ILavorazioniImportazioneService
{
    Task<IReadOnlyList<LavorazioniImportazioneErrore>> ValidaAsync(
        IReadOnlyList<LavorazioneImportazioneRiga> righe, CancellationToken cancellationToken = default);
    Task<int> ApplicaAsync(LavorazioniImportazioneRequest richiesta, CancellationToken cancellationToken = default);
}
