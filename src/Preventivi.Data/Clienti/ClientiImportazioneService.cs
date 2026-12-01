using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Preventivi.Core.Clienti;

namespace Preventivi.Data.Clienti;

public sealed class ClientiImportazioneService(
    IClientiImportazioneRepository repository,
    ILogger<ClientiImportazioneService> logger) : IClientiImportazioneService
{
    public async Task<IReadOnlyList<ClientiImportazioneErrore>> ValidaAsync(
        IReadOnlyList<ClienteImportazioneRiga> righe, CancellationToken cancellationToken = default)
    {
        var errori = ValidaLocalmente(righe);
        if (errori.Count == 0) errori.AddRange(await repository.ValidaAsync(righe, cancellationToken));
        return errori;
    }

    private static List<ClientiImportazioneErrore> ValidaLocalmente(IReadOnlyList<ClienteImportazioneRiga> righe)
    {
        var errori = new List<ClientiImportazioneErrore>();
        if (righe.Count == 0) errori.Add(new("Clienti", 0, "Righe", "Inserire almeno un cliente."));
        foreach (var r in righe)
        {
            void Testo(string campo, string? valore, int massimo, bool obbligatorio)
            {
                if (obbligatorio && string.IsNullOrWhiteSpace(valore)) errori.Add(new("Clienti", r.RigaExcel, campo, "Il valore e obbligatorio."));
                if (valore?.Length > massimo) errori.Add(new("Clienti", r.RigaExcel, campo, $"Massimo {massimo} caratteri; il testo non viene troncato."));
            }
            if (r.RigaExcel is < 2 or > 1048576) errori.Add(new("Clienti", r.RigaExcel, "Riga", "Numero riga non valido."));
            Testo("Codice", r.CodiceCliente, 30, true);
            Testo("Ragione sociale", r.RagioneSociale, 150, true);
            Testo("Partita IVA", r.PartitaIVA, 20, false);
            Testo("Codice fiscale", r.CodiceFiscale, 20, false);
            Testo("Indirizzo", r.Indirizzo, 150, false);
            Testo("CAP", r.CAP, 10, false);
            Testo("Città", r.Citta, 100, false);
            Testo("Provincia", r.Provincia, 10, false);
            Testo("Telefono", r.Telefono, 50, false);
            Testo("Email", r.Email, 150, false);
            if (!string.IsNullOrWhiteSpace(r.Email) && !new EmailAddressAttribute().IsValid(r.Email))
                errori.Add(new("Clienti", r.RigaExcel, "Email", "Inserire un indirizzo email valido."));
        }
        return errori;
    }

    public async Task<int> ApplicaAsync(ClientiImportazioneRequest richiesta, CancellationToken cancellationToken = default)
    {
        if (richiesta.IdImportazione == Guid.Empty || string.IsNullOrWhiteSpace(richiesta.NomeFile) || richiesta.NomeFile.Length > 260 ||
            !richiesta.NomeFile.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(richiesta.ImprontaSha256) || richiesta.ImprontaSha256.Length != 64 || !richiesta.ImprontaSha256.All(Uri.IsHexDigit) ||
            string.IsNullOrWhiteSpace(richiesta.Utente) || richiesta.Utente.Length > 256)
            throw new ClientiImportazioneException("Dati di conferma non validi. Generare una nuova anteprima.");
        var errori = ValidaLocalmente(richiesta.Righe);
        if (errori.Count > 0) throw new ClientiImportazioneException("I dati non sono piu validi. Generare una nuova anteprima e correggere gli errori.");
        try { return await repository.ApplicaAsync(richiesta, cancellationToken); }
        catch (SqlException e) when (e.Number is >= 55101 and <= 55109 or 2601 or 2627 or 1205)
        {
            logger.LogWarning(e, "Importazione clienti {Id} rifiutata", richiesta.IdImportazione);
            throw new ClientiImportazioneException(e.Number is >= 55101 and <= 55109 ? e.Message :
                "I dati sono cambiati durante l'importazione. Generare una nuova anteprima; nessun cliente e stato importato.");
        }
    }
}
