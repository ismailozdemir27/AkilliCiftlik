using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Business.Degerleme;

/// <summary>
/// Hayvanın tahmini piyasa değerini hesaplayan soyut sınıf (çok biçimlilik / Strategy deseni).
/// Her kategori kendi fiyatlandırma mantığını uygular. Fiyatlar örnek amaçlıdır.
/// </summary>
public abstract class DegerHesaplayici
{
    /// <summary>Canlı kilogram fiyatı (₺).</summary>
    protected abstract decimal KgFiyati { get; }

    public virtual decimal Hesapla(Hayvan hayvan) =>
        Math.Round(hayvan.Agirlik * KgFiyati * YasKatsayisi(hayvan) * CinsiyetKatsayisi(hayvan), 0);

    protected virtual decimal YasKatsayisi(Hayvan h) => 1m;
    protected virtual decimal CinsiyetKatsayisi(Hayvan h) => 1m;
}

public class BuyukbasDegerHesaplayici : DegerHesaplayici
{
    protected override decimal KgFiyati => 320m;

    // Genç besi danaları daha değerli, yaşlı inekler daha ucuz.
    protected override decimal YasKatsayisi(Hayvan h) => h.YasAy switch
    {
        < 12 => 1.10m,
        < 36 => 1.00m,
        < 84 => 0.90m,
        _ => 0.75m
    };

    protected override decimal CinsiyetKatsayisi(Hayvan h) => h.Cinsiyet == Cinsiyet.Erkek ? 1.05m : 1.00m;
}

public class KucukbasDegerHesaplayici : DegerHesaplayici
{
    protected override decimal KgFiyati => 300m;

    protected override decimal YasKatsayisi(Hayvan h) => h.YasAy < 18 ? 1.10m : 1.00m;
}

/// <summary>Kanatlılar kilo değil adet üzerinden fiyatlanır: Hesapla() tamamen ezilir.</summary>
public class KanatliDegerHesaplayici : DegerHesaplayici
{
    protected override decimal KgFiyati => 0m;

    public override decimal Hesapla(Hayvan hayvan) => hayvan.YasAy < 6 ? 250m : 400m;
}

public static class DegerHesaplayiciFabrikasi
{
    private static readonly Dictionary<HayvanKategorisi, DegerHesaplayici> Hesaplayicilar = new()
    {
        [HayvanKategorisi.Buyukbas] = new BuyukbasDegerHesaplayici(),
        [HayvanKategorisi.Kucukbas] = new KucukbasDegerHesaplayici(),
        [HayvanKategorisi.Kanatli] = new KanatliDegerHesaplayici()
    };

    public static DegerHesaplayici Getir(HayvanKategorisi kategori) => Hesaplayicilar[kategori];

    /// <summary>Hayvanın Irk.Tur bilgisi yüklenmiş olmalıdır.</summary>
    public static decimal TahminiDeger(Hayvan h) =>
        h.Irk?.Tur is null ? 0 : Getir(h.Irk.Tur.Kategori).Hesapla(h);
}
