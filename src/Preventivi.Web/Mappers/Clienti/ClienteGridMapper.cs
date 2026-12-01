using Preventivi.Core.Clienti;
using Preventivi.Web.UI.Common.DataGrid;

namespace Preventivi.Web.Mappers.Clienti;

public static class ClienteGridMapper
{
    public static DataGridModel ToGrid(
        IReadOnlyList<ClienteListItem> clienti)
    {
        return new DataGridModel
        {
            TitoloVuoto = "Nessun cliente trovato",

            MessaggioVuoto =
                "Non sono presenti clienti che corrispondono ai criteri di ricerca.",

            Colonne =
            [
                new()
                {
                    Chiave = "codice",
                    Titolo = "Codice",
                    CssClass = "text-nowrap"
                },

                new()
                {
                    Chiave = "ragioneSociale",
                    Titolo = "Ragione sociale",
                    CssClass = "text-break"
                },

                new()
                {
                    Chiave = "partitaIva",
                    Titolo = "Partita IVA",
                    CssClass = "text-nowrap"
                },

                new()
                {
                    Chiave = "citta",
                    Titolo = "Città"
                },

                new()
                {
                    Chiave = "telefono",
                    Titolo = "Telefono",
                    CssClass = "text-nowrap"
                },

                new()
                {
                    Chiave = "email",
                    Titolo = "Email",
                    CssClass = "text-break"
                },

                new()
                {
                    Chiave = "stato",
                    Titolo = "Stato",
                    CssClass = "text-nowrap"
                }
            ],

            Righe = clienti
                .Select(cliente =>
                    new DataGridRowModel
                    {
                        Id = $"cliente-{cliente.IdCliente}",

                        Celle =
                            new Dictionary<string, DataGridCellModel>
                            {
                                ["codice"] = new()
                                {
                                    Testo = cliente.CodiceCliente
                                },

                                ["ragioneSociale"] = new()
                                {
                                    Testo = cliente.RagioneSociale
                                },

                                ["partitaIva"] = new()
                                {
                                    Testo = cliente.PartitaIVA ?? ""
                                },

                                ["citta"] = new()
                                {
                                    Testo = cliente.Citta ?? ""
                                },

                                ["telefono"] = new()
                                {
                                    Testo = cliente.Telefono ?? ""
                                },

                                ["email"] = new()
                                {
                                    Testo = cliente.Email ?? ""
                                },

                                ["stato"] = new()
                                {
                                    Testo =
                                        cliente.Attivo
                                            ? "Attivo"
                                            : "Non attivo",

                                    BadgeVariante =
                                        cliente.Attivo
                                            ? "successo"
                                            : "neutro"
                                }
                            },

                        Azioni =
                                [
                                    new()
                                    {
                                        Testo = "Apri",
                                        Url = $"/Clienti/Dettaglio?IdCliente={cliente.IdCliente}",
                                        Variante = "secondary"
                                    },

                                    new()
                                    {
                                        Testo = "Disattiva",
                                        Url = $"/Clienti/Disattiva?IdCliente={cliente.IdCliente}",
                                        Variante = "danger"
                                    }
                                ]
                    })
                .ToList()
        };
    }
}
