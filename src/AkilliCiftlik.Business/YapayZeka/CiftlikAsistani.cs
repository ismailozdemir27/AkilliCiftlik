using AkilliCiftlik.Business.Degerleme;
using AkilliCiftlik.Business.Raporlama;
using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;

namespace AkilliCiftlik.Business.YapayZeka;

/// <summary>
/// Uygulamanın yapay zeka özellikleri. Veritabanındaki gerçek verileri isteme (prompt) ekleyerek
/// yapay zekanın çiftliğe özel, anlamlı yanıtlar üretmesini sağlar.
/// </summary>
public class CiftlikAsistani
{
    private readonly IYapayZekaServisi _yz;
    private readonly List<SohbetMesaji> _sohbetGecmisi = new();

    private const string TemelTalimat =
        "Sen 'Akıllı Çiftlik' adlı çiftlik yönetim yazılımının yapay zeka asistanısın. " +
        "Türkçe, kısa, net ve pratik cevaplar ver. Gerektiğinde madde işaretleri kullan. " +
        "Sağlıkla ilgili konularda kesin teşhis koyma; ciddi durumlarda mutlaka veteriner hekime danışılmasını öner.";

    public CiftlikAsistani(IYapayZekaServisi? yz = null) => _yz = yz ?? YapayZekaFabrikasi.Olustur();

    public string SaglayiciAdi => _yz.SaglayiciAdi;

    /// <summary>1) Pazar ilanı için satış metni yazar.</summary>
    public Task<string> IlanAciklamasiYazAsync(Hayvan h, IEnumerable<SaglikKaydi> saglik, decimal fiyat, CancellationToken iptal = default)
    {
        var saglikMetni = string.Join("; ", saglik.Select(s => $"{s.Tarih:dd.MM.yyyy} {s.IslemTuru.Aciklama()}: {s.Aciklama}"));
        var istek =
            $"Aşağıdaki hayvan için canlı hayvan pazarında yayınlanacak bir satış ilanı açıklaması yaz.\n" +
            $"- Tür/Irk: {h.Irk?.Tur?.Ad} / {h.Irk?.Ad}\n- Cinsiyet: {h.Cinsiyet.Aciklama()}\n- Yaş: {h.YasAy} ay\n" +
            $"- Ağırlık: {h.Agirlik:0} kg\n- Fiyat: {fiyat:0} TL\n- Sağlık geçmişi: {(saglikMetni.Length == 0 ? "kayıt yok" : saglikMetni)}\n" +
            $"- Notlar: {h.Notlar ?? "-"}\n\n" +
            "Kurallar: 3-5 cümle, güven veren ve dürüst bir dil, abartılı ifade ve emoji yok, " +
            "bilinmeyen bilgi uydurma. Sadece açıklama metnini döndür.";
        return TekSeferlikAsync(istek, iptal);
    }

    /// <summary>2) Süt verimi kayıtlarını yorumlar, düşüş varsa olası nedenleri belirtir.</summary>
    public Task<string> SutVerimiAnalizEtAsync(Hayvan h, IEnumerable<SutKaydi> sut, IEnumerable<SaglikKaydi> saglik, CancellationToken iptal = default)
    {
        var sutMetni = string.Join("\n", sut.OrderBy(s => s.Tarih).Select(s => $"{s.Tarih:dd.MM.yyyy}: {s.MiktarLitre:0.0} L"));
        var saglikMetni = string.Join("\n", saglik.Select(s => $"{s.Tarih:dd.MM.yyyy} {s.IslemTuru.Aciklama()}: {s.Aciklama}"));
        var istek =
            $"{h.KupeNo} küpe numaralı {h.YasAy} aylık {h.Irk?.Ad} ({h.Irk?.Tur?.Ad}) hayvanın süt verimini analiz et.\n\n" +
            $"Günlük süt kayıtları:\n{sutMetni}\n\nSağlık kayıtları:\n{(saglikMetni.Length == 0 ? "yok" : saglikMetni)}\n\n" +
            "Şunları ver: 1) Genel eğilim (artış/düşüş, ortalama), 2) Dikkat çeken değişimler ve sağlık kayıtlarıyla olası ilişkisi, " +
            "3) Çiftçiye 2-3 somut öneri.";
        return TekSeferlikAsync(istek, iptal);
    }

    /// <summary>3) Belirtilere göre ön değerlendirme yapar (teşhis değil).</summary>
    public Task<string> SaglikDanisAsync(Hayvan h, string belirtiler, IEnumerable<SaglikKaydi> gecmis, CancellationToken iptal = default)
    {
        var gecmisMetni = string.Join("\n", gecmis.Select(s => $"{s.Tarih:dd.MM.yyyy} {s.IslemTuru.Aciklama()}: {s.Aciklama}"));
        var istek =
            $"Hayvan: {h.Irk?.Tur?.Ad} / {h.Irk?.Ad}, {h.Cinsiyet.Aciklama()}, {h.YasAy} aylık, {h.Agirlik:0} kg.\n" +
            $"Sağlık geçmişi:\n{(gecmisMetni.Length == 0 ? "kayıt yok" : gecmisMetni)}\n\n" +
            $"Çiftçinin gözlemlediği belirtiler: {belirtiler}\n\n" +
            "Şunları ver: 1) Olası nedenler (en olasıdan başlayarak), 2) Aciliyet seviyesi (düşük/orta/yüksek) ve gerekçesi, " +
            "3) Veteriner gelene kadar yapılabilecekler. Kesin teşhis koymadığını belirt.";
        return TekSeferlikAsync(istek, iptal);
    }

    /// <summary>
    /// 4) Doğal dille soru-cevap. Çiftliğin güncel verileri her soruda bağlam olarak gönderilir;
    /// böylece "Hangi hayvanların aşısı yaklaşıyor?" gibi sorular gerçek verilerle cevaplanır.
    /// </summary>
    public async Task<string> SorAsync(string soru, CancellationToken iptal = default)
    {
        var talimat = TemelTalimat +
            "\n\nKullanıcının çiftliğine ait GÜNCEL VERİLER aşağıdadır. Soruları bu verilere dayanarak cevapla; " +
            "verilerde olmayan bilgiyi uydurma, 'kayıtlarda yok' de. Yalnızca Türkçe yaz. " +
            "Yalnızca soruyla ilgili başlığı kullan, sayıları ve isimleri aynen aktar. " +
            "Süt verimi düşen hayvanı söylerken kaç litreden kaç litreye düştüğünü yaz; " +
            "verimi normal olan hayvana 'düştü' deme.\n\n" + new OzetServisi().MetinOzeti();

        _sohbetGecmisi.Add(new SohbetMesaji(true, soru));
        try
        {
            var yanit = await _yz.YanitAlAsync(talimat, _sohbetGecmisi, iptal);
            _sohbetGecmisi.Add(new SohbetMesaji(false, yanit));
            return yanit;
        }
        catch
        {
            _sohbetGecmisi.RemoveAt(_sohbetGecmisi.Count - 1); // başarısız soruyu geçmişten çıkar
            throw;
        }
    }

    public void SohbetiTemizle() => _sohbetGecmisi.Clear();

    private Task<string> TekSeferlikAsync(string istek, CancellationToken iptal) =>
        _yz.YanitAlAsync(TemelTalimat, new[] { new SohbetMesaji(true, istek) }, iptal);
}
