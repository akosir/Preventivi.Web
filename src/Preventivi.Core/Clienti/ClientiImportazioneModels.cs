namespace Preventivi.Core.Clienti;

public sealed record ClienteImportazioneRiga(
    int RigaExcel, string CodiceCliente, string RagioneSociale,
    string? PartitaIVA, string? CodiceFiscale, string? Indirizzo, string? CAP,
    string? Citta, string? Provincia, string? Telefono, string? Email);

public sealed record ClientiImportazioneErrore(string Foglio, int RigaExcel, string Campo, string Messaggio);

public sealed record ClientiImportazioneRequest(
    Guid IdImportazione, string NomeFile, string ImprontaSha256,
    string Utente, IReadOnlyList<ClienteImportazioneRiga> Righe);

public sealed class ClientiImportazioneException(string messaggio) : Exception(messaggio);

public interface IClientiImportazioneRepository
{
    Task<IReadOnlyList<ClientiImportazioneErrore>> ValidaAsync(
        IReadOnlyList<ClienteImportazioneRiga> righe, CancellationToken cancellationToken = default);
    Task<int> ApplicaAsync(ClientiImportazioneRequest richiesta, CancellationToken cancellationToken = default);
}

public interface IClientiImportazioneService
{
    Task<IReadOnlyList<ClientiImportazioneErrore>> ValidaAsync(
        IReadOnlyList<ClienteImportazioneRiga> righe, CancellationToken cancellationToken = default);
    Task<int> ApplicaAsync(ClientiImportazioneRequest richiesta, CancellationToken cancellationToken = default);
}
