using System.Text;

namespace ApriP7M.Core.Invoice;

/// <summary>
/// Ricava un nome file sicuro per un allegato incorporato. La FatturaPA riporta
/// <c>NomeAttachment</c> (spesso senza estensione) e <c>FormatoAttachment</c>
/// (testo libero, es. "PDF"): qui li combiniamo in un nome valido su Windows.
/// Funzione pura e <b>indipendente dall'OS</b> (i test della Core girano anche
/// su Linux): applichiamo sempre le regole dei nomi file di Windows, perché è
/// lì che l'app salva.
/// </summary>
public static class AttachmentNaming
{
    // Caratteri non ammessi nei nomi file di Windows (fissi, non quelli dell'OS
    // che esegue il codice: così il risultato è deterministico ovunque).
    private const string InvalidChars = "<>:\"/\\|?*";

    /// <param name="index">
    /// Posizione (1-based) usata solo per dare un nome di ripiego quando
    /// l'allegato non ne ha uno. Con più allegati evita nomi identici.
    /// </param>
    public static string SafeFileName(EmbeddedAttachment attachment, int index = 0)
    {
        ArgumentNullException.ThrowIfNull(attachment);

        var name = Sanitize(attachment.FileName);
        if (string.IsNullOrEmpty(name))
        {
            name = index > 0 ? $"allegato-{index}" : "allegato";
        }

        if (!HasExtension(name))
        {
            var ext = NormalizeFormat(attachment.Format);
            if (ext is not null)
            {
                name += "." + ext;
            }
        }

        return name;
    }

    private static string Sanitize(string? raw)
    {
        var name = (raw ?? string.Empty).Trim();
        if (name.Length == 0)
        {
            return string.Empty;
        }

        // Teniamo solo l'ultimo segmento del percorso, trattando sia "/" sia "\"
        // come separatori a prescindere dall'OS.
        var separator = name.LastIndexOfAny(['/', '\\']);
        if (separator >= 0)
        {
            name = name[(separator + 1)..];
        }

        var builder = new StringBuilder(name.Length);
        foreach (var c in name)
        {
            builder.Append(c < ' ' || InvalidChars.Contains(c) ? '_' : c);
        }

        // Windows non ammette nomi che finiscono con punto o spazio.
        return builder.ToString().Trim().TrimEnd('.', ' ');
    }

    private static bool HasExtension(string name)
    {
        var dot = name.LastIndexOf('.');
        return dot > 0 && dot < name.Length - 1;
    }

    private static string? NormalizeFormat(string? format)
    {
        if (string.IsNullOrWhiteSpace(format))
        {
            return null;
        }

        var ext = format.Trim().TrimStart('.').ToLowerInvariant();

        // FormatoAttachment è testo libero: accettiamo solo estensioni plausibili
        // (poche lettere/cifre), non descrizioni o MIME type con separatori.
        if (ext.Length is < 1 or > 5 || !ext.All(char.IsLetterOrDigit))
        {
            return null;
        }

        return ext;
    }
}
