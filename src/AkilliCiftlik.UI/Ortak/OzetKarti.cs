using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace AkilliCiftlik.UI.Ortak;

/// <summary>Gösterge panelindeki bilgi kartı: renkli ikon, büyük sayı ve açıklama. Kendi çizimini yapar.</summary>
public class OzetKarti : Control
{
    private readonly string _cizim, _aciklama;
    private readonly Color _renk;
    private string _deger = "-";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Deger
    {
        get => _deger;
        set { _deger = value; Invalidate(); }
    }

    public OzetKarti(string cizim, Color renk, string aciklama)
    {
        (_cizim, _renk, _aciklama) = (cizim, renk, aciklama);
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Dock = DockStyle.Fill;
        Margin = new Padding(8);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        float o = DeviceDpi / 96f; // yüksek çözünürlüklü ekranlarda ölçek
        g.Clear(Tema.Zemin);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var yol = Cizim.YuvarlakDikdortgen(new RectangleF(0, 0, Width - 1, Height - 1), 10 * o))
        using (var firca = new SolidBrush(Tema.Yuzey))
        using (var kalem = new Pen(Tema.Cizgi))
        {
            g.FillPath(firca, yol);
            g.DrawPath(kalem, yol);
        }

        float kutu = 48 * o, sol = 18 * o, ust = (Height - kutu) / 2;
        using (var yol = Cizim.YuvarlakDikdortgen(new RectangleF(sol, ust, kutu, kutu), 10 * o))
        using (var firca = new SolidBrush(_renk))
            g.FillPath(firca, yol);
        int ikon = (int)(26 * o);
        using (var resim = MenuIkon.Resim(_cizim, Color.White, ikon))
            g.DrawImage(resim, sol + (kutu - ikon) / 2, ust + (kutu - ikon) / 2, ikon, ikon);

        int yaziSol = (int)(sol + kutu + 14 * o);
        using var buyuk = new Font("Segoe UI Semibold", 18f);
        using var kucuk = new Font("Segoe UI", 9.5f);
        int buyukY = buyuk.Height, toplam = buyukY + kucuk.Height, y = (Height - toplam) / 2;
        const TextFormatFlags bicim = TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
        TextRenderer.DrawText(g, _deger, buyuk, new Rectangle(yaziSol, y, Width - yaziSol - 8, buyukY), Tema.Yazi, bicim);
        TextRenderer.DrawText(g, _aciklama, kucuk, new Rectangle(yaziSol, y + buyukY, Width - yaziSol - 8, kucuk.Height), Tema.SilikYazi, bicim);
    }
}

public static class Cizim
{
    public static GraphicsPath YuvarlakDikdortgen(RectangleF r, float yaricap)
    {
        float c = yaricap * 2;
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, c, c, 180, 90);
        yol.AddArc(r.Right - c, r.Y, c, c, 270, 90);
        yol.AddArc(r.Right - c, r.Bottom - c, c, c, 0, 90);
        yol.AddArc(r.X, r.Bottom - c, c, c, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
