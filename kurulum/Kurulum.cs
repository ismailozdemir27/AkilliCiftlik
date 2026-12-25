// Kurulum programı. Windows ile gelen .NET Framework 4.8 üzerinde çalışır; hedef bilgisayara ayrıca bir şey kurmak gerekmez.
// setup-olustur.ps1 bu dosyayı iki kez derler: AkilliCiftlikSetup.exe (uygulama paketi içinde) ve Kaldir.exe (KALDIR sabitiyle).
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Akıllı Çiftlik Kurulumu")]
[assembly: AssemblyProduct("Akıllı Çiftlik")]
[assembly: AssemblyVersion("1.0.0.0")]

namespace AkilliCiftlik.Kurulum
{
    /// <summary>Kurulum ve kaldırma programlarının ortak bilgileri.</summary>
    internal static class Uygulama
    {
        public const string Ad = "Akıllı Çiftlik";
        public const string ExeAdi = "AkilliCiftlik.UI.exe";
        public const string AyarDosyasi = "appsettings.json";
        public const string DosyaListesi = "kurulum-dosyalari.txt";
        public const string KayitYolu = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\AkilliCiftlik";

        public static string KisayolYolu(Environment.SpecialFolder klasor)
        {
            return Path.Combine(Environment.GetFolderPath(klasor), Ad + ".lnk");
        }

