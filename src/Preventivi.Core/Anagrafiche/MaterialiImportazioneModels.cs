namespace Preventivi.Core.Anagrafiche;

public sealed record MaterialeImportazioneRiga(
    int RigaExcel, string CodiceMateriale, string Descrizione,
    string TipoMateriale, string CodiceUM, decimal CostoUnitario,
    bool GestitoAAcquisto, string? CodiceFornitore, string? Note);

public sealed record MaterialiImportazioneErrore(string Foglio, int RigaExcel, string Campo, string Messaggio);

public sealed record MaterialiImportazioneRequest(
    Guid IdImportazione, string NomeFile, string ImprontaSha256,
    string Utente, IReadOnlyList<MaterialeImportazioneRiga> Righe);

public sealed class MaterialiImportazioneException(string messaggio) : Exception(messaggio);

public interface IMaterialiImportazioneRepository
{
    Task<IReadOnlyList<MaterialiImportazioneErrore>> ValidaAsync(
        IReadOnlyList<MaterialeImportazioneRiga> righe, CancellationToken cancellationToken = default);
    Task<int> ApplicaAsync(MaterialiImportazioneRequest richiesta, CancellationToken cancellationToken = default);
}

public interface IMaterialiImportazioneService
{
    Task<IReadOnlyList<MaterialiImportazioneErrore>> ValidaAsync(
        IReadOnlyList<MaterialeImportazioneRiga> righe, CancellationToken cancellationToken = default);
    Task<int> ApplicaAsync(MaterialiImportazioneRequest richiesta, CancellationToken cancellationToken = default);
}
