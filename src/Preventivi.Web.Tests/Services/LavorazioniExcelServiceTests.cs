using System.IO.Compression;
using System.Xml.Linq;
using Preventivi.Web.Services;
using Xunit;

namespace Preventivi.Web.Tests.Services;

public sealed class LavorazioniExcelServiceTests
{
    private static readonly XNamespace Ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

    [Fact]
    public void Modello_UnSoloFoglioOperativoETreMenuConFornitoriAttivi()
    {
        var file = new LavorazioniExcelService().CreaModello([
            new() { CodiceFornitore = "F01", RagioneSociale = "Fornitore attivo", Attivo = true },
            new() { CodiceFornitore = "ESCLUSO", Attivo = false }]);
        using var zip = new ZipArchive(new MemoryStream(file));
        var sheet = Xml(zip, "xl/worksheets/sheet2.xml");
        Assert.Equal(new[] { "Codice", "Descrizione", "Interna/Esterna", "Costo orario", "Setup min", "Tempo pezzo min", "Acquistabile esternamente", "Fornitore", "Note" }, sheet.Descendants(Ns + "t").Select(x => x.Value));
        Assert.Equal(3, sheet.Descendants(Ns + "dataValidation").Count());
        Assert.Equal(3, Xml(zip, "xl/workbook.xml").Descendants(Ns + "definedName").Count());
        var fornitori = Xml(zip, "xl/worksheets/sheet3.xml").ToString();
        Assert.Contains("F01", fornitori); Assert.DoesNotContain("ESCLUSO", fornitori);
        Assert.Empty(sheet.Descendants(Ns + "f"));
    }

    [Theory]
    [InlineData("0", "0", "0", "No")]
    [InlineData("30,1234", "2,25", "0,1234", "Sì")]
    [InlineData("30.1234", "2.25", "0.1234", "Si")]
    public void Analizza_PreservaCodiciENumeriSenzaDefault(string costo, string setup, string pezzo, string acquisto)
    {
        var risultato = new LavorazioniExcelService().Analizza(FileConRighe(["0001", "Taglio", "Esterna", costo, setup, pezzo, acquisto, "", "Nota"]));
        Assert.True(risultato.Valida);
        var r = Assert.Single(risultato.Righe);
        Assert.Equal("0001", r.CodiceLavorazione); Assert.Equal("Esterna", r.InternaEsterna);
        Assert.Equal(costo == "0" ? 0 : 30.1234m, r.CostoOrarioStandard);
        Assert.Equal(setup == "0" ? 0 : 2.25m, r.TempoSetupMinDefault);
        Assert.Equal(pezzo == "0" ? 0 : 0.1234m, r.TempoPezzoMinDefault);
        Assert.Equal(acquisto != "No", r.AcquistabileEsterna); Assert.Equal("Nota", r.Note);
    }

    [Theory]
    [InlineData("", "0", "0", "No")]
    [InlineData("0", "", "0", "No")]
    [InlineData("0", "0", "", "No")]
    [InlineData("0", "0", "0", "")]
    [InlineData("0", "0", "0", "forse")]
    [InlineData("1.234,56", "0", "0", "Si")]
    [InlineData("testo", "0", "0", "Si")]
    [InlineData("0.12345", "0", "0", "No")]
    [InlineData("0", "1.234", "0", "No")]
    [InlineData("0", "0", "0.12345", "No")]
    [InlineData("0.00000000000000000000000000001", "0", "0", "No")]
    public void Analizza_RifiutaVuotiErroriEArrotondamenti(string costo, string setup, string pezzo, string acquisto)
    {
        Assert.False(new LavorazioniExcelService().Analizza(FileConRighe(["L01", "Taglio", "Interna", costo, setup, pezzo, acquisto])).Valida);
    }

    [Fact]
    public void Analizza_RifiutaFormulaOperativa()
    {
        using var output = new MemoryStream(); output.Write(FileConRighe(["L01", "Taglio", "Interna", "0", "0", "0", "No"]));
        using (var zip = new ZipArchive(output, ZipArchiveMode.Update, true))
        {
            var doc = Xml(zip, "xl/worksheets/sheet2.xml");
            doc.Descendants(Ns + "c").Single(x => (string?)x.Attribute("r") == "D2").Add(new XElement(Ns + "f", "1+1"));
            zip.GetEntry("xl/worksheets/sheet2.xml")!.Delete(); using var s = zip.CreateEntry("xl/worksheets/sheet2.xml").Open(); doc.Save(s);
        }
        Assert.False(new LavorazioniExcelService().Analizza(output.ToArray()).Valida);
    }

    [Theory]
    [InlineData(0)] [InlineData(10)] [InlineData(2097153)]
    public void Analizza_FileNonValido(int lunghezza) => Assert.False(new LavorazioniExcelService().Analizza(new byte[lunghezza]).Valida);

    public static byte[] FileConRighe(params string[][] righe)
    {
        using var output = new MemoryStream(); output.Write(new LavorazioniExcelService().CreaModello([]));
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
