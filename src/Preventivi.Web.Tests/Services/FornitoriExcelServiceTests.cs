using System.IO.Compression;
using System.Xml.Linq;
using Preventivi.Web.Services;
using Xunit;

namespace Preventivi.Web.Tests.Services;

public sealed class FornitoriExcelServiceTests
{
    private static readonly XNamespace Ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

    [Fact]
    public void Modello_FoglioUnicoOperativoConTuttiICampiTestuali()
    {
        using var zip = new ZipArchive(new MemoryStream(new FornitoriExcelService().CreaModello()));
        var sheet = Xml(zip, "xl/worksheets/sheet2.xml");
        Assert.Equal(new[] { "Codice", "Ragione sociale", "Partita IVA", "Codice fiscale", "Indirizzo", "CAP", "Città", "Provincia", "Telefono", "Email", "Referente" }, sheet.Descendants(Ns + "row").First().Descendants(Ns + "t").Select(x => x.Value));
        Assert.Equal(new[] { "Istruzioni", "Fornitori" }, Xml(zip, "xl/workbook.xml").Descendants(Ns + "sheet").Select(x => (string)x.Attribute("name")!));
        Assert.Contains(Xml(zip, "xl/styles.xml").Descendants(Ns + "xf"), x => (string?)x.Attribute("numFmtId") == "49");
        Assert.Empty(sheet.Descendants(Ns + "f"));
    }

    [Fact]
    public void Modello_ApplicaFormatoTestoEsplicitoAllaPrimaRigaEAlleColonne()
    {
        using var zip = new ZipArchive(new MemoryStream(new FornitoriExcelService().CreaModello()));
        var styles = Xml(zip, "xl/styles.xml").Root!.Element(Ns + "cellXfs")!.Elements().ToArray();
        var sheet = Xml(zip, "xl/worksheets/sheet2.xml");
        var primaRiga = sheet.Descendants(Ns + "row").Single(x => (string?)x.Attribute("r") == "2");
        Assert.Equal(11, primaRiga.Elements(Ns + "c").Count());
        foreach (var indice in sheet.Descendants(Ns + "col").Select(x => (int)x.Attribute("style")!)
            .Concat(primaRiga.Elements(Ns + "c").Select(x => (int)x.Attribute("s")!)))
        {
            Assert.NotEqual(0, indice);
            Assert.Equal("49", (string?)styles[indice].Attribute("numFmtId"));
            Assert.Equal("1", (string?)styles[indice].Attribute("applyNumberFormat"));
        }
        Assert.False(new FornitoriExcelService().Analizza(new FornitoriExcelService().CreaModello()).Valida);
    }

    [Fact]
    public void Analizza_ConservaZeriInizialiETuttiICampi()
    {
        var risultato = new FornitoriExcelService().Analizza(FileConRighe(["0001", "Prova Srl", "00123456789", "000TEST", "Via Prova 1", "00100", "Roma", "RM", "0012345", "prova@example.it", "Mario"]));
        Assert.True(risultato.Valida);
        var r = Assert.Single(risultato.Righe);
        Assert.Equal("0001", r.CodiceFornitore); Assert.Equal("Prova Srl", r.RagioneSociale);
        Assert.Equal("00123456789", r.PartitaIVA); Assert.Equal("000TEST", r.CodiceFiscale);
        Assert.Equal("00100", r.CAP); Assert.Equal("0012345", r.Telefono);
        Assert.Equal("Via Prova 1", r.Indirizzo); Assert.Equal("Roma", r.Citta); Assert.Equal("RM", r.Provincia);
        Assert.Equal("prova@example.it", r.Email); Assert.Equal("Mario", r.Referente);
    }

    [Fact]
    public void Analizza_CampiFacoltativiVuotiDiventanoNull()
    {
        var r = Assert.Single(new FornitoriExcelService().Analizza(FileConRighe(["F01", "Prova"])).Righe);
        Assert.Null(r.PartitaIVA); Assert.Null(r.CodiceFiscale); Assert.Null(r.Indirizzo); Assert.Null(r.CAP);
        Assert.Null(r.Citta); Assert.Null(r.Provincia); Assert.Null(r.Telefono); Assert.Null(r.Email); Assert.Null(r.Referente);
    }

    [Theory]
    [InlineData("A1")] [InlineData("A2")] [InlineData("J2")]
    public void Analizza_RifiutaFormuleAncheNelleIntestazioni(string cella)
    {
        var file = Modifica(FileConRighe(["0001", "Prova"]), doc =>
            doc.Descendants(Ns + "c").Single(x => (string?)x.Attribute("r") == cella).Add(new XElement(Ns + "f", "1+1")));
        Assert.False(new FornitoriExcelService().Analizza(file).Valida);
    }

    [Theory]
    [InlineData("duplicata")] [InlineData("sconosciuta")]
    public void Analizza_RifiutaIntestazioniErrate(string caso)
    {
        var file = Modifica(FileConRighe(["0001", "Prova"]), doc =>
            doc.Descendants(Ns + "c").Single(x => (string?)x.Attribute("r") == "B1").Descendants(Ns + "t").Single().Value = caso == "duplicata" ? "Codice" : "Sconosciuta");
        Assert.False(new FornitoriExcelService().Analizza(file).Valida);
    }

    [Theory]
    [InlineData(0)] [InlineData(10)] [InlineData(2097153)]
    public void Analizza_FileNonValido(int dimensione) => Assert.False(new FornitoriExcelService().Analizza(new byte[dimensione]).Valida);

    public static byte[] FileConRighe(params string[][] righe) => Modifica(new FornitoriExcelService().CreaModello(), doc =>
    {
        var data = doc.Descendants(Ns + "sheetData").Single();
        data.Elements().Skip(1).Remove();
        for (var i = 0; i < righe.Length; i++)
            data.Add(new XElement(Ns + "row", new XAttribute("r", i + 2), Enumerable.Range(0, 11).Select(c =>
                new XElement(Ns + "c", new XAttribute("r", $"{(char)('A' + c)}{i + 2}"), new XAttribute("t", "inlineStr"),
                    new XElement(Ns + "is", new XElement(Ns + "t", c < righe[i].Length ? righe[i][c] : ""))))));
    });
    private static byte[] Modifica(byte[] file, Action<XDocument> azione)
    {
        using var output = new MemoryStream(); output.Write(file);
        using (var zip = new ZipArchive(output, ZipArchiveMode.Update, true))
        {
            var doc = Xml(zip, "xl/worksheets/sheet2.xml"); azione(doc);
            zip.GetEntry("xl/worksheets/sheet2.xml")!.Delete(); using var s = zip.CreateEntry("xl/worksheets/sheet2.xml").Open(); doc.Save(s);
        }
        return output.ToArray();
    }
    private static XDocument Xml(ZipArchive zip, string path) { using var s = zip.GetEntry(path)!.Open(); return XDocument.Load(s); }
}
