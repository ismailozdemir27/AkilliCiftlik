using AkilliCiftlik.Entities.Abstract;
using AkilliCiftlik.Entities.Enums;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;

namespace AkilliCiftlik.UI.Ortak;

/// <summary>DevExpress editörlerini proje standartlarına göre hazırlayan yardımcı metotlar (generic).</summary>
public static class EditorYardimcisi
{
    /// <summary>Enum değerlerini Türkçe açıklamalarıyla ImageComboBox'a doldurur.</summary>
    public static void EnumDoldur<TEnum>(this RepositoryItemImageComboBox ozellikler) where TEnum : struct, Enum
    {
        ozellikler.Items.Clear();
        foreach (var (deger, aciklama) in EnumYardimcisi.Degerler<TEnum>())
            ozellikler.Items.Add(new ImageComboBoxItem(aciklama, deger));
    }

    public static ImageComboBoxEdit EnumEditor<TEnum>() where TEnum : struct, Enum
    {
        var editor = new ImageComboBoxEdit();
        editor.Properties.EnumDoldur<TEnum>();
        return editor;
    }

    /// <summary>Varlık listesini LookUpEdit'e bağlar: Id değer, GorunenAd metin olur.</summary>
    public static void Bagla<T>(this LookUpEdit editor, IEnumerable<T> kaynak, string sutunBasligi) where T : BaseEntity
    {
        editor.Properties.DataSource = kaynak.ToList();
        editor.Properties.ValueMember = nameof(BaseEntity.Id);
        editor.Properties.DisplayMember = nameof(BaseEntity.GorunenAd);
        editor.Properties.Columns.Clear();
        editor.Properties.Columns.Add(new LookUpColumnInfo(nameof(BaseEntity.GorunenAd), sutunBasligi));
        editor.Properties.NullText = "(Seçiniz)";
        editor.Properties.ShowHeader = false;
        editor.Properties.SearchMode = SearchMode.AutoFilter;
    }

    public static SpinEdit SayiEditor(decimal min, decimal max, string bicim = "n2")
    {
        var editor = new SpinEdit();
        editor.Properties.MinValue = min;
        editor.Properties.MaxValue = max;
        editor.Properties.IsFloatValue = true;
        editor.Properties.MaskSettings.Set("mask", bicim);
        editor.Properties.DisplayFormat.FormatString = bicim;
        editor.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        return editor;
    }

    public static string? BosIseNull(this TextEdit editor) =>
        string.IsNullOrWhiteSpace(editor.Text) ? null : editor.Text.Trim();
}
