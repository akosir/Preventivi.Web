using System.IO.Compression;
using System.Xml.Linq;
using Preventivi.Web.Services;
using Xunit;

namespace Preventivi.Web.Tests.Services;

public sealed class MaterialiExcelServiceTests
{
    private static readonly XNamespace Ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

    [Fact]
    public void Modello_UsaMenuSuCodiciENonIncludeInattivi()
    {
        var file = new MaterialiExcelService().CreaModello(
            [new() { CodiceUM = "PZ", Descrizione = "Pezzi", Attivo = true }, new() { CodiceUM = "NONATTIVA", Attivo = false }],
            [new() { CodiceFornitore = "F01", RagioneSociale = "Fornitore", Attivo = true }, new() { CodiceFornitore = "ESCLUSO", Attivo = false }]);
        using var zip = new ZipArchive(new MemoryStream(file));
        var sheet = Xml(zip, "xl/worksheets/sheet2.xml");
        Assert.Equal(new[] { "Codice", "Descrizione", "Tipo materiale", "UM", "Costo unitario", "Gestione acquisto", "Fornitore", "Note" }, sheet.Descendants(Ns + "t").Select(x => x.Value));
        Assert.Equal(4, sheet.Descendants(Ns + "dataValidation").Count());
        Assert.Equal(4, Xml(zip, "xl/workbook.xml").Descendants(Ns + "definedName").Count());
        Assert.Contains("PZ", Xml(zip, "xl/worksheets/sheet3.xml").ToString());
        Assert.DoesNotContain("NONATTIVA", Xml(zip, "xl/worksheets/sheet3.xml").ToString());
        Assert.DoesNotContain("ESCLUSO", Xml(zip, "xl/worksheets/sheet4.xml").ToString());
        Assert.Empty(sheet.Descendants(Ns + "f"));
    }

    [Theory]
    [InlineData("0", "No", false, 0)]
    [InlineData("1,2500", "Si", true, 1.25)]
    [InlineData("1.25", "Sì", true, 1.25)]
    public void Analizza_PreservaCodiciZeroEImportiItaliani(string costo, string acquisto, bool atteso, decimal importo)
    {
        var risultato = new MaterialiExcelService().Analizza(FileConRighe(["0001", "Carta", "Materia prima", "PZ", costo, acquisto, "", "Nota"]));
        Assert.True(risultato.Valida);
        var r = Assert.Single(risultato.Righe);
        Assert.Equal("0001", r.CodiceMateriale); Assert.Equal("MateriaPrima", r.TipoMateriale);
        Assert.Equal(importo, r.CostoUnitario); Assert.Equal(atteso, r.GestitoAAcquisto); Assert.Equal("Nota", r.Note);
    }

    [Theory]
    [InlineData("", "Si")]
    [InlineData("1.234,56", "Si")]
    [InlineData("testo", "Si")]
    [InlineData("0", "")]
    [InlineData("0", "forse")]
    public void Analizza_ValoriAmbiguiONonCompilati_NonSonoDefault(string costo, string acquisto)
    {
        var risultato = new MaterialiExcelService().Analizza(FileConRighe(["M01", "Carta", "Accessorio", "PZ", costo, acquisto]));
        Assert.False(risultato.Valida); Assert.All(risultato.Errori, e => Assert.Equal("Materiali", e.Foglio));
    }

    [Fact]
    public void Analizza_RifiutaFormuleOperative()
    {
        var file = FileConRighe(["M01", "Carta", "Accessorio", "PZ", "0", "No"]);
        using var output = new MemoryStream(); output.Write(file);
        using (var zip = new ZipArchive(output, ZipArchiveMode.Update, true))
        {
            var doc = Xml(zip, "xl/worksheets/sheet2.xml");
            doc.Descendants(Ns + "c").Single(x => (string?)x.Attribute("r") == "E2").Add(new XElement(Ns + "f", "1+1"));
            zip.GetEntry("xl/worksheets/sheet2.xml")!.Delete(); using var s = zip.CreateEntry("xl/worksheets/sheet2.xml").Open(); doc.Save(s);
        }
        Assert.False(new MaterialiExcelService().Analizza(output.ToArray()).Valida);
    }

    [Theory]
    [InlineData(0)] [InlineData(10)] [InlineData(2097153)]
    public void Analizza_FileNonValido(int lunghezza) => Assert.False(new MaterialiExcelService().Analizza(new byte[lunghezza]).Valida);

    public static byte[] FileConRighe(params string[][] righe)
    {
        using var output = new MemoryStream(); output.Write(new MaterialiExcelService().CreaModello([], []));
        using (var zip = new ZipArchive(output, ZipArchiveMode.Update, true))
        {
            var doc = Xml(zip, "xl/worksheets/sheet2.xml");
            var data = doc.Descendants(Ns + "sheetData").Single();
            for (var i = 0; i < righe.Length; i++)
                data.Add(new XElement(Ns + "row", new XAttribute("r", i + 2), righe[i].Select((v, c) =>
                    new XElement(Ns + "c", new XAttribute("r", $"{(char)('A' + c)}{i + 2}"), new XAttribute("t", "inlineStr"), new XElement(Ns + "is", new XElement(Ns + "t", v))))));
            zip.GetEntry("xl/worksheets/sheet2.xml")!.Delete(); using var s = zip.CreateEntry("xl/worksheets/sheet2.xml").Open(); doc.Save(s);
        }
        return output.ToArray();
    }
    private static XDocument Xml(ZipArchive zip, string path) { using var s = zip.GetEntry(path)!.Open(); return XDocument.Load(s); }
}
