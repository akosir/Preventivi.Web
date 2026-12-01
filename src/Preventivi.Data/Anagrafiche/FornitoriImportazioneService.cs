using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Preventivi.Core.Anagrafiche;

namespace Preventivi.Data.Anagrafiche;

public sealed class FornitoriImportazioneService(
    IFornitoriImportazioneRepository repository,
    ILogger<FornitoriImportazioneService> logger) : IFornitoriImportazioneService
{
    public async Task<IReadOnlyList<FornitoriImportazioneErrore>> ValidaAsync(
        IReadOnlyList<FornitoreImportazioneRiga> righe, CancellationToken cancellationToken = default)
    {
        var errori = ValidaLocalmente(righe);
        if (errori.Count == 0) errori.AddRange(await repository.ValidaAsync(righe, cancellationToken));
        return errori;
    }

    private static List<FornitoriImportazioneErrore> ValidaLocalmente(IReadOnlyList<FornitoreImportazioneRiga> righe)
    {
        var errori = new List<FornitoriImportazioneErrore>();
        if (righe.Count == 0) errori.Add(new("Fornitori", 0, "Righe", "Inserire almeno un fornitore."));
        foreach (var r in righe)
        {
            void Testo(string campo, string? valore, int massimo, bool obbligatorio)
            {
                if (obbligatorio && string.IsNullOrWhiteSpace(valore)) errori.Add(new("Fornitori", r.RigaExcel, campo, "Il valore e obbligatorio."));
                if (valore?.Length > massimo) errori.Add(new("Fornitori", r.RigaExcel, campo, $"Massimo {massimo} caratteri; il testo non viene troncato."));
            }
            if (r.RigaExcel is < 2 or > 1048576) errori.Add(new("Fornitori", r.RigaExcel, "Riga", "Numero riga non valido."));
            Testo("Codice", r.CodiceFornitore, 30, true);
            Testo("Ragione sociale", r.RagioneSociale, 150, true);
            Testo("Partita IVA", r.PartitaIVA, 20, false);
            Testo("Codice fiscale", r.CodiceFiscale, 20, false);
            Testo("Indirizzo", r.Indirizzo, 150, false);
            Testo("CAP", r.CAP, 10, false);
            Testo("Città", r.Citta, 100, false);
            Testo("Provincia", r.Provincia, 10, false);
            Testo("Telefono", r.Telefono, 50, false);
            Testo("Email", r.Email, 150, false);
            Testo("Referente", r.Referente, 100, false);
            if (!string.IsNullOrWhiteSpace(r.Email) && !new EmailAddressAttribute().IsValid(r.Email))
                errori.Add(new("Fornitori", r.RigaExcel, "Email", "Inserire un indirizzo email valido."));
        }
        return errori;
    }

    public async Task<int> ApplicaAsync(FornitoriImportazioneRequest richiesta, CancellationToken cancellationToken = default)
    {
        if (richiesta.IdImportazione == Guid.Empty || string.IsNullOrWhiteSpace(richiesta.NomeFile) || richiesta.NomeFile.Length > 260 ||
            !richiesta.NomeFile.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(richiesta.ImprontaSha256) || richiesta.ImprontaSha256.Length != 64 || !richiesta.ImprontaSha256.All(Uri.IsHexDigit) ||
            string.IsNullOrWhiteSpace(richiesta.Utente) || richiesta.Utente.Length > 256)
            throw new FornitoriImportazioneException("Dati di conferma non validi. Generare una nuova anteprima.");
        var errori = ValidaLocalmente(richiesta.Righe);
        if (errori.Count > 0) throw new FornitoriImportazioneException("I dati non sono piu validi. Generare una nuova anteprima e correggere gli errori.");
        try { return await repository.ApplicaAsync(richiesta, cancellationToken); }
        catch (SqlException e) when (e.Number is >= 55001 and <= 55009 or 2601 or 2627 or 1205)
        {
            logger.LogWarning(e, "Importazione fornitori {Id} rifiutata", richiesta.IdImportazione);
            throw new FornitoriImportazioneException(e.Number is >= 55001 and <= 55009 ? e.Message :
                "I dati sono cambiati durante l'importazione. Generare una nuova anteprima; nessun fornitore e stato importato.");
        }
    }
}
