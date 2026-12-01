namespace Preventivi.Core.Anagrafiche;

public sealed record FornitoreImportazioneRiga(
    int RigaExcel, string CodiceFornitore, string RagioneSociale,
    string? PartitaIVA, string? CodiceFiscale, string? Indirizzo, string? CAP,
    string? Citta, string? Provincia, string? Telefono, string? Email, string? Referente);

public sealed record FornitoriImportazioneErrore(string Foglio, int RigaExcel, string Campo, string Messaggio);

public sealed record FornitoriImportazioneRequest(
    Guid IdImportazione, string NomeFile, string ImprontaSha256,
    string Utente, IReadOnlyList<FornitoreImportazioneRiga> Righe);

public sealed class FornitoriImportazioneException(string messaggio) : Exception(messaggio);

public interface IFornitoriImportazioneRepository
{
    Task<IReadOnlyList<FornitoriImportazioneErrore>> ValidaAsync(
        IReadOnlyList<FornitoreImportazioneRiga> righe, CancellationToken cancellationToken = default);
    Task<int> ApplicaAsync(FornitoriImportazioneRequest richiesta, CancellationToken cancellationToken = default);
}

public interface IFornitoriImportazioneService
{
    Task<IReadOnlyList<FornitoriImportazioneErrore>> ValidaAsync(
        IReadOnlyList<FornitoreImportazioneRiga> righe, CancellationToken cancellationToken = default);
    Task<int> ApplicaAsync(FornitoriImportazioneRequest richiesta, CancellationToken cancellationToken = default);
}
