using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using AkilliKargoTakip.Data;
using AkilliKargoTakip.Entities;
using AkilliKargoTakip.Services;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;

namespace AkilliKargoTakip.UI
{
    public class AnaForm : XtraForm
    {
        private static readonly Color RenkBirincil = Color.FromArgb(29, 78, 216);
        private static readonly Color RenkAktifMenu = Color.FromArgb(37, 99, 235);
        private static readonly Color RenkPasifMenuYazi = Color.FromArgb(203, 213, 225);
        private static readonly Color RenkTehlike = Color.FromArgb(185, 28, 28);
        private static readonly Color RenkRapor = Color.FromArgb(15, 118, 110);

        private bool _karanlikMod;
        private Color _renkUstBar = Color.FromArgb(15, 41, 74);
        private Color _renkSolMenu = Color.FromArgb(22, 36, 59);
        private Color _renkArkaPlan = Color.FromArgb(241, 245, 249);
        private Color _renkKartYuzey = Color.White;
        private Color _renkKartKenar = Color.FromArgb(226, 232, 240);
        private Color _renkZebra = Color.FromArgb(248, 250, 252);
        private Color _renkBaslik = Color.FromArgb(15, 41, 74);
        private Color _renkAltYazi = Color.FromArgb(100, 116, 139);
        private Color _renkMetin = Color.FromArgb(15, 23, 42);
        private Color _renkSeciliSatir = Color.FromArgb(219, 234, 254);

        private readonly IKargoServisi _kargoServisi = new KargoServisi();
        private readonly IMusteriServisi _musteriServisi = new MusteriServisi();
        private readonly ISubeServisi _subeServisi = new SubeServisi();
        private readonly IKuryeServisi _kuryeServisi = new KuryeServisi();
        private MlGecikmeTahminServisi? _mlTahminServisi;
        private readonly HibritYapayZekaServisi _yapayZekaServisi;
        private KargoRiskAnalizcisi _riskAnalizcisi;
        private readonly IRaporServisi _raporServisi = new PdfRaporServisi();

        private List<KargoBase> _onbellekKargolar = new List<KargoBase>();
        private List<Musteri> _onbellekMusteriler = new List<Musteri>();
        private List<Sube> _onbellekSubeler = new List<Sube>();
        private List<Kurye> _onbellekKuryeler = new List<Kurye>();
        private int _sonSeciliKargoId = -1;

        private Panel _ustBar = new Panel();
        private Panel _solMenu = new Panel();
        private Panel _icerikPanel = new Panel();
        private readonly SimpleButton _btnTema = new SimpleButton();
        private readonly XtraTabControl _tabControl = new XtraTabControl();
        private readonly List<SimpleButton> _menuButonlari = new List<SimpleButton>();
        private readonly List<Panel> _boslukPanelleri = new List<Panel>();
        private readonly List<Panel> _kpiKartDisList = new List<Panel>();
        private readonly List<Panel> _kpiIcerikList = new List<Panel>();
        private readonly List<Label> _kpiBaslikList = new List<Label>();
        private readonly List<Label> _kpiAltNotList = new List<Label>();
        private readonly List<LabelControl> _bolumBaslikList = new List<LabelControl>();
        private readonly List<MemoEdit> _ozetKutulari = new List<MemoEdit>();
        private readonly List<GridView> _tumViewler = new List<GridView>();
        private readonly List<Bitmap> _menuIkonlari = new List<Bitmap>();
        private Bitmap? _ikonGunes;
        private Bitmap? _ikonAy;

        private readonly LabelControl _lblToplamKargo = new LabelControl();
        private readonly LabelControl _lblDagitimda = new LabelControl();
        private readonly LabelControl _lblGecikmede = new LabelControl();
        private readonly LabelControl _lblToplamGelir = new LabelControl();
        private readonly TextEdit _txtKargoAra = new TextEdit();
        private readonly ComboBoxEdit _cmbDurumFiltre = new ComboBoxEdit();
        private readonly GridControl _gridKargolar = new GridControl();
        private readonly GridView _viewKargolar = new GridView();
        private readonly MemoEdit _txtSeciliKargoOzet = new MemoEdit();
        private readonly GridControl _gridHareketler = new GridControl();
        private readonly GridView _viewHareketler = new GridView();

        private readonly LabelControl _lblToplamMusteri = new LabelControl();
        private readonly LabelControl _lblKurumsalMusteri = new LabelControl();
        private readonly LabelControl _lblBireyselMusteri = new LabelControl();
        private readonly TextEdit _txtMusteriAra = new TextEdit();
        private readonly GridControl _gridMusteriler = new GridControl();
        private readonly GridView _viewMusteriler = new GridView();
        private readonly MemoEdit _txtMusteriOzet = new MemoEdit();

        private readonly LabelControl _lblToplamSube = new LabelControl();
        private readonly LabelControl _lblAktifSube = new LabelControl();
        private readonly LabelControl _lblSubeSehir = new LabelControl();
        private readonly TextEdit _txtSubeAra = new TextEdit();
        private readonly GridControl _gridSubeler = new GridControl();
        private readonly GridView _viewSubeler = new GridView();
        private readonly MemoEdit _txtSubeOzet = new MemoEdit();

        private readonly LabelControl _lblToplamKurye = new LabelControl();
        private readonly LabelControl _lblMusaitKurye = new LabelControl();
        private readonly LabelControl _lblDagitimdaKurye = new LabelControl();
        private readonly TextEdit _txtKuryeAra = new TextEdit();
        private readonly GridControl _gridKuryeler = new GridControl();
        private readonly GridView _viewKuryeler = new GridView();
        private readonly MemoEdit _txtKuryeOzet = new MemoEdit();

        private readonly LabelControl _lblAiDurum = new LabelControl();
        private readonly TextEdit _txtAiSoru = new TextEdit();
        private readonly SimpleButton _btnAiSor = new SimpleButton();
        private readonly SimpleButton _btnAiRiskAnalizi = new SimpleButton();
        private readonly SimpleButton _btnAiKargoOzet = new SimpleButton();
        private readonly SimpleButton _btnAiMusteriMesaj = new SimpleButton();
        private readonly MemoEdit _txtAiYanit = new MemoEdit();
        private readonly GridControl _gridRiskler = new GridControl();
        private readonly GridView _viewRiskler = new GridView();

        public AnaForm()
        {
            _riskAnalizcisi = new KargoRiskAnalizcisi();
            _yapayZekaServisi = new HibritYapayZekaServisi(_kargoServisi);

            DoubleBuffered = true;
            Text = "Akıllı Kargo ve Teslimat Takip Otomasyonu";
            Size = new Size(1400, 840);
            MinimumSize = new Size(1140, 700);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;

            IkonlariYukle();
            ArayuzuOlustur();
            TemaUygula(false);
            TumVerileriYenile();

            Shown += (_, _) => MlModeliniArkaPlandaHazirla();
        }

        private void MlModeliniArkaPlandaHazirla()
        {
            Task.Run(() =>
            {
                MlGecikmeTahminServisi servis = new MlGecikmeTahminServisi();
                if (IsDisposed || !IsHandleCreated)
                {
                    return;
                }

                BeginInvoke(() =>
                {
                    if (IsDisposed)
                    {
                        return;
                    }

                    _mlTahminServisi = servis;
                    _riskAnalizcisi = new KargoRiskAnalizcisi(servis);
                    _yapayZekaServisi.MlServisiniAyarla(servis);
                    RiskTablosunuYukle();
                    AiDurumunuGuncelle();
                });
            });
        }

        private void IkonlariYukle()
        {
            string? icoYolu = VarlikYoluBul("logo.ico");
            if (icoYolu != null)
            {
                try
                {
                    Icon = new Icon(icoYolu);
                }
                catch
                {
                }
            }
        }

        private static string? VarlikYoluBul(string dosyaAdi)
        {
            string aday1 = Path.Combine(AppContext.BaseDirectory, "Assets", dosyaAdi);
            if (File.Exists(aday1))
            {
                return aday1;
            }

            DirectoryInfo? dizin = new DirectoryInfo(AppContext.BaseDirectory);
            for (int i = 0; i < 4 && dizin?.Parent != null; i++)
            {
                dizin = dizin.Parent;
                string aday2 = Path.Combine(dizin.FullName, "Assets", dosyaAdi);
                if (File.Exists(aday2))
                {
                    return aday2;
                }
            }

            return null;
        }

        private static Bitmap MenuIkonuCiz(int tip)
        {
            Bitmap bmp = new Bitmap(22, 22);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            using Pen pen = new Pen(Color.White, 1.8f) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round };

            switch (tip)
            {
                case 0:
                    PointF[] kutu = { new PointF(11, 3), new PointF(19, 7.5f), new PointF(19, 15.5f), new PointF(11, 19.5f), new PointF(3, 15.5f), new PointF(3, 7.5f) };
                    g.DrawPolygon(pen, kutu);
                    g.DrawLine(pen, 3, 7.5f, 11, 12);
                    g.DrawLine(pen, 19, 7.5f, 11, 12);
                    g.DrawLine(pen, 11, 12, 11, 19.5f);
                    break;
                case 1:
                    g.DrawEllipse(pen, 7, 3, 8, 8);
                    g.DrawArc(pen, 3, 12, 16, 12, 180, 180);
                    break;
                case 2:
                    g.DrawRectangle(pen, 4, 4, 14, 15);
                    g.DrawLine(pen, 8, 8, 10, 8);
                    g.DrawLine(pen, 12, 8, 14, 8);
                    g.DrawLine(pen, 8, 12, 10, 12);
                    g.DrawLine(pen, 12, 12, 14, 12);
                    g.DrawRectangle(pen, 9.5f, 15, 3, 4);
                    break;
                case 3:
                    g.DrawRectangle(pen, 2, 6, 12, 9);
                    PointF[] kabin = { new PointF(14, 9), new PointF(18, 9), new PointF(20, 12), new PointF(20, 15), new PointF(14, 15) };
                    g.DrawPolygon(pen, kabin);
                    g.DrawEllipse(pen, 4, 14, 4.5f, 4.5f);
                    g.DrawEllipse(pen, 14, 14, 4.5f, 4.5f);
                    break;
                default:
                    PointF[] yildiz =
                    {
                        new PointF(11, 2), new PointF(13.3f, 8.7f), new PointF(20, 11),
                        new PointF(13.3f, 13.3f), new PointF(11, 20), new PointF(8.7f, 13.3f),
                        new PointF(2, 11), new PointF(8.7f, 8.7f)
                    };
                    g.DrawPolygon(pen, yildiz);
                    break;
            }

            return bmp;
        }

