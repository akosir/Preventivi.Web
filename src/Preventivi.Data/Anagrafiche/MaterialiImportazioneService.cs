using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Preventivi.Core.Anagrafiche;

namespace Preventivi.Data.Anagrafiche;

public sealed class MaterialiImportazioneService(
    IMaterialiImportazioneRepository repository,
    ILogger<MaterialiImportazioneService> logger) : IMaterialiImportazioneService
{
    public async Task<IReadOnlyList<MaterialiImportazioneErrore>> ValidaAsync(
        IReadOnlyList<MaterialeImportazioneRiga> righe, CancellationToken cancellationToken = default)
    {
        var errori = ValidaLocalmente(righe);
        if (errori.Count == 0) errori.AddRange(await repository.ValidaAsync(righe, cancellationToken));
        return errori;
    }

    private static List<MaterialiImportazioneErrore> ValidaLocalmente(IReadOnlyList<MaterialeImportazioneRiga> righe)
    {
        var errori = new List<MaterialiImportazioneErrore>();
        if (righe.Count == 0) errori.Add(new("Materiali", 0, "Righe", "Inserire almeno un materiale."));
        foreach (var r in righe)
        {
            void Testo(string campo, string? valore, int massimo, bool obbligatorio)
            {
                if (obbligatorio && string.IsNullOrWhiteSpace(valore)) errori.Add(new("Materiali", r.RigaExcel, campo, "Il valore e obbligatorio."));
                if (valore?.Length > massimo) errori.Add(new("Materiali", r.RigaExcel, campo, $"Massimo {massimo} caratteri; il testo non viene troncato."));
            }
            if (r.RigaExcel is < 2 or > 1048576) errori.Add(new("Materiali", r.RigaExcel, "Riga", "Numero riga non valido."));
            Testo("Codice", r.CodiceMateriale, 50, true);
            Testo("Descrizione", r.Descrizione, 200, true);
            Testo("UM", r.CodiceUM, 10, true);
            Testo("Fornitore", r.CodiceFornitore, 30, false);
            Testo("Note", r.Note, 500, false);
            if (!new[] { "MateriaPrima", "Accessorio", "Semilavorato" }.Contains(r.TipoMateriale))
                errori.Add(new("Materiali", r.RigaExcel, "Tipo materiale", "Selezionare un tipo materiale valido."));
            if (r.CostoUnitario < 0 || r.CostoUnitario > 99999999999999.9999m || decimal.Round(r.CostoUnitario, 4) != r.CostoUnitario)
                errori.Add(new("Materiali", r.RigaExcel, "Costo unitario", "Costo non negativo, massimo 14 cifre intere e 4 decimali, senza arrotondamenti."));
            if (!r.GestitoAAcquisto && !string.IsNullOrWhiteSpace(r.CodiceFornitore))
                errori.Add(new("Materiali", r.RigaExcel, "Fornitore", "Il fornitore e ammesso solo con gestione acquisto Si."));
        }
        return errori;
    }

    public async Task<int> ApplicaAsync(MaterialiImportazioneRequest richiesta, CancellationToken cancellationToken = default)
    {
        if (richiesta.IdImportazione == Guid.Empty || string.IsNullOrWhiteSpace(richiesta.NomeFile) || richiesta.NomeFile.Length > 260 ||
            !richiesta.NomeFile.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(richiesta.ImprontaSha256) || richiesta.ImprontaSha256.Length != 64 || !richiesta.ImprontaSha256.All(Uri.IsHexDigit) ||
            string.IsNullOrWhiteSpace(richiesta.Utente) || richiesta.Utente.Length > 256)
            throw new MaterialiImportazioneException("Dati di conferma non validi. Generare una nuova anteprima.");
        var errori = ValidaLocalmente(richiesta.Righe);
        if (errori.Count > 0) throw new MaterialiImportazioneException("I dati non sono piu validi. Generare una nuova anteprima e correggere gli errori.");
        try { return await repository.ApplicaAsync(richiesta, cancellationToken); }
        catch (SqlException e) when (e.Number is >= 54801 and <= 54809 or 2601 or 2627 or 1205)
        {
            logger.LogWarning(e, "Importazione materiali {Id} rifiutata", richiesta.IdImportazione);
            throw new MaterialiImportazioneException(e.Number is >= 54801 and <= 54809 ? e.Message :
                "I dati sono cambiati durante l'importazione. Generare una nuova anteprima; nessun materiale e stato importato.");
        }
    }
}
