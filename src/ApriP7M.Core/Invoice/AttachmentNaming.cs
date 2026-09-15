namespace ApriP7M.Core.Invoice;

/// <summary>
/// Ricava un nome file sicuro per un allegato incorporato. La FatturaPA riporta
/// <c>NomeAttachment</c> (spesso senza estensione) e <c>FormatoAttachment</c>
/// (testo libero, es. "PDF"): qui li combiniamo in un nome valido su Windows.
/// Funzione pura, così è testabile senza toccare il disco.
/// </summary>
public static class AttachmentNaming
{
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

        if (!Path.HasExtension(name))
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

        // Scarta eventuali componenti di percorso: teniamo solo il nome file.
        name = Path.GetFileName(name);

        foreach (var c in Path.GetInvalidFileNameChars())
        {
            name = name.Replace(c, '_');
        }

        // Windows non ammette nomi che finiscono con punto o spazio.
        name = name.Trim().TrimEnd('.', ' ');
        return name;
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
