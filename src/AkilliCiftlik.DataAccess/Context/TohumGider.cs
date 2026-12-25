using AkilliCiftlik.Entities.Concrete;
using AkilliCiftlik.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace AkilliCiftlik.DataAccess.Context;

/// <summary>Eylül - Aralık 2026 için örnek giderler (demo için).</summary>
internal static class TohumGider
{
    public static void Ekle(ModelBuilder mb)
    {
        var olusturma = new DateTime(2026, 12, 25);
        var giderler = new List<Gider>();

        void G(int ciftlik, GiderTuru tur, DateTime tarih, decimal tutar, string aciklama, int? hayvan = null) =>
            giderler.Add(new Gider
            {
                Id = giderler.Count + 1, CiftlikId = ciftlik, HayvanId = hayvan, Tur = tur, Tarih = tarih,
                Tutar = tutar, Aciklama = aciklama, OlusturmaTarihi = olusturma
            });

        // Her ay tekrarlanan, çiftliğin geneline ait giderler
        for (var ay = 9; ay <= 12; ay++)
        {
            var artis = (ay - 9) * 400;
            G(1, GiderTuru.Yem, new(2026, ay, 5), 13500 + artis, "Aylık kaba ve kesif yem");
            G(2, GiderTuru.Yem, new(2026, ay, 6), 12000 + artis, "Aylık besi yemi");
            G(3, GiderTuru.Yem, new(2026, ay, 7), 17500 + artis, "Aylık süt yemi");
            G(3, GiderTuru.Iscilik, new(2026, ay, 10), 16000, "Sağım ve bakım işçiliği");
            G(1, GiderTuru.Enerji, new(2026, ay, 15), 1450 + artis / 4, "Elektrik ve su");
            G(3, GiderTuru.Enerji, new(2026, ay, 15), 2100 + artis / 4, "Elektrik ve su");
        }

        // Tek bir hayvana ait giderler
        G(2, GiderTuru.Nakliye, new(2026, 9, 5), 3500, "Alıcıya teslim nakliyesi", 20);
        G(2, GiderTuru.Yem, new(2026, 9, 12), 9800, "Besi dönemi ek yem", 21);
        G(2, GiderTuru.Nakliye, new(2026, 11, 1), 3200, "Alıcıya teslim nakliyesi", 21);
        G(1, GiderTuru.Bakim, new(2026, 10, 18), 850, "Tırnak bakımı", 1);
        G(1, GiderTuru.Bakim, new(2026, 10, 18), 850, "Tırnak bakımı", 2);
        G(3, GiderTuru.Bakim, new(2026, 11, 14), 900, "Tırnak bakımı", 9);
        G(2, GiderTuru.Yem, new(2026, 11, 20), 6400, "Besi dönemi ek yem", 13);

        mb.Entity<Gider>().HasData(giderler);
    }
}
