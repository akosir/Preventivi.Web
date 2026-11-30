using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Preventivi.Core.Anagrafiche;

namespace Preventivi.Data.Anagrafiche;

public sealed class LavorazioniImportazioneService(
    ILavorazioniImportazioneRepository repository,
    ILogger<LavorazioniImportazioneService> logger) : ILavorazioniImportazioneService
{
    public async Task<IReadOnlyList<LavorazioniImportazioneErrore>> ValidaAsync(
        IReadOnlyList<LavorazioneImportazioneRiga> righe, CancellationToken cancellationToken = default)
    {
        var errori = ValidaLocalmente(righe);
        if (errori.Count == 0) errori.AddRange(await repository.ValidaAsync(righe, cancellationToken));
        return errori;
    }

    private static List<LavorazioniImportazioneErrore> ValidaLocalmente(IReadOnlyList<LavorazioneImportazioneRiga> righe)
    {
        var errori = new List<LavorazioniImportazioneErrore>();
        if (righe.Count == 0) errori.Add(new("Lavorazioni", 0, "Righe", "Inserire almeno una lavorazione."));
        foreach (var r in righe)
        {
            void Testo(string campo, string? valore, int massimo, bool obbligatorio)
            {
                if (obbligatorio && string.IsNullOrWhiteSpace(valore)) errori.Add(new("Lavorazioni", r.RigaExcel, campo, "Il valore e obbligatorio."));
                if (valore?.Length > massimo) errori.Add(new("Lavorazioni", r.RigaExcel, campo, $"Massimo {massimo} caratteri; il testo non viene troncato."));
            }
            if (r.RigaExcel is < 2 or > 1048576) errori.Add(new("Lavorazioni", r.RigaExcel, "Riga", "Numero riga non valido."));
            Testo("Codice", r.CodiceLavorazione, 50, true);
            Testo("Descrizione", r.Descrizione, 150, true);
            Testo("Fornitore", r.CodiceFornitore, 30, false);
            Testo("Note", r.Note, 500, false);
            if (r.InternaEsterna is not ("Interna" or "Esterna"))
                errori.Add(new("Lavorazioni", r.RigaExcel, "Interna/Esterna", "Selezionare Interna oppure Esterna."));
            Numero("Costo orario", r.CostoOrarioStandard, 99999999999999.9999m, 4);
            Numero("Setup min", r.TempoSetupMinDefault, 9999999999999999.99m, 2);
            Numero("Tempo pezzo min", r.TempoPezzoMinDefault, 99999999999999.9999m, 4);
            void Numero(string campo, decimal valore, decimal massimo, int decimali)
            {
                if (valore < 0 || valore > massimo || decimal.Round(valore, decimali) != valore)
                    errori.Add(new("Lavorazioni", r.RigaExcel, campo, $"Valore non negativo, massimo {massimo} e {decimali} decimali, senza arrotondamenti."));
            }
            if (!r.AcquistabileEsterna && !string.IsNullOrWhiteSpace(r.CodiceFornitore))
                errori.Add(new("Lavorazioni", r.RigaExcel, "Fornitore", "Il fornitore e ammesso solo con acquisto esterno Si."));
        }
        return errori;
    }

    public async Task<int> ApplicaAsync(LavorazioniImportazioneRequest richiesta, CancellationToken cancellationToken = default)
    {
        if (richiesta.IdImportazione == Guid.Empty || string.IsNullOrWhiteSpace(richiesta.NomeFile) || richiesta.NomeFile.Length > 260 ||
            !richiesta.NomeFile.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(richiesta.ImprontaSha256) || richiesta.ImprontaSha256.Length != 64 || !richiesta.ImprontaSha256.All(Uri.IsHexDigit) ||
            string.IsNullOrWhiteSpace(richiesta.Utente) || richiesta.Utente.Length > 256)
            throw new LavorazioniImportazioneException("Dati di conferma non validi. Generare una nuova anteprima.");
        var errori = ValidaLocalmente(richiesta.Righe);
        if (errori.Count > 0) throw new LavorazioniImportazioneException("I dati non sono piu validi. Generare una nuova anteprima e correggere gli errori.");
        try { return await repository.ApplicaAsync(richiesta, cancellationToken); }
        catch (SqlException e) when (e.Number is >= 54901 and <= 54909 or 2601 or 2627 or 1205)
        {
            logger.LogWarning(e, "Importazione lavorazioni {Id} rifiutata", richiesta.IdImportazione);
            throw new LavorazioniImportazioneException(e.Number is >= 54901 and <= 54909 ? e.Message :
                "I dati sono cambiati durante l'importazione. Generare una nuova anteprima; nessuna lavorazione e stata importata.");
        }
    }
}