        private static GraphicsPath YuvarlatilmisYolOlustur(Rectangle rect, int yaricap)
        {
            GraphicsPath path = new GraphicsPath();
            int cap = Math.Min(yaricap * 2, Math.Min(rect.Width, rect.Height));
            if (cap <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, cap, cap, 180, 90);
            path.AddArc(rect.Right - cap, rect.Y, cap, cap, 270, 90);
            path.AddArc(rect.Right - cap, rect.Bottom - cap, cap, cap, 0, 90);
            path.AddArc(rect.X, rect.Bottom - cap, cap, cap, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void Yuvarlat(Control kontrol, int yaricap)
        {
            Size sonBoyut = Size.Empty;

            void Guncelle()
            {
                if (kontrol.Width <= 2 || kontrol.Height <= 2 || kontrol.Size == sonBoyut)
                {
                    return;
                }

                sonBoyut = kontrol.Size;
                Region? eskiRegion = kontrol.Region;
                using GraphicsPath path = YuvarlatilmisYolOlustur(new Rectangle(0, 0, kontrol.Width, kontrol.Height), yaricap);
                kontrol.Region = new Region(path);
                eskiRegion?.Dispose();
            }

            Guncelle();
            kontrol.Resize += (_, _) => Guncelle();
        }

        private static Bitmap GunesIkonuCiz()
        {
            Bitmap bmp = new Bitmap(24, 24);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            Color renk = Color.FromArgb(15, 23, 42);
            using SolidBrush brush = new SolidBrush(renk);
            using Pen pen = new Pen(renk, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };

            g.FillEllipse(brush, 7.5f, 7.5f, 9f, 9f);
            for (int i = 0; i < 8; i++)
            {
                double aci = i * Math.PI / 4.0;
                float x1 = 12f + (float)(Math.Cos(aci) * 7.2);
                float y1 = 12f + (float)(Math.Sin(aci) * 7.2);
                float x2 = 12f + (float)(Math.Cos(aci) * 10.2);
                float y2 = 12f + (float)(Math.Sin(aci) * 10.2);
                g.DrawLine(pen, x1, y1, x2, y2);
            }

            return bmp;
        }

        private static Bitmap AyIkonuCiz()
        {
            Bitmap bmp = new Bitmap(24, 24);
            using Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            using GraphicsPath path = new GraphicsPath();
            path.AddEllipse(4f, 3.5f, 16f, 16f);
            using GraphicsPath kesim = new GraphicsPath();
            kesim.AddEllipse(9.5f, 2f, 14f, 14f);

            using Region region = new Region(path);
            region.Exclude(kesim);
            using SolidBrush brush = new SolidBrush(Color.White);
            g.FillRegion(brush, region);

            g.FillEllipse(brush, 17f, 4.5f, 2.6f, 2.6f);
            return bmp;
        }

        private void ArayuzuOlustur()
        {
            _ustBar = UstBarOlustur();
            _solMenu = SolMenuOlustur();

            _tabControl.Dock = DockStyle.Fill;
            _tabControl.ShowTabHeader = DefaultBoolean.False;
            _tabControl.BorderStyle = BorderStyles.NoBorder;

            XtraTabPage tabKargolar = new XtraTabPage { Text = "Kargolar" };
            XtraTabPage tabMusteriler = new XtraTabPage { Text = "Müşteriler" };
            XtraTabPage tabSubeler = new XtraTabPage { Text = "Şubeler" };
            XtraTabPage tabKuryeler = new XtraTabPage { Text = "Kuryeler" };
            XtraTabPage tabAi = new XtraTabPage { Text = "Yapay Zeka ve Risk" };

            KargolarSekmesiniOlustur(tabKargolar);
            MusterilerSekmesiniOlustur(tabMusteriler);
            SubelerSekmesiniOlustur(tabSubeler);
            KuryelerSekmesiniOlustur(tabKuryeler);
            YapayZekaSekmesiniOlustur(tabAi);

            _tabControl.TabPages.AddRange(new[] { tabKargolar, tabMusteriler, tabSubeler, tabKuryeler, tabAi });

            _icerikPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            _icerikPanel.Controls.Add(_tabControl);

            Controls.Add(_icerikPanel);
            Controls.Add(_solMenu);
            Controls.Add(_ustBar);

            SekmeSec(0);
        }

        private Panel UstBarOlustur()
        {
            Panel ustBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                Padding = new Padding(16, 10, 18, 10)
            };

            PictureBox logoKutusu = new PictureBox
            {
                Location = new Point(16, 12),
                Size = new Size(44, 44),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            string? pngYolu = VarlikYoluBul("logo.png");
            if (pngYolu != null)
            {
                try
                {
                    logoKutusu.Image = Image.FromFile(pngYolu);
                }
                catch
                {
                }
            }

            Label lblBaslik = new Label
            {
                Text = "AKILLI KARGO TAKİP OTOMASYONU",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(72, 11),
                BackColor = Color.Transparent
            };

            Label lblAltBaslik = new Label
            {
                Text = "Şube Operasyon, Teslimat ve Yapay Zeka Yönetim Paneli",
                ForeColor = Color.FromArgb(191, 219, 254),
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(73, 37),
                BackColor = Color.Transparent
            };

            Panel sagPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 260,
                BackColor = Color.Transparent
            };

            _ikonGunes = GunesIkonuCiz();
            _ikonAy = AyIkonuCiz();

            _btnTema.Text = string.Empty;
            _btnTema.Size = new Size(42, 42);
            _btnTema.Location = new Point(214, 3);
            _btnTema.ButtonStyle = BorderStyles.NoBorder;
            _btnTema.ImageOptions.Image = _ikonAy;
            _btnTema.ImageOptions.Location = ImageLocation.MiddleCenter;
            _btnTema.Appearance.BackColor = Color.FromArgb(37, 99, 235);
            _btnTema.Appearance.Options.UseBackColor = true;
            _btnTema.ToolTip = "Karanlık Moda Geç";
            _btnTema.Click += (_, _) => TemaUygula(!_karanlikMod);
            Yuvarlat(_btnTema, 12);

            Label lblSagBilgi = new Label
            {
                Text = $"{DateTime.Now:dd MMMM yyyy}\nSQLite · EF Core · Gemini AI",
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(0, 6),
                Size = new Size(202, 36),
                BackColor = Color.Transparent
            };

            sagPanel.Controls.Add(lblSagBilgi);
            sagPanel.Controls.Add(_btnTema);

            ustBar.Controls.Add(sagPanel);
            ustBar.Controls.Add(lblAltBaslik);
            ustBar.Controls.Add(lblBaslik);
            ustBar.Controls.Add(logoKutusu);
            return ustBar;
        }

        private Panel SolMenuOlustur()
        {
            Panel solMenu = new Panel
            {
                Dock = DockStyle.Left,
                Width = 242,
                Padding = new Padding(14, 16, 14, 12)
            };

            Label lblMenuBaslik = new Label
            {
                Text = "NAVİGASYON",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8.25f, FontStyle.Bold),
                Location = new Point(16, 16),
                AutoSize = true
            };
            solMenu.Controls.Add(lblMenuBaslik);

            string[] sekmeAdlari =
            {
                "Kargolar",
                "Müşteriler",
                "Şubeler",
                "Kuryeler",
                "Yapay Zeka && Risk"
            };

            int y = 44;
            for (int i = 0; i < sekmeAdlari.Length; i++)
            {
                int indeks = i;
                Bitmap ikon = MenuIkonuCiz(i);
                _menuIkonlari.Add(ikon);

                SimpleButton btn = new SimpleButton
                {
                    Text = sekmeAdlari[i],
                    Location = new Point(14, y),
                    Size = new Size(214, 52),
                    ButtonStyle = BorderStyles.NoBorder
                };
                btn.ImageOptions.Image = ikon;
                btn.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
                btn.ImageOptions.ImageToTextIndent = 10;
                btn.Appearance.Font = new Font("Segoe UI", 10.75f, FontStyle.Bold);
                btn.Appearance.Options.UseFont = true;
                btn.Appearance.Options.UseBackColor = true;
                btn.Appearance.Options.UseForeColor = true;
                btn.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
                btn.Padding = new Padding(12, 0, 8, 0);
                btn.Click += (_, _) => SekmeSec(indeks);
                Yuvarlat(btn, 12);
                _menuButonlari.Add(btn);
                solMenu.Controls.Add(btn);
                y += 58;
            }

            Label lblAltBilgi = new Label
            {
                Text = "Akıllı Kargo Takip v1.0\nSistem Durumu: Çevrimiçi\nYMH219 Dönem Projesi",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8.25f, FontStyle.Regular),
                Dock = DockStyle.Bottom,
                Height = 56,
                TextAlign = ContentAlignment.BottomLeft
            };
            solMenu.Controls.Add(lblAltBilgi);

