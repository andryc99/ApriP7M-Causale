using ApriP7M.Core.Invoice;
using Xunit;

namespace ApriP7M.Core.Tests;

public class AttachmentNamingTests
{
    [Fact]
    public void KeepsNameWhenExtensionPresent()
    {
        var att = new EmbeddedAttachment { FileName = "report.xlsx", Format = "XLSX" };
        Assert.Equal("report.xlsx", AttachmentNaming.SafeFileName(att));
    }

    [Fact]
    public void AppendsExtensionFromFormatWhenMissing()
    {
        var att = new EmbeddedAttachment { FileName = "documento", Format = "PDF" };
        Assert.Equal("documento.pdf", AttachmentNaming.SafeFileName(att));
    }

    [Fact]
    public void FallsBackToGenericNameWhenEmpty()
    {
        var att = new EmbeddedAttachment { FileName = "", Format = "pdf" };
        Assert.Equal("allegato.pdf", AttachmentNaming.SafeFileName(att));
    }

    [Fact]
    public void UsesIndexInFallbackNameForMultiple()
    {
        var att = new EmbeddedAttachment { FileName = "   ", Format = "xml" };
        Assert.Equal("allegato-2.xml", AttachmentNaming.SafeFileName(att, index: 2));
    }

    [Fact]
    public void ReplacesInvalidCharacters()
    {
        var att = new EmbeddedAttachment { FileName = "fat:tura*2026?.pdf", Format = "PDF" };
        var name = AttachmentNaming.SafeFileName(att);
        Assert.DoesNotContain(':', name);
        Assert.DoesNotContain('*', name);
        Assert.DoesNotContain('?', name);
        Assert.EndsWith(".pdf", name);
    }

    [Fact]
    public void StripsPathComponents()
    {
        var att = new EmbeddedAttachment { FileName = @"..\..\segreto\dati.pdf", Format = "PDF" };
        Assert.Equal("dati.pdf", AttachmentNaming.SafeFileName(att));
    }

    [Fact]
    public void IgnoresImplausibleFormat()
    {
        // FormatoAttachment è testo libero: una descrizione non è un'estensione.
        var att = new EmbeddedAttachment { FileName = "nota", Format = "documento allegato" };
        Assert.Equal("nota", AttachmentNaming.SafeFileName(att));
    }
}