        /// <summary>Verilen klasördeki uygulama şu anda çalışıyor mu? Çalışan dosyaların üzerine yazılamaz.</summary>
        public static bool AcikMi(string klasor)
        {
            var exe = Path.Combine(klasor, ExeAdi);
            if (!File.Exists(exe)) return false;
            try { using (File.Open(exe, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) return false; }
            catch (IOException) { return true; }
        }

        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
#if KALDIR
            Kaldirici.Calistir();
#else
            Application.Run(new KurulumFormu());
#endif
        }
    }

#if KALDIR
    internal static class Kaldirici
    {
        public static void Calistir()
        {
            var klasor = AppDomain.CurrentDomain.BaseDirectory;
            var liste = Path.Combine(klasor, Uygulama.DosyaListesi);
            if (!File.Exists(liste))
            {
                Uyar("Kurulum bilgisi bulunamadı, kaldırma yapılamıyor.");
                return;
            }
            if (Uygulama.AcikMi(klasor))
            {
                Uyar("Uygulama açık. Kapatıp tekrar deneyin.");
                return;
            }
            if (MessageBox.Show("Akıllı Çiftlik kaldırılsın mı?\n\nKayıtlarınızın bulunduğu veritabanı ve ayar dosyası silinmez.",
                    Uygulama.Ad, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            // Yalnızca kurulumun koyduğu dosyalar silinir; veritabanı ve ayarlar listede yer almaz.
            foreach (var dosya in File.ReadAllLines(liste, Encoding.UTF8))
            {
                var yol = Path.Combine(klasor, dosya);
                if (!File.Exists(yol) || dosya == "Kaldir.exe") continue;
                try { File.Delete(yol); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            }
            foreach (var alt in Directory.GetDirectories(klasor).Where(k => !Directory.EnumerateFileSystemEntries(k).Any()))
                Directory.Delete(alt);
            File.Delete(liste);
            KisayoluSil(klasor, Environment.SpecialFolder.DesktopDirectory);
            KisayoluSil(klasor, Environment.SpecialFolder.Programs);
            Registry.CurrentUser.DeleteSubKeyTree(Uygulama.KayitYolu, false);
            MessageBox.Show("Uygulama kaldırıldı.", Uygulama.Ad, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Kısayolu yalnızca bu kurulumu gösteriyorsa siler; başka klasördeki kurulumun kısayolu kalır.</summary>
        private static void KisayoluSil(string klasor, Environment.SpecialFolder konum)
        {
            var yol = Uygulama.KisayolYolu(konum);
            if (!File.Exists(yol)) return;
            dynamic kabuk = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
            string hedef = kabuk.CreateShortcut(yol).TargetPath;
            if (string.Equals(hedef, Path.Combine(klasor, Uygulama.ExeAdi), StringComparison.OrdinalIgnoreCase)) File.Delete(yol);
        }

        private static void Uyar(string metin)
        {
            MessageBox.Show(metin, Uygulama.Ad, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
#else
    /// <summary>Üç adımlı kurulum sihirbazı: seçenekler, kopyalama, bitiş.</summary>
    internal sealed class KurulumFormu : Form
    {
        private const string AnahtarYeri = "BURAYA_API_ANAHTARINIZI_YAZIN";
        private static readonly Color Yesil = Color.FromArgb(28, 68, 50);

        private readonly TextBox _klasor = new TextBox();
        private readonly TextBox _anahtar = new TextBox();
        private readonly CheckBox _masaustu = new CheckBox();
        private readonly CheckBox _baslat = new CheckBox();
        private readonly ProgressBar _ilerleme = new ProgressBar();
        private readonly Label _durum = new Label();
        private readonly Button _ileri = new Button();
        private readonly Button _iptal = new Button();
        private readonly Panel _secenekler = new Panel();
        private readonly Panel _sonuc = new Panel();
        private readonly BackgroundWorker _isci = new BackgroundWorker();
        private bool _bitti;

        public KurulumFormu()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96, 96);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 9.5f);
            Text = "Akıllı Çiftlik Kurulumu";
            ClientSize = new Size(640, 430);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            var baslik = new Label
            {
                Text = "Akıllı Çiftlik Yönetimi ve Canlı Hayvan Pazarı", Font = new Font("Segoe UI Semibold", 14f),
                ForeColor = Color.White, BackColor = Yesil, Bounds = new Rectangle(0, 0, 640, 70),
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(22, 0, 0, 0)
            };

            _secenekler.Bounds = new Rectangle(0, 70, 640, 300);
            Etiket(_secenekler, "Uygulamanın kurulacağı klasör:", 24, 20);
            _klasor.Bounds = new Rectangle(24, 46, 490, 26);
            _klasor.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "AkilliCiftlik");
            var gozat = new Button { Text = "Gözat...", Bounds = new Rectangle(524, 44, 92, 30) };
            gozat.Click += delegate
            {
                using (var secici = new FolderBrowserDialog { SelectedPath = _klasor.Text })
                    if (secici.ShowDialog(this) == DialogResult.OK) _klasor.Text = Path.Combine(secici.SelectedPath, "AkilliCiftlik");
            };
            Etiket(_secenekler, "Gemini API anahtarı (isteğe bağlı, yalnızca yapay zeka özellikleri için gerekir):", 24, 96);
            _anahtar.Bounds = new Rectangle(24, 122, 592, 26);
            _anahtar.UseSystemPasswordChar = true;
            _masaustu.Text = "Masaüstüne kısayol oluştur";
            _masaustu.Checked = true;
            _masaustu.Bounds = new Rectangle(24, 172, 400, 26);
            var not = Etiket(_secenekler, "Yönetici izni ve internet gerekmez. Uygulama daha önce aynı klasöre kurulduysa güncellenir;\nveritabanı ve ayarlarınız korunur.", 24, 220);
            not.ForeColor = Color.DimGray;
            _secenekler.Controls.AddRange(new Control[] { _klasor, gozat, _anahtar, _masaustu });

            _sonuc.Bounds = _secenekler.Bounds;
            _sonuc.Visible = false;
            _durum.Bounds = new Rectangle(24, 60, 592, 60);
            _ilerleme.Bounds = new Rectangle(24, 130, 592, 24);
            _baslat.Text = "Akıllı Çiftlik'i şimdi başlat";
            _baslat.Bounds = new Rectangle(24, 180, 400, 26);
            _baslat.Visible = false;
            _sonuc.Controls.AddRange(new Control[] { _durum, _ilerleme, _baslat });

            _ileri.Text = "Kur";
            _ileri.Bounds = new Rectangle(396, 382, 106, 34);
            _ileri.Click += delegate { IleriTiklandi(); };
            _iptal.Text = "İptal";
            _iptal.Bounds = new Rectangle(510, 382, 106, 34);
            _iptal.Click += delegate { Close(); };
            AcceptButton = _ileri;
            Controls.AddRange(new Control[] { baslik, _secenekler, _sonuc, _ileri, _iptal });

            _isci.WorkerReportsProgress = true;
            _isci.DoWork += delegate(object g, DoWorkEventArgs e) { DosyalariKopyala((string)e.Argument); };
            _isci.ProgressChanged += delegate(object g, ProgressChangedEventArgs e) { _ilerleme.Value = e.ProgressPercentage; };
            _isci.RunWorkerCompleted += delegate(object g, RunWorkerCompletedEventArgs e) { KopyalamaBitti(e.Error); };
            FormClosing += delegate(object g, FormClosingEventArgs e) { e.Cancel = _isci.IsBusy; };
            ResumeLayout(false);
            PerformAutoScale();
        }

        private static Label Etiket(Control ust, string metin, int x, int y)
        {
            var etiket = new Label { Text = metin, Location = new Point(x, y), AutoSize = true };
            ust.Controls.Add(etiket);
            return etiket;
        }

        private void IleriTiklandi()
        {
            if (_bitti)
            {
                if (_baslat.Checked)
                    Process.Start(new ProcessStartInfo(Path.Combine(_klasor.Text, Uygulama.ExeAdi)) { WorkingDirectory = _klasor.Text });
                Close();
                return;
            }
            var klasor = _klasor.Text.Trim();
            string hata = null;
            if (klasor.IndexOfAny(Path.GetInvalidPathChars()) >= 0 || !Path.IsPathRooted(klasor)) hata = "Geçerli bir klasör yolu girin.";
            else if (_anahtar.Text.Trim().Any(c => !(char.IsLetterOrDigit(c) || c == '-' || c == '_' || c == '.'))) hata = "API anahtarında geçersiz karakter var.";
            else if (Uygulama.AcikMi(klasor)) hata = "Akıllı Çiftlik açık. Kapatıp tekrar deneyin.";
            if (hata != null)
            {
                MessageBox.Show(this, hata, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _klasor.Text = klasor;
            _secenekler.Visible = false;
            _sonuc.Visible = true;
            _durum.Text = "Dosyalar kopyalanıyor...";
            _ileri.Enabled = _iptal.Enabled = false;
            _isci.RunWorkerAsync(klasor);
        }

        /// <summary>Paketteki dosyaları açar. Var olan ayar dosyasına dokunmaz; veritabanı pakette zaten yoktur.</summary>
        private void DosyalariKopyala(string klasor)
        {
            Directory.CreateDirectory(klasor);
            using (var akis = Assembly.GetExecutingAssembly().GetManifestResourceStream("paket.zip"))
            using (var paket = new ZipArchive(akis, ZipArchiveMode.Read))
            {
                var dosyalar = paket.Entries.Where(d => d.Name.Length > 0).ToList();
                for (int i = 0; i < dosyalar.Count; i++)
                {
                    var hedef = Path.Combine(klasor, dosyalar[i].FullName);
                    if (dosyalar[i].FullName != Uygulama.AyarDosyasi || !File.Exists(hedef))
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(hedef));
                        dosyalar[i].ExtractToFile(hedef, true);
                    }
                    _isci.ReportProgress((i + 1) * 100 / dosyalar.Count);
                }
                File.WriteAllLines(Path.Combine(klasor, Uygulama.DosyaListesi),
                    dosyalar.Select(d => d.FullName).Where(d => d != Uygulama.AyarDosyasi), Encoding.UTF8);
            }
        }

        private void KopyalamaBitti(Exception hata)
        {
            try
            {
                if (hata != null) throw hata;
                AnahtariYaz();
                if (_masaustu.Checked) KisayolOlustur(Environment.SpecialFolder.DesktopDirectory);
                KisayolOlustur(Environment.SpecialFolder.Programs);
                KaldirmaKaydiEkle();
                _durum.Text = "Kurulum tamamlandı.\nİlk açılışta yönetici hesabınızı oluşturmanız istenecek.";
                _baslat.Visible = _baslat.Checked = true;
            }
            catch (Exception ex)
            {
                _durum.Text = "Kurulum tamamlanamadı: " + ex.Message;
            }
            _bitti = true;
            _ileri.Text = "Bitir";
            _ileri.Enabled = true;
        }

        private void AnahtariYaz()
        {
            var anahtar = _anahtar.Text.Trim();
            if (anahtar.Length == 0) return;
            var yol = Path.Combine(_klasor.Text, Uygulama.AyarDosyasi);
            File.WriteAllText(yol, File.ReadAllText(yol).Replace(AnahtarYeri, anahtar), new UTF8Encoding(false));
        }

        private void KisayolOlustur(Environment.SpecialFolder konum)
        {
            dynamic kabuk = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
            var kisayol = kabuk.CreateShortcut(Uygulama.KisayolYolu(konum));
            kisayol.TargetPath = Path.Combine(_klasor.Text, Uygulama.ExeAdi);
            kisayol.WorkingDirectory = _klasor.Text;
            kisayol.Save();
        }

        /// <summary>Uygulama, Windows Ayarlar'daki yüklü uygulamalar listesinde görünür ve oradan kaldırılabilir.</summary>
        private void KaldirmaKaydiEkle()
        {
            using (var kayit = Registry.CurrentUser.CreateSubKey(Uygulama.KayitYolu))
            {
                kayit.SetValue("DisplayName", Uygulama.Ad);
                kayit.SetValue("DisplayVersion", "1.0.0");
                kayit.SetValue("InstallLocation", _klasor.Text);
                kayit.SetValue("DisplayIcon", Path.Combine(_klasor.Text, Uygulama.ExeAdi));
                kayit.SetValue("UninstallString", "\"" + Path.Combine(_klasor.Text, "Kaldir.exe") + "\"");
                kayit.SetValue("NoModify", 1);
                kayit.SetValue("NoRepair", 1);
            }
        }
    }
#endif
}
