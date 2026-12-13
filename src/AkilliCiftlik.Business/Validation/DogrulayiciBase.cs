using AkilliCiftlik.Business.Exceptions;
using AkilliCiftlik.Entities.Abstract;

namespace AkilliCiftlik.Business.Validation;

public interface IDogrulayici<in T> where T : BaseEntity
{
    void Dogrula(T varlik);
}

/// <summary>
/// Şablon metot deseni: Dogrula() akışı sabittir, kuralları alt sınıflar KurallariUygula() ile belirler.
/// </summary>
public abstract class DogrulayiciBase<T> : IDogrulayici<T> where T : BaseEntity
{
    public void Dogrula(T varlik)
    {
        ArgumentNullException.ThrowIfNull(varlik);
        var hatalar = new List<string>();
        KurallariUygula(varlik, hatalar);
        if (hatalar.Count > 0)
            throw new DogrulamaException(hatalar);
    }

    protected abstract void KurallariUygula(T varlik, List<string> hatalar);

    // --- Alt sınıfların ortak kullandığı yardımcı kurallar ---
    protected static void Zorunlu(string? deger, string alanAdi, List<string> hatalar)
    {
        if (string.IsNullOrWhiteSpace(deger))
            hatalar.Add($"{alanAdi} boş bırakılamaz.");
    }

    protected static void EnFazla(string? deger, int uzunluk, string alanAdi, List<string> hatalar)
    {
        if (deger is not null && deger.Length > uzunluk)
            hatalar.Add($"{alanAdi} en fazla {uzunluk} karakter olabilir.");
    }

    protected static void Secilmeli(int id, string alanAdi, List<string> hatalar)
    {
        if (id <= 0)
            hatalar.Add($"{alanAdi} seçilmelidir.");
    }

    protected static void Telefon(string? deger, string alanAdi, List<string> hatalar)
    {
        if (string.IsNullOrWhiteSpace(deger)) return;
        var rakamlar = deger.Count(char.IsDigit);
        if (rakamlar < 10 || rakamlar > 12)
            hatalar.Add($"{alanAdi} geçerli bir telefon numarası olmalıdır.");
    }
}
