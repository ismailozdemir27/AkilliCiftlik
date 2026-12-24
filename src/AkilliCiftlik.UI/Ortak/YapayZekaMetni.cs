using System.Text.RegularExpressions;

namespace AkilliCiftlik.UI.Ortak;

/// <summary>Yapay zeka yanıtındaki Markdown işaretlerini (**, #, *) düz metin kutusunda okunur hale getirir.</summary>
public static class YapayZekaMetni
{
    public static string Duzelt(string metin)
    {
        metin = metin.Replace("\r\n", "\n").Replace("**", "");
        metin = Regex.Replace(metin, @"^#+\s*", "", RegexOptions.Multiline);
        metin = Regex.Replace(metin, @"^([ \t]*)[*+-][ \t]+", m => (m.Groups[1].Length > 0 ? "    " : "") + "• ", RegexOptions.Multiline);
        return metin.Replace("\n", Environment.NewLine);
    }
}
