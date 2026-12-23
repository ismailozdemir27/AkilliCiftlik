using AkilliCiftlik.Business.Exceptions;
using DevExpress.XtraEditors;

namespace AkilliCiftlik.UI.Ortak;

/// <summary>Kullanıcıya gösterilen tüm mesajlar tek yerden yönetilir.</summary>
public static class Mesaj
{
    private const string Baslik = "Akıllı Çiftlik";

    public static void Bilgi(string metin) =>
        XtraMessageBox.Show(metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Uyari(string metin) =>
        XtraMessageBox.Show(metin, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static bool Onay(string metin) =>
        XtraMessageBox.Show(metin, Baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>
    /// İş kuralı hataları kullanıcının düzeltebileceği uyarılardır; diğerleri beklenmeyen hatalardır.
    /// </summary>
    public static void Hata(Exception ex)
    {
        switch (ex)
        {
            case IsKuraliException ik:
                Uyari(ik.Message);
                break;
            case ArgumentOutOfRangeException ar:
                Uyari(ar.Message.Split(" (Parameter")[0]);
                break;
            case Microsoft.EntityFrameworkCore.DbUpdateException db:
                XtraMessageBox.Show("Veritabanına kaydedilirken bir hata oluştu:\n" + (db.InnerException?.Message ?? db.Message),
                    Baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
                break;
            default:
                XtraMessageBox.Show("Beklenmeyen bir hata oluştu:\n" + ex.Message, Baslik, MessageBoxButtons.OK, MessageBoxIcon.Error);
                break;
        }
    }
}
