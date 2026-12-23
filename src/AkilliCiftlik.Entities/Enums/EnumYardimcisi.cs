using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace AkilliCiftlik.Entities.Enums;

public static class EnumYardimcisi
{
    /// <summary>Enum değerinin [Display] adını döndürür; yoksa değerin kendi adını.</summary>
    public static string Aciklama(this Enum deger)
    {
        var alan = deger.GetType().GetField(deger.ToString());
        return alan?.GetCustomAttribute<DisplayAttribute>()?.Name ?? deger.ToString();
    }

    /// <summary>Enum'un tüm değerlerini (değer, açıklama) çiftleri olarak döndürür.</summary>
    public static IEnumerable<(TEnum Deger, string Aciklama)> Degerler<TEnum>() where TEnum : struct, Enum =>
        Enum.GetValues<TEnum>().Select(d => (d, d.Aciklama()));
}