            return solMenu;
        }

        private void SekmeSec(int indeks)
        {
            if (_tabControl.SelectedTabPageIndex == indeks && _menuButonlari.Count > 0 && _menuButonlari[indeks].Appearance.BackColor == RenkAktifMenu)
            {
                return;
            }

            SuspendLayout();
            try
            {
                _tabControl.SelectedTabPageIndex = indeks;
                MenuRenkleriniGuncelle();
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        private void MenuRenkleriniGuncelle()
        {
            int aktifIndeks = _tabControl.SelectedTabPageIndex;
            Color hoverPasif = _karanlikMod ? Color.FromArgb(30, 41, 59) : Color.FromArgb(30, 48, 78);

            for (int i = 0; i < _menuButonlari.Count; i++)
            {
                bool aktif = i == aktifIndeks;
                SimpleButton btn = _menuButonlari[i];
                btn.Appearance.BackColor = aktif ? RenkAktifMenu : _renkSolMenu;
                btn.Appearance.ForeColor = aktif ? Color.White : RenkPasifMenuYazi;
                btn.AppearanceHovered.BackColor = aktif ? RenkAktifMenu : hoverPasif;
                btn.AppearanceHovered.ForeColor = Color.White;
                btn.AppearanceHovered.Options.UseBackColor = true;
                btn.AppearanceHovered.Options.UseForeColor = true;
            }
        }

        private void TemaUygula(bool karanlikMod)
        {
            SuspendLayout();
            try
            {
                _karanlikMod = karanlikMod;
                UserLookAndFeel.Default.SetSkinStyle(karanlikMod ? "Office 2019 Black" : "WXI");

                if (karanlikMod)
                {
                    _renkUstBar = Color.FromArgb(11, 17, 32);
                    _renkSolMenu = Color.FromArgb(15, 23, 42);
                    _renkArkaPlan = Color.FromArgb(17, 24, 39);
                    _renkKartYuzey = Color.FromArgb(30, 41, 59);
                    _renkKartKenar = Color.FromArgb(51, 65, 85);
                    _renkZebra = Color.FromArgb(24, 34, 52);
                    _renkBaslik = Color.FromArgb(147, 197, 253);
                    _renkAltYazi = Color.FromArgb(148, 163, 184);
                    _renkMetin = Color.FromArgb(241, 245, 249);
                    _renkSeciliSatir = Color.FromArgb(30, 64, 175);
                    _btnTema.ImageOptions.Image = _ikonGunes;
                    _btnTema.ToolTip = "Açık Moda Geç";
                    _btnTema.Appearance.BackColor = Color.FromArgb(245, 158, 11);
                }
                else
                {
                    _renkUstBar = Color.FromArgb(15, 41, 74);
                    _renkSolMenu = Color.FromArgb(22, 36, 59);
                    _renkArkaPlan = Color.FromArgb(241, 245, 249);
                    _renkKartYuzey = Color.White;
                    _renkKartKenar = Color.FromArgb(226, 232, 240);
                    _renkZebra = Color.FromArgb(248, 250, 252);
                    _renkBaslik = Color.FromArgb(15, 41, 74);
                    _renkAltYazi = Color.FromArgb(100, 116, 139);
                    _renkMetin = Color.FromArgb(15, 23, 42);
                    _renkSeciliSatir = Color.FromArgb(219, 234, 254);
                    _btnTema.ImageOptions.Image = _ikonAy;
                    _btnTema.ToolTip = "Karanlık Moda Geç";
                    _btnTema.Appearance.BackColor = Color.FromArgb(37, 99, 235);
                }

                _ustBar.BackColor = _renkUstBar;
                _solMenu.BackColor = _renkSolMenu;
                _icerikPanel.BackColor = _renkArkaPlan;

                foreach (XtraTabPage sayfa in _tabControl.TabPages)
                {
                    sayfa.BackColor = _renkArkaPlan;
                }

                foreach (Panel bosluk in _boslukPanelleri)
                {
                    bosluk.BackColor = _renkArkaPlan;
                }

                foreach (Panel kart in _kpiKartDisList)
                {
                    kart.BackColor = _renkKartYuzey;
                    kart.Invalidate();
                }

                foreach (Panel icerik in _kpiIcerikList)
                {
                    icerik.BackColor = _renkKartYuzey;
                }

                foreach (Label lbl in _kpiBaslikList)
                {
                    lbl.ForeColor = _renkAltYazi;
                }

                foreach (Label lbl in _kpiAltNotList)
                {
                    lbl.ForeColor = karanlikMod ? Color.FromArgb(100, 116, 139) : Color.FromArgb(148, 163, 184);
                }

                foreach (LabelControl lbl in _bolumBaslikList)
                {
                    lbl.Appearance.ForeColor = _renkBaslik;
                    lbl.Appearance.Options.UseForeColor = true;
                }

                foreach (MemoEdit memo in _ozetKutulari)
                {
                    memo.Properties.Appearance.BackColor = _renkZebra;
                    memo.Properties.Appearance.ForeColor = _renkMetin;
                    memo.Properties.Appearance.Options.UseBackColor = true;
                    memo.Properties.Appearance.Options.UseForeColor = true;
                }

                foreach (GridView view in _tumViewler)
                {
                    GridRenkleriniGuncelle(view);
                }

                MenuRenkleriniGuncelle();
                AiDurumunuGuncelle();
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        private void GridRenkleriniGuncelle(GridView view)
        {
            view.Appearance.Row.BackColor = _renkKartYuzey;
            view.Appearance.Row.ForeColor = _renkMetin;
            view.Appearance.Row.Options.UseBackColor = true;
            view.Appearance.Row.Options.UseForeColor = true;

            view.Appearance.EvenRow.BackColor = _renkZebra;
            view.Appearance.EvenRow.ForeColor = _renkMetin;
            view.Appearance.EvenRow.Options.UseBackColor = true;
            view.Appearance.EvenRow.Options.UseForeColor = true;

            view.Appearance.HeaderPanel.ForeColor = _renkBaslik;
            view.Appearance.HeaderPanel.Options.UseForeColor = true;

            view.Appearance.FocusedRow.BackColor = _renkSeciliSatir;
            view.Appearance.FocusedRow.ForeColor = _karanlikMod ? Color.White : Color.FromArgb(15, 23, 42);
            view.Appearance.FocusedRow.Options.UseBackColor = true;
            view.Appearance.FocusedRow.Options.UseForeColor = true;

            view.Appearance.HideSelectionRow.BackColor = _karanlikMod ? Color.FromArgb(51, 65, 85) : Color.FromArgb(226, 232, 240);
            view.Appearance.HideSelectionRow.ForeColor = _renkMetin;
            view.Appearance.HideSelectionRow.Options.UseBackColor = true;
            view.Appearance.HideSelectionRow.Options.UseForeColor = true;
        }

        private Panel BoslukOlustur(DockStyle dock = DockStyle.Top, int boyut = 8)
        {
            Panel p = new Panel { Dock = dock };
            if (dock == DockStyle.Top || dock == DockStyle.Bottom)
            {
                p.Height = boyut;
            }
            else
            {
                p.Width = boyut;
            }
            _boslukPanelleri.Add(p);
            return p;
        }

        private PanelControl AltOzetPaneliOlustur(string baslik, MemoEdit memo)
        {
            PanelControl panel = new PanelControl { Dock = DockStyle.Bottom, Height = 122, Padding = new Padding(12, 8, 12, 10) };
            LabelControl lbl = new LabelControl
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 22,
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold) }
            };
            _bolumBaslikList.Add(lbl);

            memo.Dock = DockStyle.Fill;
            memo.Properties.ReadOnly = true;
            memo.Properties.ScrollBars = ScrollBars.Vertical;
            memo.Properties.Appearance.Font = new Font("Segoe UI", 9.5f);
            _ozetKutulari.Add(memo);

            panel.Controls.Add(memo);
            panel.Controls.Add(lbl);
            return panel;
        }

        private void KargolarSekmesiniOlustur(XtraTabPage sayfa)
        {
            Panel kpiPanel = BoslukOlustur(DockStyle.Top, 104);
            kpiPanel.Padding = new Padding(0, 0, 0, 8);
            TableLayoutPanel kpiGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1 };
            for (int i = 0; i < 4; i++)
            {
                kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            }
            kpiGrid.Controls.Add(KpiKartiOlustur("TOPLAM KARGO", _lblToplamKargo, "Kayıtlı tüm gönderiler", Color.FromArgb(37, 99, 235)), 0, 0);
            kpiGrid.Controls.Add(KpiKartiOlustur("DAĞITIMDA", _lblDagitimda, "Kuryede aktif teslimat", Color.FromArgb(217, 119, 6)), 1, 0);
            kpiGrid.Controls.Add(KpiKartiOlustur("GECİKMEDE", _lblGecikmede, "Öncelikli takip gerekli", Color.FromArgb(220, 38, 38)), 2, 0);
            kpiGrid.Controls.Add(KpiKartiOlustur("TOPLAM GELİR", _lblToplamGelir, "İptaller hariç ciro", Color.FromArgb(22, 163, 74)), 3, 0);
            kpiPanel.Controls.Add(kpiGrid);

            PanelControl aracCubugu = new PanelControl { Dock = DockStyle.Top, Height = 58 };
            FlowLayoutPanel butonAkisi = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 10, 10, 8),
                WrapContents = false,
                AutoScroll = true
            };

            SimpleButton btnYeni = ButonOlustur("Yeni Kargo", 108, BtnYeniKargo_Click, RenkBirincil, Color.White);
            SimpleButton btnGuncelle = ButonOlustur("Güncelle", 92, BtnKargoGuncelle_Click);
            SimpleButton btnDurum = ButonOlustur("Durum Güncelle", 124, BtnKargoDurum_Click);
            SimpleButton btnKuryeAta = ButonOlustur("Kurye Ata", 95, BtnKuryeAta_Click);
            SimpleButton btnPdfFis = ButonOlustur("PDF Fişi", 92, BtnKargoFisiPdf_Click, RenkRapor, Color.White);
            SimpleButton btnPdfListe = ButonOlustur("PDF Liste", 94, BtnKargoListesiPdf_Click, RenkRapor, Color.White);
            SimpleButton btnSil = ButonOlustur("Sil", 74, BtnKargoSil_Click, RenkTehlike, Color.White);
            SimpleButton btnYenile = ButonOlustur("Yenile", 80, (_, _) => KargolariYukle());

            _txtKargoAra.Properties.NullValuePrompt = "Takip no, müşteri, şube ara...";
            _txtKargoAra.Properties.NullValuePromptShowForEmptyValue = true;
            _txtKargoAra.Properties.Appearance.Font = new Font("Segoe UI", 9.5f);
            _txtKargoAra.Size = new Size(215, 32);
            _txtKargoAra.Margin = new Padding(12, 3, 6, 3);
            _txtKargoAra.EditValueChanged += (_, _) => FiltreliKargolariGoster();

            _cmbDurumFiltre.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _cmbDurumFiltre.Properties.Appearance.Font = new Font("Segoe UI", 9.5f);
            _cmbDurumFiltre.Properties.Items.Add("Tüm Durumlar");
            foreach (KargoDurumu durum in Enum.GetValues<KargoDurumu>())
            {
                _cmbDurumFiltre.Properties.Items.Add(durum);
            }
            _cmbDurumFiltre.SelectedIndex = 0;
            _cmbDurumFiltre.Size = new Size(148, 32);
            _cmbDurumFiltre.Margin = new Padding(4, 3, 4, 3);
            _cmbDurumFiltre.SelectedIndexChanged += (_, _) => FiltreliKargolariGoster();

            butonAkisi.Controls.AddRange(new Control[]
            {
                btnYeni, btnGuncelle, btnDurum, btnKuryeAta, btnPdfFis, btnPdfListe, btnSil, btnYenile, _txtKargoAra, _cmbDurumFiltre
            });
            aracCubugu.Controls.Add(butonAkisi);

            SplitContainerControl bolme = new SplitContainerControl
            {
                Dock = DockStyle.Fill,
                SplitterPosition = 430,
                FixedPanel = SplitFixedPanel.Panel2,
                Horizontal = true
            };

            GridAyarla(_gridKargolar, _viewKargolar, true, false);
            _viewKargolar.FocusedRowChanged += (_, _) => SeciliKargoDetayiniYukle();
            _viewKargolar.RowCellStyle += ViewDurum_RowCellStyle;
            bolme.Panel1.Controls.Add(_gridKargolar);

            PanelControl sagUstPanel = new PanelControl { Dock = DockStyle.Top, Height = 170, Padding = new Padding(10) };
            LabelControl lblOzetBaslik = new LabelControl
            {
                Text = "SEÇİLİ KARGO ÖZETİ",
                Dock = DockStyle.Top,
                Height = 24,
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold) }
            };
            _bolumBaslikList.Add(lblOzetBaslik);

            _txtSeciliKargoOzet.Dock = DockStyle.Fill;
            _txtSeciliKargoOzet.Properties.ReadOnly = true;
            _txtSeciliKargoOzet.Properties.ScrollBars = ScrollBars.Vertical;
            _txtSeciliKargoOzet.Properties.Appearance.Font = new Font("Segoe UI", 9.5f);
            _ozetKutulari.Add(_txtSeciliKargoOzet);
            sagUstPanel.Controls.Add(_txtSeciliKargoOzet);
            sagUstPanel.Controls.Add(lblOzetBaslik);

            PanelControl sagAltPanel = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(10) };
            LabelControl lblHareketBaslik = new LabelControl
            {
                Text = "HAREKET GEÇMİŞİ",
                Dock = DockStyle.Top,
                Height = 24,
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold) }
            };
            _bolumBaslikList.Add(lblHareketBaslik);

            GridAyarla(_gridHareketler, _viewHareketler, false, true);
            _viewHareketler.RowCellStyle += ViewDurum_RowCellStyle;
            sagAltPanel.Controls.Add(_gridHareketler);
            sagAltPanel.Controls.Add(lblHareketBaslik);

            bolme.Panel2.Controls.Add(sagAltPanel);
            bolme.Panel2.Controls.Add(BoslukOlustur(DockStyle.Top, 8));
            bolme.Panel2.Controls.Add(sagUstPanel);

            sayfa.Controls.Add(bolme);
            sayfa.Controls.Add(BoslukOlustur(DockStyle.Top, 8));
            sayfa.Controls.Add(aracCubugu);
            sayfa.Controls.Add(kpiPanel);
        }

        private void MusterilerSekmesiniOlustur(XtraTabPage sayfa)
        {
            Panel kpiPanel = BoslukOlustur(DockStyle.Top, 104);
            kpiPanel.Padding = new Padding(0, 0, 0, 8);
            TableLayoutPanel kpiGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            for (int i = 0; i < 3; i++)
            {
                kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            }
            kpiGrid.Controls.Add(KpiKartiOlustur("TOPLAM MÜŞTERİ", _lblToplamMusteri, "Kayıtlı gönderici ve alıcılar", Color.FromArgb(37, 99, 235)), 0, 0);
            kpiGrid.Controls.Add(KpiKartiOlustur("KURUMSAL", _lblKurumsalMusteri, "Firma ve kurum hesapları", Color.FromArgb(15, 118, 110)), 1, 0);
            kpiGrid.Controls.Add(KpiKartiOlustur("BİREYSEL", _lblBireyselMusteri, "Bireysel müşteri kayıtları", Color.FromArgb(217, 119, 6)), 2, 0);
            kpiPanel.Controls.Add(kpiGrid);

            PanelControl aracCubugu = new PanelControl { Dock = DockStyle.Top, Height = 58 };
            FlowLayoutPanel akis = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10, 10, 10, 8), WrapContents = false };

            _txtMusteriAra.Properties.NullValuePrompt = "Müşteri adı, telefon, şehir ara...";
            _txtMusteriAra.Properties.NullValuePromptShowForEmptyValue = true;
            _txtMusteriAra.Properties.Appearance.Font = new Font("Segoe UI", 9.5f);
            _txtMusteriAra.Size = new Size(260, 32);
            _txtMusteriAra.Margin = new Padding(12, 3, 6, 3);
            _txtMusteriAra.EditValueChanged += (_, _) => FiltreliMusterileriGoster();

            akis.Controls.AddRange(new Control[]
            {
                ButonOlustur("Yeni Müşteri", 118, BtnYeniMusteri_Click, RenkBirincil, Color.White),
                ButonOlustur("Güncelle", 92, BtnMusteriGuncelle_Click),
                ButonOlustur("PDF Liste", 96, (_, _) => TabloPdfKaydet(_gridMusteriler, "Müşteri Listesi Raporu", "MusteriListesi"), RenkRapor, Color.White),
                ButonOlustur("Sil", 74, BtnMusteriSil_Click, RenkTehlike, Color.White),
                ButonOlustur("Yenile", 80, (_, _) => MusterileriYukle()),
                _txtMusteriAra
            });
            aracCubugu.Controls.Add(akis);

            GridAyarla(_gridMusteriler, _viewMusteriler, true, true);
            _viewMusteriler.FocusedRowChanged += (_, _) => SeciliMusteriOzetiniYukle();

            sayfa.Controls.Add(_gridMusteriler);
            sayfa.Controls.Add(BoslukOlustur(DockStyle.Bottom, 8));
            sayfa.Controls.Add(AltOzetPaneliOlustur("SEÇİLİ MÜŞTERİ ÖZETİ", _txtMusteriOzet));
            sayfa.Controls.Add(BoslukOlustur(DockStyle.Top, 8));
            sayfa.Controls.Add(aracCubugu);
            sayfa.Controls.Add(kpiPanel);
        }

        private void SubelerSekmesiniOlustur(XtraTabPage sayfa)
        {
            Panel kpiPanel = BoslukOlustur(DockStyle.Top, 104);
            kpiPanel.Padding = new Padding(0, 0, 0, 8);
            TableLayoutPanel kpiGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            for (int i = 0; i < 3; i++)
            {
                kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            }
            kpiGrid.Controls.Add(KpiKartiOlustur("TOPLAM ŞUBE", _lblToplamSube, "Sistemde kayıtlı tüm şubeler", Color.FromArgb(37, 99, 235)), 0, 0);
            kpiGrid.Controls.Add(KpiKartiOlustur("AKTİF ŞUBE", _lblAktifSube, "Hizmet veren şube sayısı", Color.FromArgb(22, 163, 74)), 1, 0);
            kpiGrid.Controls.Add(KpiKartiOlustur("HİZMET VERİLEN ŞEHİR", _lblSubeSehir, "Farklı il kapsama sayısı", Color.FromArgb(15, 118, 110)), 2, 0);
            kpiPanel.Controls.Add(kpiGrid);

            PanelControl aracCubugu = new PanelControl { Dock = DockStyle.Top, Height = 58 };
            FlowLayoutPanel akis = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10, 10, 10, 8), WrapContents = false };

            _txtSubeAra.Properties.NullValuePrompt = "Şube kodu, adı veya şehir ara...";
            _txtSubeAra.Properties.NullValuePromptShowForEmptyValue = true;
            _txtSubeAra.Properties.Appearance.Font = new Font("Segoe UI", 9.5f);
            _txtSubeAra.Size = new Size(260, 32);
            _txtSubeAra.Margin = new Padding(12, 3, 6, 3);
            _txtSubeAra.EditValueChanged += (_, _) => FiltreliSubeleriGoster();

            akis.Controls.AddRange(new Control[]
            {
                ButonOlustur("Yeni Şube", 108, BtnYeniSube_Click, RenkBirincil, Color.White),
                ButonOlustur("Güncelle", 92, BtnSubeGuncelle_Click),
                ButonOlustur("PDF Liste", 96, (_, _) => TabloPdfKaydet(_gridSubeler, "Şube Listesi Raporu", "SubeListesi"), RenkRapor, Color.White),
                ButonOlustur("Sil", 74, BtnSubeSil_Click, RenkTehlike, Color.White),
                ButonOlustur("Yenile", 80, (_, _) => SubeleriYukle()),
                _txtSubeAra
            });
            aracCubugu.Controls.Add(akis);

            GridAyarla(_gridSubeler, _viewSubeler, true, true);
            _viewSubeler.FocusedRowChanged += (_, _) => SeciliSubeOzetiniYukle();

            sayfa.Controls.Add(_gridSubeler);
            sayfa.Controls.Add(BoslukOlustur(DockStyle.Bottom, 8));
            sayfa.Controls.Add(AltOzetPaneliOlustur("SEÇİLİ ŞUBE ÖZETİ", _txtSubeOzet));
            sayfa.Controls.Add(BoslukOlustur(DockStyle.Top, 8));
            sayfa.Controls.Add(aracCubugu);
            sayfa.Controls.Add(kpiPanel);
        }

        private void KuryelerSekmesiniOlustur(XtraTabPage sayfa)
        {
            Panel kpiPanel = BoslukOlustur(DockStyle.Top, 104);
            kpiPanel.Padding = new Padding(0, 0, 0, 8);
            TableLayoutPanel kpiGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            for (int i = 0; i < 3; i++)
            {
                kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            }
            kpiGrid.Controls.Add(KpiKartiOlustur("TOPLAM KURYE", _lblToplamKurye, "Kayıtlı dağıtım personeli", Color.FromArgb(37, 99, 235)), 0, 0);
            kpiGrid.Controls.Add(KpiKartiOlustur("MÜSAİT KURYE", _lblMusaitKurye, "Göreve hazır personel", Color.FromArgb(22, 163, 74)), 1, 0);
            kpiGrid.Controls.Add(KpiKartiOlustur("DAĞITIMDA", _lblDagitimdaKurye, "Sahada aktif kuryeler", Color.FromArgb(217, 119, 6)), 2, 0);
            kpiPanel.Controls.Add(kpiGrid);

            PanelControl aracCubugu = new PanelControl { Dock = DockStyle.Top, Height = 58 };
            FlowLayoutPanel akis = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10, 10, 10, 8), WrapContents = false };

            _txtKuryeAra.Properties.NullValuePrompt = "Kurye adı, plaka veya araç ara...";
            _txtKuryeAra.Properties.NullValuePromptShowForEmptyValue = true;
            _txtKuryeAra.Properties.Appearance.Font = new Font("Segoe UI", 9.5f);
            _txtKuryeAra.Size = new Size(260, 32);
            _txtKuryeAra.Margin = new Padding(12, 3, 6, 3);
            _txtKuryeAra.EditValueChanged += (_, _) => FiltreliKuryeleriGoster();

            akis.Controls.AddRange(new Control[]
            {
                ButonOlustur("Yeni Kurye", 108, BtnYeniKurye_Click, RenkBirincil, Color.White),
                ButonOlustur("Güncelle", 92, BtnKuryeGuncelle_Click),
                ButonOlustur("PDF Liste", 96, (_, _) => TabloPdfKaydet(_gridKuryeler, "Kurye Listesi Raporu", "KuryeListesi"), RenkRapor, Color.White),
                ButonOlustur("Sil", 74, BtnKuryeSil_Click, RenkTehlike, Color.White),
                ButonOlustur("Yenile", 80, (_, _) => KuryeleriYukle()),
                _txtKuryeAra
            });
            aracCubugu.Controls.Add(akis);

            GridAyarla(_gridKuryeler, _viewKuryeler, true, true);
            _viewKuryeler.RowCellStyle += ViewKuryeDurum_RowCellStyle;
            _viewKuryeler.FocusedRowChanged += (_, _) => SeciliKuryeOzetiniYukle();

            sayfa.Controls.Add(_gridKuryeler);
            sayfa.Controls.Add(BoslukOlustur(DockStyle.Bottom, 8));
            sayfa.Controls.Add(AltOzetPaneliOlustur("SEÇİLİ KURYE ÖZETİ", _txtKuryeOzet));
            sayfa.Controls.Add(BoslukOlustur(DockStyle.Top, 8));
            sayfa.Controls.Add(aracCubugu);
            sayfa.Controls.Add(kpiPanel);
        }

        private void YapayZekaSekmesiniOlustur(XtraTabPage sayfa)
        {
            PanelControl ustPanel = new PanelControl { Dock = DockStyle.Top, Height = 122, Padding = new Padding(12) };

            _lblAiDurum.Dock = DockStyle.Top;
            _lblAiDurum.Height = 24;
            _lblAiDurum.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            FlowLayoutPanel soruSatiri = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 42,
                Padding = new Padding(0, 4, 0, 0),
                WrapContents = false
            };

            _txtAiSoru.Properties.NullValuePrompt = "Örn: Gecikmede olan kargoları özetle veya gelir dağılımını yorumla...";
            _txtAiSoru.Properties.NullValuePromptShowForEmptyValue = true;
            _txtAiSoru.Properties.Appearance.Font = new Font("Segoe UI", 9.5f);
            _txtAiSoru.Size = new Size(560, 32);
            _txtAiSoru.Margin = new Padding(0, 2, 8, 2);

            ButonStiliUygula(_btnAiSor, "Asistana Sor", 125, BtnAiSor_Click, RenkBirincil, Color.White);

            soruSatiri.Controls.Add(_txtAiSoru);
            soruSatiri.Controls.Add(_btnAiSor);

            FlowLayoutPanel hazirButonlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(0, 4, 0, 0),
                WrapContents = false
            };

            ButonStiliUygula(_btnAiRiskAnalizi, "Gecikme Riski Analizi (AI)", 180, BtnAiRiskAnalizi_Click);
            ButonStiliUygula(_btnAiKargoOzet, "Seçili Kargo Özeti (AI)", 165, BtnAiKargoOzet_Click);
            ButonStiliUygula(_btnAiMusteriMesaj, "Müşteri Mesajı Üret (AI)", 170, BtnAiMusteriMesaj_Click);
            SimpleButton btnRiskYenile = ButonOlustur("Risk Tablosunu Yenile", 155, (_, _) => RiskTablosunuYukle());
            SimpleButton btnRiskPdf = ButonOlustur("Risk PDF Raporu", 138, (_, _) => TabloPdfKaydet(_gridRiskler, "Kargo Gecikme Riski Raporu", "GecikmeRiskiRaporu"), RenkRapor, Color.White);
            SimpleButton btnApiAnahtar = ButonOlustur("API Anahtarı", 118, BtnApiAnahtari_Click, Color.FromArgb(71, 85, 105), Color.White);

            hazirButonlar.Controls.AddRange(new Control[]
            {
                _btnAiRiskAnalizi, _btnAiKargoOzet, _btnAiMusteriMesaj, btnRiskYenile, btnRiskPdf, btnApiAnahtar
            });

            ustPanel.Controls.Add(hazirButonlar);
            ustPanel.Controls.Add(soruSatiri);
            ustPanel.Controls.Add(_lblAiDurum);

            SplitContainerControl bolme = new SplitContainerControl
            {
                Dock = DockStyle.Fill,
                SplitterPosition = 580
            };

            PanelControl solPanel = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(10) };
            LabelControl lblYanitBaslik = new LabelControl
            {
                Text = "YAPAY ZEKA (ML.NET / GEMİNİ) YANITI",
                Dock = DockStyle.Top,
                Height = 24,
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold) }
            };
            _bolumBaslikList.Add(lblYanitBaslik);

            _txtAiYanit.Dock = DockStyle.Fill;
            _txtAiYanit.Properties.ReadOnly = true;
            _txtAiYanit.Properties.ScrollBars = ScrollBars.Vertical;
            _txtAiYanit.Properties.Appearance.Font = new Font("Segoe UI", 10f);
            _ozetKutulari.Add(_txtAiYanit);
            solPanel.Controls.Add(_txtAiYanit);
            solPanel.Controls.Add(lblYanitBaslik);
            bolme.Panel1.Controls.Add(solPanel);

            PanelControl sagPanel = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(10) };
            LabelControl lblRiskBaslik = new LabelControl
            {
                Text = "CANLI ML.NET GECİKME TAHMİNİ VE RİSK SKORLARI",
                Dock = DockStyle.Top,
                Height = 24,
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold) }
            };
            _bolumBaslikList.Add(lblRiskBaslik);

            GridAyarla(_gridRiskler, _viewRiskler, false, true);
            _viewRiskler.RowCellStyle += ViewRiskler_RowCellStyle;
            sagPanel.Controls.Add(_gridRiskler);
            sagPanel.Controls.Add(lblRiskBaslik);
            bolme.Panel2.Controls.Add(sagPanel);

            sayfa.Controls.Add(bolme);
            sayfa.Controls.Add(BoslukOlustur(DockStyle.Top, 8));
            sayfa.Controls.Add(ustPanel);
        }

        private Panel KpiKartiOlustur(string baslik, LabelControl degerEtiketi, string altNot, Color vurguRengi)
        {
            Panel kartDis = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 10, 0),
                Padding = new Padding(0)
            };
            kartDis.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rect = new Rectangle(0, 0, kartDis.Width - 1, kartDis.Height - 1);
                using GraphicsPath path = YuvarlatilmisYolOlustur(rect, 14);
                using Pen pen = new Pen(_renkKartKenar, 1.5f);
                e.Graphics.DrawPath(pen, path);
            };
            Yuvarlat(kartDis, 14);
            _kpiKartDisList.Add(kartDis);

            Panel solSerit = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = vurguRengi };
            Panel icerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 8, 12, 8) };
            _kpiIcerikList.Add(icerik);

            Label lblBaslik = new Label
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Height = 18,
                Font = new Font("Segoe UI", 8f, FontStyle.Bold)
            };
            _kpiBaslikList.Add(lblBaslik);

            degerEtiketi.AutoSizeMode = LabelAutoSizeMode.None;
            degerEtiketi.Dock = DockStyle.Fill;
            degerEtiketi.Appearance.ForeColor = vurguRengi;
            degerEtiketi.Appearance.Font = new Font("Segoe UI", 17f, FontStyle.Bold);
            degerEtiketi.Appearance.TextOptions.VAlignment = VertAlignment.Center;
            degerEtiketi.Appearance.Options.UseForeColor = true;
            degerEtiketi.Appearance.Options.UseFont = true;
            degerEtiketi.Appearance.Options.UseTextOptions = true;

            Label lblAltNot = new Label
            {
                Text = altNot,
                Dock = DockStyle.Bottom,
                Height = 16,
                Font = new Font("Segoe UI", 8f, FontStyle.Regular)
            };
            _kpiAltNotList.Add(lblAltNot);

            icerik.Controls.Add(degerEtiketi);
            icerik.Controls.Add(lblAltNot);
            icerik.Controls.Add(lblBaslik);

            kartDis.Controls.Add(icerik);
            kartDis.Controls.Add(solSerit);
            return kartDis;
        }

        private static SimpleButton ButonOlustur(
            string metin,
            int genislik,
            EventHandler tiklama,
            Color? arkaPlan = null,
            Color? yaziRengi = null)
        {
            SimpleButton btn = new SimpleButton();
            ButonStiliUygula(btn, metin, genislik, tiklama, arkaPlan, yaziRengi);
            return btn;
        }

        private static void ButonStiliUygula(
            SimpleButton btn,
            string metin,
            int genislik,
            EventHandler tiklama,
            Color? arkaPlan = null,
            Color? yaziRengi = null)
        {
            btn.Text = metin;
            btn.Size = new Size(genislik, 34);
            btn.Margin = new Padding(0, 1, 6, 1);
            btn.Appearance.Font = new Font("Segoe UI", 9f, arkaPlan.HasValue ? FontStyle.Bold : FontStyle.Regular);
            btn.Appearance.Options.UseFont = true;
            if (arkaPlan.HasValue)
            {
                btn.ButtonStyle = BorderStyles.NoBorder;
                btn.Appearance.BackColor = arkaPlan.Value;
                btn.Appearance.ForeColor = yaziRengi ?? Color.White;
                btn.Appearance.Options.UseBackColor = true;
                btn.Appearance.Options.UseForeColor = true;
            }
            btn.Click += tiklama;
            Yuvarlat(btn, 10);
        }

        private void GridAyarla(GridControl grid, GridView view, bool filtreSatiriAcik, bool otomatikGenislik)
        {
            grid.Dock = DockStyle.Fill;
            grid.MainView = view;
            view.GridControl = grid;
            grid.ViewCollection.Add(view);

            view.OptionsBehavior.Editable = false;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowAutoFilterRow = filtreSatiriAcik;
            view.OptionsView.ColumnAutoWidth = otomatikGenislik;
            view.OptionsView.EnableAppearanceEvenRow = true;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;
            view.FocusRectStyle = DrawFocusRectStyle.RowFocus;
            view.RowHeight = 36;
            view.ColumnPanelRowHeight = 40;
            view.Appearance.Row.Font = new Font("Segoe UI", 9.5f);
            view.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.25f, FontStyle.Bold);

            _tumViewler.Add(view);
        }

        private static void SutunlariGizle(GridView view, params string[] alanAdlari)
        {
            foreach (string alan in alanAdlari)
            {
                GridColumn? col = view.Columns[alan];
                if (col != null)
                {
                    col.Visible = false;
                }
            }
        }

        private static void SutunGenislik(GridView view, string alanAdi, int genislik, string? bicim = null)
        {
            GridColumn? col = view.Columns[alanAdi];
            if (col == null)
            {
                return;
            }

            col.Width = genislik;
            col.MinWidth = Math.Min(genislik, 85);
            if (!string.IsNullOrEmpty(bicim))
            {
                col.DisplayFormat.FormatType = bicim.StartsWith("c", StringComparison.OrdinalIgnoreCase)
                    ? FormatType.Numeric
                    : FormatType.DateTime;
                col.DisplayFormat.FormatString = bicim;
            }
        }

        private void ViewDurum_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName != "Durum")
            {
                return;
            }

            string? metin = e.CellValue?.ToString();
            if (string.IsNullOrEmpty(metin))
            {
                return;
            }

            e.Appearance.Font = new Font("Segoe UI", 9.25f, FontStyle.Bold);
            e.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
            e.Appearance.ForeColor = metin switch
            {
                "TeslimEdildi" => _karanlikMod ? Color.FromArgb(74, 222, 128) : Color.FromArgb(21, 128, 61),
                "Gecikmede" => _karanlikMod ? Color.FromArgb(248, 113, 113) : Color.FromArgb(185, 28, 28),
                "Dagitimda" => _karanlikMod ? Color.FromArgb(251, 191, 36) : Color.FromArgb(180, 83, 9),
                "Yolda" => _karanlikMod ? Color.FromArgb(96, 165, 250) : Color.FromArgb(29, 78, 216),
                "IptalEdildi" => Color.FromArgb(148, 163, 184),
                _ => _renkMetin
            };
        }

        private void ViewKuryeDurum_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName != "Durum")
            {
                return;
            }

            string? metin = e.CellValue?.ToString();
            e.Appearance.Font = new Font("Segoe UI", 9.25f, FontStyle.Bold);
            e.Appearance.ForeColor = metin switch
            {
                "Musait" => _karanlikMod ? Color.FromArgb(74, 222, 128) : Color.FromArgb(21, 128, 61),
                "Dagitimda" => _karanlikMod ? Color.FromArgb(251, 191, 36) : Color.FromArgb(180, 83, 9),
                "Izinli" => _karanlikMod ? Color.FromArgb(96, 165, 250) : Color.FromArgb(29, 78, 216),
                _ => Color.FromArgb(148, 163, 184)
            };
        }

        private void ViewRiskler_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName != "RiskSeviyesi" && e.Column.FieldName != "RiskPuani")
            {
                return;
            }

            string? seviye = _viewRiskler.GetRowCellValue(e.RowHandle, "RiskSeviyesi")?.ToString();
            e.Appearance.Font = new Font("Segoe UI", 9.25f, FontStyle.Bold);
            e.Appearance.ForeColor = seviye switch
            {
                "Kritik" => _karanlikMod ? Color.FromArgb(248, 113, 113) : Color.FromArgb(153, 27, 27),
                "Yüksek" => _karanlikMod ? Color.FromArgb(252, 165, 165) : Color.FromArgb(220, 38, 38),
                "Orta" => _karanlikMod ? Color.FromArgb(251, 191, 36) : Color.FromArgb(180, 83, 9),
                _ => _karanlikMod ? Color.FromArgb(74, 222, 128) : Color.FromArgb(21, 128, 61)
            };
        }

        private void TumVerileriYenile()
        {
            KargolariYukle();
            MusterileriYukle();
            SubeleriYukle();
            KuryeleriYukle();
            RiskTablosunuYukle();
            AiDurumunuGuncelle();
        }

        private void KargolariYukle()
        {
            try
            {
                _onbellekKargolar = _kargoServisi.TumunuGetir();
                _sonSeciliKargoId = -1;

                _lblToplamKargo.Text = _onbellekKargolar.Count.ToString();
                _lblDagitimda.Text = _onbellekKargolar.Count(k => k.Durum == KargoDurumu.Dagitimda).ToString();
                DateTime simdi = DateTime.Now;
                _lblGecikmede.Text = _onbellekKargolar.Count(k =>
                    k.Durum == KargoDurumu.Gecikmede ||
                    (k.Durum != KargoDurumu.TeslimEdildi && k.Durum != KargoDurumu.IptalEdildi && k.TahminiTeslimTarihi < simdi)).ToString();
                _lblToplamGelir.Text = _onbellekKargolar
                    .Where(k => k.Durum != KargoDurumu.IptalEdildi)
                    .Sum(k => k.Ucret)
                    .ToString("C2");

                FiltreliKargolariGoster();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Kargo Listeleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltreliKargolariGoster()
        {
            KargoDurumu? durumFiltresi = _cmbDurumFiltre.EditValue is KargoDurumu durum ? durum : null;
            string aranan = _txtKargoAra.Text.Trim();

            IEnumerable<KargoBase> kaynak = _onbellekKargolar;
            if (durumFiltresi.HasValue)
            {
                kaynak = kaynak.Where(k => k.Durum == durumFiltresi.Value);
            }

            List<KargoListeItem> liste = kaynak.Select(k => new KargoListeItem
            {
                Id = k.Id,
                TakipNo = k.TakipNo,
                KargoTuru = k.KargoTuruAdi,
                GondericiAdi = k.Gonderici?.AdSoyad ?? "-",
                AliciAdi = k.Alici?.AdSoyad ?? "-",
                CikisSubesi = k.CikisSubesi?.SubeAdi ?? "-",
                VarisSubesi = k.VarisSubesi?.SubeAdi ?? "-",
                KuryeAdi = k.Kurye?.AdSoyad ?? "Atanmadı",
                AgirlikKg = k.AgirlikKg,
                Desi = k.Desi,
                MesafeKm = k.MesafeKm,
                Ucret = k.Ucret,
                Durum = k.Durum,
                OlusturmaTarihi = k.OlusturmaTarihi,
                TahminiTeslimTarihi = k.TahminiTeslimTarihi,
                TeslimTarihi = k.TeslimTarihi,
                Aciklama = k.Aciklama
            }).ToList();

            if (!string.IsNullOrEmpty(aranan))
            {
                liste = liste.Where(item =>
                        item.TakipNo.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                        item.GondericiAdi.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                        item.AliciAdi.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                        item.CikisSubesi.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                        item.VarisSubesi.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                        item.KargoTuru.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                        item.Aciklama.Contains(aranan, StringComparison.CurrentCultureIgnoreCase))
                    .ToList();
            }

            _viewKargolar.BeginDataUpdate();
            try
            {
                _gridKargolar.DataSource = liste;
                if (_viewKargolar.Columns.Count == 0)
                {
                    _viewKargolar.PopulateColumns();
                    SutunlariGizle(_viewKargolar, "Id", "Desi", "MesafeKm", "OlusturmaTarihi", "TeslimTarihi", "Aciklama");
                    SutunGenislik(_viewKargolar, "TakipNo", 172);
                    SutunGenislik(_viewKargolar, "KargoTuru", 120);
                    SutunGenislik(_viewKargolar, "GondericiAdi", 150);
                    SutunGenislik(_viewKargolar, "AliciAdi", 150);
                    SutunGenislik(_viewKargolar, "CikisSubesi", 155);
                    SutunGenislik(_viewKargolar, "VarisSubesi", 155);
                    SutunGenislik(_viewKargolar, "KuryeAdi", 120);
                    SutunGenislik(_viewKargolar, "AgirlikKg", 92);
                    SutunGenislik(_viewKargolar, "Ucret", 105, "c2");
                    SutunGenislik(_viewKargolar, "Durum", 112);
                    SutunGenislik(_viewKargolar, "TahminiTeslimTarihi", 118, "dd.MM.yyyy");
                }
            }
            finally
            {
                _viewKargolar.EndDataUpdate();
            }

            SeciliKargoDetayiniYukle();
        }

        private void SeciliKargoDetayiniYukle()
        {
            if (_viewKargolar.GetFocusedRow() is not KargoListeItem secili)
            {
                _sonSeciliKargoId = -1;
                _txtSeciliKargoOzet.Text = "Detay görüntülemek için listeden bir kargo seçin.";
                _gridHareketler.DataSource = null;
                return;
            }

            if (secili.Id == _sonSeciliKargoId)
            {
                return;
            }

            _sonSeciliKargoId = secili.Id;

            try
            {
                KargoBase? detay = _onbellekKargolar.FirstOrDefault(k => k.Id == secili.Id);
                if (detay != null)
                {
                    _txtSeciliKargoOzet.Text =
                        $"Takip No: {detay.TakipNo}\r\n" +
                        $"Tür: {detay.KargoTuruAdi}   |   Durum: {detay.Durum}\r\n" +
                        $"Gönderici: {detay.Gonderici?.AdSoyad ?? "-"}   →   Alıcı: {detay.Alici?.AdSoyad ?? "-"}\r\n" +
                        $"Güzergah: {detay.CikisSubesi?.SubeAdi ?? "-"} → {detay.VarisSubesi?.SubeAdi ?? "-"}\r\n" +
                        $"Ölçü: {detay.AgirlikKg:0.##} kg / {detay.Desi:0.##} desi / {detay.MesafeKm:0.##} km\r\n" +
                        $"Ücret: {detay.Ucret:C2}   |   Tahmini Teslim: {detay.TahminiTeslimTarihi:dd.MM.yyyy}\r\n" +
                        $"Açıklama: {(string.IsNullOrWhiteSpace(detay.Aciklama) ? "-" : detay.Aciklama)}";
                }
                else
                {
                    _txtSeciliKargoOzet.Text = string.Empty;
                }

                List<KargoHareketi> hareketler = _kargoServisi.HareketleriGetir(secili.Id);
                _viewHareketler.BeginDataUpdate();
                try
                {
                    _gridHareketler.DataSource = hareketler;
                    if (_viewHareketler.Columns.Count == 0)
                    {
                        _viewHareketler.PopulateColumns();
                        SutunlariGizle(_viewHareketler, "Id", "OlusturmaTarihi", "GuncellemeTarihi");
                        SutunGenislik(_viewHareketler, "IslemTarihi", 118, "dd.MM.yyyy HH:mm");
                        SutunGenislik(_viewHareketler, "Durum", 95);
                        SutunGenislik(_viewHareketler, "Lokasyon", 130);
                        SutunGenislik(_viewHareketler, "Aciklama", 170);
                    }
                }
                finally
                {
                    _viewHareketler.EndDataUpdate();
                }
            }
            catch (Exception ex)
            {
                _txtSeciliKargoOzet.Text = $"Detay alınamadı: {ex.Message}";
            }
        }

        private void MusterileriYukle()
        {
            try
            {
                _onbellekMusteriler = _musteriServisi.TumunuGetir();
                _lblToplamMusteri.Text = _onbellekMusteriler.Count.ToString();
                _lblKurumsalMusteri.Text = _onbellekMusteriler.Count(m => m.KurumsalMi).ToString();
                _lblBireyselMusteri.Text = _onbellekMusteriler.Count(m => !m.KurumsalMi).ToString();
                FiltreliMusterileriGoster();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Müşteri Listeleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltreliMusterileriGoster()
        {
            string aranan = _txtMusteriAra.Text.Trim();
            List<Musteri> liste = string.IsNullOrEmpty(aranan)
                ? _onbellekMusteriler
                : _onbellekMusteriler.Where(m =>
                    m.AdSoyad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                    m.Telefon.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                    m.Sehir.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                    (m.Eposta != null && m.Eposta.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)) ||
                    (m.VergiNo != null && m.VergiNo.Contains(aranan, StringComparison.CurrentCultureIgnoreCase))).ToList();

            _viewMusteriler.BeginDataUpdate();
            try
            {
                _gridMusteriler.DataSource = liste;
                if (_viewMusteriler.Columns.Count == 0)
                {
                    _viewMusteriler.PopulateColumns();
                    SutunlariGizle(_viewMusteriler, "Id", "OlusturmaTarihi", "GuncellemeTarihi");
                }
            }
            finally
            {
                _viewMusteriler.EndDataUpdate();
            }

            SeciliMusteriOzetiniYukle();
        }

        private void SeciliMusteriOzetiniYukle()
        {
            if (_viewMusteriler.GetFocusedRow() is not Musteri secili)
            {
                _txtMusteriOzet.Text = "Detay görüntülemek için listeden bir müşteri seçin.";
                return;
            }

            int gonderilen = _onbellekKargolar.Count(k => k.GondericiId == secili.Id);
            int alinan = _onbellekKargolar.Count(k => k.AliciId == secili.Id);

            _txtMusteriOzet.Text =
                $"Müşteri: {secili.AdSoyad}   |   Tip: {(secili.KurumsalMi ? "Kurumsal" : "Bireysel")}   |   Vergi/TC: {secili.VergiNo ?? "-"}\r\n" +
                $"Telefon: {secili.Telefon}   |   E-Posta: {secili.Eposta ?? "-"}   |   Şehir: {secili.Sehir}\r\n" +
                $"Adres: {secili.Adres}\r\n" +
                $"Gönderici Olduğu Kargo Sayısı: {gonderilen}   |   Alıcı Olduğu Kargo Sayısı: {alinan}";
        }

        private void SubeleriYukle()
        {
            try
            {
                _onbellekSubeler = _subeServisi.TumunuGetir();
                _lblToplamSube.Text = _onbellekSubeler.Count.ToString();
                _lblAktifSube.Text = _onbellekSubeler.Count(s => s.AktifMi).ToString();
                _lblSubeSehir.Text = _onbellekSubeler.Select(s => s.Sehir).Distinct(StringComparer.CurrentCultureIgnoreCase).Count().ToString();
                FiltreliSubeleriGoster();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Şube Listeleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltreliSubeleriGoster()
        {
            string aranan = _txtSubeAra.Text.Trim();
            List<Sube> liste = string.IsNullOrEmpty(aranan)
                ? _onbellekSubeler
                : _onbellekSubeler.Where(s =>
                    s.SubeKodu.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                    s.SubeAdi.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                    s.Sehir.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                    s.Ilce.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)).ToList();

            _viewSubeler.BeginDataUpdate();
            try
            {
                _gridSubeler.DataSource = liste;
                if (_viewSubeler.Columns.Count == 0)
                {
                    _viewSubeler.PopulateColumns();
                    SutunlariGizle(_viewSubeler, "Id", "OlusturmaTarihi", "GuncellemeTarihi");
                }
            }
            finally
            {
                _viewSubeler.EndDataUpdate();
            }

            SeciliSubeOzetiniYukle();
        }

        private void SeciliSubeOzetiniYukle()
        {
            if (_viewSubeler.GetFocusedRow() is not Sube secili)
            {
                _txtSubeOzet.Text = "Detay görüntülemek için listeden bir şube seçin.";
                return;
            }

            int kuryeSayisi = _onbellekKuryeler.Count(k => k.SubeId == secili.Id);
            int cikisSayisi = _onbellekKargolar.Count(k => k.CikisSubesiId == secili.Id);
            int varisSayisi = _onbellekKargolar.Count(k => k.VarisSubesiId == secili.Id);

            _txtSubeOzet.Text =
                $"Şube: {secili.SubeKodu} - {secili.SubeAdi}   |   Durum: {(secili.AktifMi ? "Aktif" : "Pasif")}\r\n" +
                $"Konum: {secili.Sehir} / {secili.Ilce}   |   Telefon: {secili.Telefon}\r\n" +
                $"Adres: {secili.Adres}\r\n" +
                $"Bağlı Kurye Sayısı: {kuryeSayisi}   |   Çıkış Kargosu: {cikisSayisi}   |   Varış Kargosu: {varisSayisi}";
        }

        private void KuryeleriYukle()
        {
            try
            {
                _onbellekKuryeler = _kuryeServisi.TumunuGetir();
                _lblToplamKurye.Text = _onbellekKuryeler.Count.ToString();
                _lblMusaitKurye.Text = _onbellekKuryeler.Count(k => k.Durum == KuryeDurumu.Musait).ToString();
                _lblDagitimdaKurye.Text = _onbellekKuryeler.Count(k => k.Durum == KuryeDurumu.Dagitimda).ToString();
                FiltreliKuryeleriGoster();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Kurye Listeleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltreliKuryeleriGoster()
        {
            string aranan = _txtKuryeAra.Text.Trim();
            List<Kurye> liste = string.IsNullOrEmpty(aranan)
                ? _onbellekKuryeler
                : _onbellekKuryeler.Where(k =>
                    k.AdSoyad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                    k.AracPlaka.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                    k.AracTipi.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                    k.Telefon.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)).ToList();

            _viewKuryeler.BeginDataUpdate();
            try
            {
                _gridKuryeler.DataSource = liste;
                if (_viewKuryeler.Columns.Count == 0)
                {
                    _viewKuryeler.PopulateColumns();
                    SutunlariGizle(_viewKuryeler, "Id", "OlusturmaTarihi", "GuncellemeTarihi");
                }
            }
            finally
            {
                _viewKuryeler.EndDataUpdate();
            }

            SeciliKuryeOzetiniYukle();
        }

        private void SeciliKuryeOzetiniYukle()
        {
            if (_viewKuryeler.GetFocusedRow() is not Kurye secili)
            {
                _txtKuryeOzet.Text = "Detay görüntülemek için listeden bir kurye seçin.";
                return;
            }

            int atanan = _onbellekKargolar.Count(k => k.KuryeId == secili.Id);
            int aktif = _onbellekKargolar.Count(k => k.KuryeId == secili.Id && k.Durum != KargoDurumu.TeslimEdildi && k.Durum != KargoDurumu.IptalEdildi);

            _txtKuryeOzet.Text =
                $"Kurye: {secili.AdSoyad}   |   Durum: {secili.Durum}   |   Telefon: {secili.Telefon}\r\n" +
                $"Bağlı Şube: {secili.Sube?.SubeAdi ?? "-"}\r\n" +
                $"Araç Bilgisi: {secili.AracTipi} ({secili.AracPlaka})\r\n" +
                $"Toplam Atanmış Kargo: {atanan}   |   Devam Eden Teslimat: {aktif}";
        }

        private void RiskTablosunuYukle()
        {
            try
            {
                _viewRiskler.BeginDataUpdate();
                try
                {
                    _gridRiskler.DataSource = _riskAnalizcisi.TumRiskleriHesapla(_onbellekKargolar);
                    if (_viewRiskler.Columns.Count == 0)
                    {
                        _viewRiskler.PopulateColumns();
                    }
                }
                finally
                {
                    _viewRiskler.EndDataUpdate();
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Risk Hesaplama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AiDurumunuGuncelle()
        {
            bool bulutHazir = _yapayZekaServisi.BulutAktifMi();
            _lblAiDurum.Text = bulutHazir
                ? "Yapay Zeka Durumu: ML.NET Yerel Model + Gemini API Hazır"
                : "Yapay Zeka Durumu: ML.NET Yerel Makine Öğrenmesi Hazır (Ücretsiz & İnternetsiz Çalışır)";
            _lblAiDurum.Appearance.ForeColor = _karanlikMod
                ? Color.FromArgb(74, 222, 128)
                : Color.FromArgb(21, 128, 61);
        }

        private void BtnYeniKargo_Click(object? sender, EventArgs e)
        {
            using KargoForm form = new KargoForm(_kargoServisi, _musteriServisi, _subeServisi, _kuryeServisi) { Icon = Icon };
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                KargolariYukle();
                MusterileriYukle();
                SubeleriYukle();
                KuryeleriYukle();
                RiskTablosunuYukle();
            }
        }

        private void BtnKargoGuncelle_Click(object? sender, EventArgs e)
        {
            if (_viewKargolar.GetFocusedRow() is not KargoListeItem secili)
            {
                XtraMessageBox.Show("Lütfen güncellenecek kargoyu seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            KargoBase? kargo = _kargoServisi.DetayliGetir(secili.Id);
            if (kargo == null)
            {
                XtraMessageBox.Show("Seçili kargo bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using KargoForm form = new KargoForm(_kargoServisi, _musteriServisi, _subeServisi, _kuryeServisi, kargo) { Icon = Icon };
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                KargolariYukle();
                RiskTablosunuYukle();
            }
        }

        private void BtnKargoDurum_Click(object? sender, EventArgs e)
        {
            if (_viewKargolar.GetFocusedRow() is not KargoListeItem secili)
            {
                XtraMessageBox.Show("Lütfen durumu güncellenecek kargoyu seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using KargoDurumForm form = new KargoDurumForm(_kargoServisi, _subeServisi, secili.Id, secili.TakipNo, secili.Durum) { Icon = Icon };
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                KargolariYukle();
                RiskTablosunuYukle();
            }
        }

        private void BtnKuryeAta_Click(object? sender, EventArgs e)
        {
            if (_viewKargolar.GetFocusedRow() is not KargoListeItem secili)
            {
                XtraMessageBox.Show("Lütfen kurye atanacak kargoyu seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using XtraForm dialog = new XtraForm
            {
                Text = $"Kurye Ata — {secili.TakipNo}",
                Size = new Size(380, 160),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                Icon = Icon
            };

            LookUpEdit lkpKurye = new LookUpEdit { Location = new Point(20, 25), Size = new Size(325, 26) };
            lkpKurye.Properties.DataSource = _kuryeServisi.TumunuGetir();
            lkpKurye.Properties.DisplayMember = "AdSoyad";
            lkpKurye.Properties.ValueMember = "Id";
            lkpKurye.Properties.NullText = "Kurye seçiniz (boş = atamayı kaldır)...";
            lkpKurye.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", "Kurye"));
            lkpKurye.Properties.Columns.Add(new LookUpColumnInfo("AracPlaka", "Plaka"));
            lkpKurye.Properties.Columns.Add(new LookUpColumnInfo("Durum", "Durum"));

            SimpleButton btnTamam = new SimpleButton { Text = "Kaydet", Location = new Point(165, 70), Size = new Size(85, 30) };
            SimpleButton btnIptal = new SimpleButton { Text = "İptal", Location = new Point(260, 70), Size = new Size(85, 30) };
            btnTamam.Click += (_, _) => dialog.DialogResult = DialogResult.OK;
            btnIptal.Click += (_, _) => dialog.DialogResult = DialogResult.Cancel;

            dialog.Controls.AddRange(new Control[] { lkpKurye, btnTamam, btnIptal });
            dialog.AcceptButton = btnTamam;
            dialog.CancelButton = btnIptal;

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    int? kuryeId = lkpKurye.EditValue is int id ? id : null;
                    _kargoServisi.KuryeAta(secili.Id, kuryeId);
                    KargolariYukle();
                    KuryeleriYukle();
                    RiskTablosunuYukle();
                }
                catch (Exception ex)
                {
                    XtraMessageBox.Show(ex.Message, "Kurye Atama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnKargoFisiPdf_Click(object? sender, EventArgs e)
        {
            if (_viewKargolar.GetFocusedRow() is not KargoListeItem secili)
            {
                XtraMessageBox.Show("Lütfen PDF fişi oluşturulacak kargoyu seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            KargoBase? kargo = _kargoServisi.DetayliGetir(secili.Id);
            if (kargo == null)
            {
                XtraMessageBox.Show("Seçili kargo bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Kargo Gönderi Fişini PDF Olarak Kaydet",
                Filter = "PDF Dosyası (*.pdf)|*.pdf",
                FileName = $"KargoFisi_{kargo.TakipNo}.pdf"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _raporServisi.KargoFisiPdfOlustur(kargo, dialog.FileName);
                PdfAcOnayiSor(dialog.FileName);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "PDF Oluşturma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnKargoListesiPdf_Click(object? sender, EventArgs e)
        {
            TabloPdfKaydet(_gridKargolar, "Kargo Listesi Raporu", "KargoListesi");
        }

        private void TabloPdfKaydet(GridControl grid, string baslik, string dosyaOnEki)
        {
            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = $"{baslik} PDF Olarak Kaydet",
                Filter = "PDF Dosyası (*.pdf)|*.pdf",
                FileName = $"{dosyaOnEki}_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _raporServisi.TabloPdfAktar(grid, baslik, dialog.FileName);
                PdfAcOnayiSor(dialog.FileName);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "PDF Aktarma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PdfAcOnayiSor(string dosyaYolu)
        {
            if (XtraMessageBox.Show(
                $"PDF başarıyla oluşturuldu:\n{dosyaYolu}\n\nŞimdi açmak ister misiniz?",
                "PDF Hazır",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information) == DialogResult.Yes)
            {
                Process.Start(new ProcessStartInfo(dosyaYolu) { UseShellExecute = true });
            }
        }

        private void BtnKargoSil_Click(object? sender, EventArgs e)
        {
            if (_viewKargolar.GetFocusedRow() is not KargoListeItem secili)
            {
                XtraMessageBox.Show("Lütfen silinecek kargoyu seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (XtraMessageBox.Show($"{secili.TakipNo} numaralı kargo silinsin mi?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _kargoServisi.Sil(secili.Id);
                KargolariYukle();
                MusterileriYukle();
                SubeleriYukle();
                KuryeleriYukle();
                RiskTablosunuYukle();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnYeniMusteri_Click(object? sender, EventArgs e)
        {
            using MusteriForm form = new MusteriForm(_musteriServisi) { Icon = Icon };
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                MusterileriYukle();
            }
        }

        private void BtnMusteriGuncelle_Click(object? sender, EventArgs e)
        {
            if (_viewMusteriler.GetFocusedRow() is not Musteri secili)
            {
                XtraMessageBox.Show("Lütfen güncellenecek müşteriyi seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using MusteriForm form = new MusteriForm(_musteriServisi, secili) { Icon = Icon };
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                MusterileriYukle();
                KargolariYukle();
            }
        }

        private void BtnMusteriSil_Click(object? sender, EventArgs e)
        {
            if (_viewMusteriler.GetFocusedRow() is not Musteri secili)
            {
                XtraMessageBox.Show("Lütfen silinecek müşteriyi seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (XtraMessageBox.Show($"{secili.AdSoyad} silinsin mi?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _musteriServisi.Sil(secili.Id);
                MusterileriYukle();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnYeniSube_Click(object? sender, EventArgs e)
        {
            using SubeForm form = new SubeForm(_subeServisi) { Icon = Icon };
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                SubeleriYukle();
            }
        }

        private void BtnSubeGuncelle_Click(object? sender, EventArgs e)
        {
            if (_viewSubeler.GetFocusedRow() is not Sube secili)
            {
                XtraMessageBox.Show("Lütfen güncellenecek şubeyi seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SubeForm form = new SubeForm(_subeServisi, secili) { Icon = Icon };
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                SubeleriYukle();
                KargolariYukle();
                KuryeleriYukle();
            }
        }

        private void BtnSubeSil_Click(object? sender, EventArgs e)
        {
            if (_viewSubeler.GetFocusedRow() is not Sube secili)
            {
                XtraMessageBox.Show("Lütfen silinecek şubeyi seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (XtraMessageBox.Show($"{secili.SubeAdi} silinsin mi?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _subeServisi.Sil(secili.Id);
                SubeleriYukle();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnYeniKurye_Click(object? sender, EventArgs e)
        {
            using KuryeForm form = new KuryeForm(_kuryeServisi, _subeServisi) { Icon = Icon };
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                KuryeleriYukle();
                SubeleriYukle();
            }
        }

        private void BtnKuryeGuncelle_Click(object? sender, EventArgs e)
        {
            if (_viewKuryeler.GetFocusedRow() is not Kurye secili)
            {
                XtraMessageBox.Show("Lütfen güncellenecek kuryeyi seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using KuryeForm form = new KuryeForm(_kuryeServisi, _subeServisi, secili) { Icon = Icon };
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                KuryeleriYukle();
                KargolariYukle();
                SubeleriYukle();
            }
        }

        private void BtnKuryeSil_Click(object? sender, EventArgs e)
        {
            if (_viewKuryeler.GetFocusedRow() is not Kurye secili)
            {
                XtraMessageBox.Show("Lütfen silinecek kuryeyi seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (XtraMessageBox.Show($"{secili.AdSoyad} silinsin mi?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _kuryeServisi.Sil(secili.Id);
                KuryeleriYukle();
                KargolariYukle();
                SubeleriYukle();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnApiAnahtari_Click(object? sender, EventArgs e)
        {
            using XtraForm dialog = new XtraForm
            {
                Text = "Gemini API Anahtarı Ayarı",
                Size = new Size(460, 185),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                Icon = Icon
            };

            LabelControl lblBilgi = new LabelControl
            {
                Text = "Google Gemini API anahtarınızı yapıştırın (sadece yerel appsettings.json dosyasına kaydedilir):",
                AutoSizeMode = LabelAutoSizeMode.None,
                Location = new Point(20, 18),
                Size = new Size(405, 34),
                Appearance = { TextOptions = { WordWrap = WordWrap.Wrap } }
            };

            TextEdit txtAnahtar = new TextEdit
            {
                Location = new Point(20, 58),
                Size = new Size(405, 28)
            };
            txtAnahtar.Properties.UseSystemPasswordChar = true;
            txtAnahtar.Text = AppConfig.GetAiApiKey() ?? string.Empty;

            SimpleButton btnKaydet = new SimpleButton { Text = "Kaydet", Location = new Point(240, 100), Size = new Size(88, 32) };
            SimpleButton btnIptal = new SimpleButton { Text = "İptal", Location = new Point(337, 100), Size = new Size(88, 32) };
            btnKaydet.Click += (_, _) => dialog.DialogResult = DialogResult.OK;
            btnIptal.Click += (_, _) => dialog.DialogResult = DialogResult.Cancel;

            dialog.Controls.AddRange(new Control[] { lblBilgi, txtAnahtar, btnKaydet, btnIptal });
            dialog.AcceptButton = btnKaydet;
            dialog.CancelButton = btnIptal;

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                AppConfig.SaveAiApiKey(txtAnahtar.Text);
                _yapayZekaServisi.BulutDurumunuSifirla();
                AiDurumunuGuncelle();
                XtraMessageBox.Show("Gemini API anahtarı yerel appsettings.json dosyasına kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void BtnAiSor_Click(object? sender, EventArgs e)
        {
            await AiIslemiCalistirAsync(() => _yapayZekaServisi.SoruSorAsync(_txtAiSoru.Text));
        }

        private async void BtnAiRiskAnalizi_Click(object? sender, EventArgs e)
        {
            await AiIslemiCalistirAsync(() => _yapayZekaServisi.GecikmeRiskAnaliziYapAsync());
        }

        private async void BtnAiKargoOzet_Click(object? sender, EventArgs e)
        {
            int? kargoId = SeciliVeyaRiskKargoIdGetir();
            if (kargoId == null)
            {
                XtraMessageBox.Show("Lütfen Kargolar veya Risk tablosundan bir kargo seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await AiIslemiCalistirAsync(() => _yapayZekaServisi.KargoOzetleAsync(kargoId.Value));
        }

        private async void BtnAiMusteriMesaj_Click(object? sender, EventArgs e)
        {
            int? kargoId = SeciliVeyaRiskKargoIdGetir();
            if (kargoId == null)
            {
                XtraMessageBox.Show("Lütfen Kargolar veya Risk tablosundan bir kargo seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await AiIslemiCalistirAsync(() => _yapayZekaServisi.MusteriBilgilendirmeMesajiUretAsync(kargoId.Value));
        }

        private int? SeciliVeyaRiskKargoIdGetir()
        {
            if (_viewRiskler.GetFocusedRow() is KargoRiskRaporu seciliRisk)
            {
                return seciliRisk.KargoId;
            }

            if (_viewKargolar.GetFocusedRow() is KargoListeItem seciliKargo)
            {
                return seciliKargo.Id;
            }

            return null;
        }

        private async Task AiIslemiCalistirAsync(Func<Task<AiYanitSonucu>> islem)
        {
            AiButonlariniAyarla(false);
            _txtAiYanit.Text = "Gemini AI yanıtı hazırlanıyor, lütfen bekleyin...";

            try
            {
                AiYanitSonucu sonuc = await islem();
                if (sonuc.BasariliMi)
                {
                    _txtAiYanit.Text = $"[{sonuc.ModelAdi} · {sonuc.OlusturmaTarihi:HH:mm:ss}]\r\n\r\n{sonuc.YanitMetni}";
                }
                else
                {
                    _txtAiYanit.Text = $"Uyarı: {sonuc.HataMesaji}";
                    XtraMessageBox.Show(sonuc.HataMesaji ?? "AI yanıtı alınamadı.", "Yapay Zeka Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                _txtAiYanit.Text = $"Hata: {ex.Message}";
                XtraMessageBox.Show(ex.Message, "Yapay Zeka Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                AiDurumunuGuncelle();
                AiButonlariniAyarla(true);
            }
        }

        private void AiButonlariniAyarla(bool aktif)
        {
            _btnAiSor.Enabled = aktif;
            _btnAiRiskAnalizi.Enabled = aktif;
            _btnAiKargoOzet.Enabled = aktif;
            _btnAiMusteriMesaj.Enabled = aktif;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _yapayZekaServisi.Dispose();
            foreach (Bitmap ikon in _menuIkonlari)
            {
                ikon.Dispose();
            }
            _ikonGunes?.Dispose();
            _ikonAy?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
