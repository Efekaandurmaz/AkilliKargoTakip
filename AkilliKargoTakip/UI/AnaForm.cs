using System.Diagnostics;
using AkilliKargoTakip.Entities;
using AkilliKargoTakip.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;

namespace AkilliKargoTakip.UI
{
    public class AnaForm : XtraForm
    {
        private readonly IKargoServisi _kargoServisi = new KargoServisi();
        private readonly IMusteriServisi _musteriServisi = new MusteriServisi();
        private readonly ISubeServisi _subeServisi = new SubeServisi();
        private readonly IKuryeServisi _kuryeServisi = new KuryeServisi();
        private readonly GeminiYapayZekaServisi _yapayZekaServisi;
        private readonly KargoRiskAnalizcisi _riskAnalizcisi = new KargoRiskAnalizcisi();
        private readonly IRaporServisi _raporServisi = new PdfRaporServisi();

        private readonly XtraTabControl _tabControl = new XtraTabControl();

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

        private readonly TextEdit _txtMusteriAra = new TextEdit();
        private readonly GridControl _gridMusteriler = new GridControl();
        private readonly GridView _viewMusteriler = new GridView();

        private readonly GridControl _gridSubeler = new GridControl();
        private readonly GridView _viewSubeler = new GridView();

        private readonly GridControl _gridKuryeler = new GridControl();
        private readonly GridView _viewKuryeler = new GridView();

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
            _yapayZekaServisi = new GeminiYapayZekaServisi(_kargoServisi);

            Text = "Akıllı Kargo ve Teslimat Takip Otomasyonu";
            Size = new Size(1280, 780);
            StartPosition = FormStartPosition.CenterScreen;

            ArayuzuOlustur();
            TumVerileriYenile();
        }

        private void ArayuzuOlustur()
        {
            _tabControl.Dock = DockStyle.Fill;

            XtraTabPage tabKargolar = new XtraTabPage { Text = "Kargolar" };
            XtraTabPage tabMusteriler = new XtraTabPage { Text = "Müşteriler" };
            XtraTabPage tabSubeler = new XtraTabPage { Text = "Şubeler" };
            XtraTabPage tabKuryeler = new XtraTabPage { Text = "Kuryeler" };
            XtraTabPage tabAi = new XtraTabPage { Text = "Yapay Zeka & Risk Analizi" };

            KargolarSekmesiniOlustur(tabKargolar);
            MusterilerSekmesiniOlustur(tabMusteriler);
            SubelerSekmesiniOlustur(tabSubeler);
            KuryelerSekmesiniOlustur(tabKuryeler);
            YapayZekaSekmesiniOlustur(tabAi);

            _tabControl.TabPages.AddRange(new[] { tabKargolar, tabMusteriler, tabSubeler, tabKuryeler, tabAi });
            Controls.Add(_tabControl);
        }

        private void KargolarSekmesiniOlustur(XtraTabPage sayfa)
        {
            PanelControl kpiPanel = new PanelControl { Dock = DockStyle.Top, Height = 74, Padding = new Padding(8) };
            TableLayoutPanel kpiGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1 };
            for (int i = 0; i < 4; i++)
            {
                kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            }
            kpiGrid.Controls.Add(KpiKartiOlustur("Toplam Kargo", _lblToplamKargo, Color.SteelBlue), 0, 0);
            kpiGrid.Controls.Add(KpiKartiOlustur("Dağıtımda", _lblDagitimda, Color.DarkOrange), 1, 0);
            kpiGrid.Controls.Add(KpiKartiOlustur("Gecikmede", _lblGecikmede, Color.Firebrick), 2, 0);
            kpiGrid.Controls.Add(KpiKartiOlustur("Toplam Gelir", _lblToplamGelir, Color.SeaGreen), 3, 0);
            kpiPanel.Controls.Add(kpiGrid);

            PanelControl aracCubugu = new PanelControl { Dock = DockStyle.Top, Height = 52 };
            FlowLayoutPanel butonAkisi = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(8, 8, 8, 6),
                WrapContents = false,
                AutoScroll = true
            };

            SimpleButton btnYeni = ButonOlustur("Yeni Kargo", 105, BtnYeniKargo_Click);
            SimpleButton btnGuncelle = ButonOlustur("Güncelle", 90, BtnKargoGuncelle_Click);
            SimpleButton btnDurum = ButonOlustur("Durum Güncelle", 120, BtnKargoDurum_Click);
            SimpleButton btnKuryeAta = ButonOlustur("Kurye Ata", 95, BtnKuryeAta_Click);
            SimpleButton btnPdfFis = ButonOlustur("PDF Fişi", 85, BtnKargoFisiPdf_Click);
            SimpleButton btnPdfListe = ButonOlustur("PDF Liste", 90, BtnKargoListesiPdf_Click);
            SimpleButton btnSil = ButonOlustur("Sil", 75, BtnKargoSil_Click);
            SimpleButton btnYenile = ButonOlustur("Yenile", 80, (_, _) => KargolariYukle());

            _txtKargoAra.Properties.NullValuePrompt = "Takip no, müşteri, şube ara...";
            _txtKargoAra.Properties.NullValuePromptShowForEmptyValue = true;
            _txtKargoAra.Size = new Size(210, 28);
            _txtKargoAra.Margin = new Padding(12, 3, 6, 3);
            _txtKargoAra.EditValueChanged += (_, _) => KargolariYukle();

            _cmbDurumFiltre.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _cmbDurumFiltre.Properties.Items.Add("Tüm Durumlar");
            foreach (KargoDurumu durum in Enum.GetValues<KargoDurumu>())
            {
                _cmbDurumFiltre.Properties.Items.Add(durum);
            }
            _cmbDurumFiltre.SelectedIndex = 0;
            _cmbDurumFiltre.Size = new Size(145, 28);
            _cmbDurumFiltre.Margin = new Padding(4, 3, 4, 3);
            _cmbDurumFiltre.SelectedIndexChanged += (_, _) => KargolariYukle();

            butonAkisi.Controls.AddRange(new Control[]
            {
                btnYeni, btnGuncelle, btnDurum, btnKuryeAta, btnPdfFis, btnPdfListe, btnSil, btnYenile, _txtKargoAra, _cmbDurumFiltre
            });
            aracCubugu.Controls.Add(butonAkisi);

            SplitContainerControl bolme = new SplitContainerControl
            {
                Dock = DockStyle.Fill,
                SplitterPosition = 820,
                FixedPanel = SplitFixedPanel.Panel2
            };

            GridAyarla(_gridKargolar, _viewKargolar, true);
            _viewKargolar.FocusedRowChanged += (_, _) => SeciliKargoDetayiniYukle();
            bolme.Panel1.Controls.Add(_gridKargolar);

            PanelControl sagUstPanel = new PanelControl { Dock = DockStyle.Top, Height = 125, Padding = new Padding(6) };
            LabelControl lblOzetBaslik = new LabelControl
            {
                Text = "Seçili Kargo Özeti",
                Dock = DockStyle.Top,
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold) }
            };
            _txtSeciliKargoOzet.Dock = DockStyle.Fill;
            _txtSeciliKargoOzet.Properties.ReadOnly = true;
            sagUstPanel.Controls.Add(_txtSeciliKargoOzet);
            sagUstPanel.Controls.Add(lblOzetBaslik);

            PanelControl sagAltPanel = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(6) };
            LabelControl lblHareketBaslik = new LabelControl
            {
                Text = "Hareket Geçmişi",
                Dock = DockStyle.Top,
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold) }
            };
            GridAyarla(_gridHareketler, _viewHareketler, false);
            sagAltPanel.Controls.Add(_gridHareketler);
            sagAltPanel.Controls.Add(lblHareketBaslik);

            bolme.Panel2.Controls.Add(sagAltPanel);
            bolme.Panel2.Controls.Add(sagUstPanel);

            sayfa.Controls.Add(bolme);
            sayfa.Controls.Add(aracCubugu);
            sayfa.Controls.Add(kpiPanel);
        }

        private void MusterilerSekmesiniOlustur(XtraTabPage sayfa)
        {
            PanelControl aracCubugu = new PanelControl { Dock = DockStyle.Top, Height = 52 };
            FlowLayoutPanel akis = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8, 8, 8, 6), WrapContents = false };

            _txtMusteriAra.Properties.NullValuePrompt = "Müşteri adı, telefon, şehir ara...";
            _txtMusteriAra.Properties.NullValuePromptShowForEmptyValue = true;
            _txtMusteriAra.Size = new Size(240, 28);
            _txtMusteriAra.Margin = new Padding(12, 3, 6, 3);
            _txtMusteriAra.EditValueChanged += (_, _) => MusterileriYukle();

            akis.Controls.AddRange(new Control[]
            {
                ButonOlustur("Yeni Müşteri", 110, BtnYeniMusteri_Click),
                ButonOlustur("Güncelle", 90, BtnMusteriGuncelle_Click),
                ButonOlustur("Sil", 75, BtnMusteriSil_Click),
                ButonOlustur("Yenile", 80, (_, _) => MusterileriYukle()),
                _txtMusteriAra
            });
            aracCubugu.Controls.Add(akis);

            GridAyarla(_gridMusteriler, _viewMusteriler, true);
            sayfa.Controls.Add(_gridMusteriler);
            sayfa.Controls.Add(aracCubugu);
        }

        private void SubelerSekmesiniOlustur(XtraTabPage sayfa)
        {
            PanelControl aracCubugu = new PanelControl { Dock = DockStyle.Top, Height = 52 };
            FlowLayoutPanel akis = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8, 8, 8, 6), WrapContents = false };

            akis.Controls.AddRange(new Control[]
            {
                ButonOlustur("Yeni Şube", 100, BtnYeniSube_Click),
                ButonOlustur("Güncelle", 90, BtnSubeGuncelle_Click),
                ButonOlustur("Sil", 75, BtnSubeSil_Click),
                ButonOlustur("Yenile", 80, (_, _) => SubeleriYukle())
            });
            aracCubugu.Controls.Add(akis);

            GridAyarla(_gridSubeler, _viewSubeler, true);
            sayfa.Controls.Add(_gridSubeler);
            sayfa.Controls.Add(aracCubugu);
        }

        private void KuryelerSekmesiniOlustur(XtraTabPage sayfa)
        {
            PanelControl aracCubugu = new PanelControl { Dock = DockStyle.Top, Height = 52 };
            FlowLayoutPanel akis = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8, 8, 8, 6), WrapContents = false };

            akis.Controls.AddRange(new Control[]
            {
                ButonOlustur("Yeni Kurye", 100, BtnYeniKurye_Click),
                ButonOlustur("Güncelle", 90, BtnKuryeGuncelle_Click),
                ButonOlustur("Sil", 75, BtnKuryeSil_Click),
                ButonOlustur("Yenile", 80, (_, _) => KuryeleriYukle())
            });
            aracCubugu.Controls.Add(akis);

            GridAyarla(_gridKuryeler, _viewKuryeler, true);
            sayfa.Controls.Add(_gridKuryeler);
            sayfa.Controls.Add(aracCubugu);
        }

        private void YapayZekaSekmesiniOlustur(XtraTabPage sayfa)
        {
            PanelControl ustPanel = new PanelControl { Dock = DockStyle.Top, Height = 104, Padding = new Padding(10) };

            _lblAiDurum.Dock = DockStyle.Top;
            _lblAiDurum.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

            FlowLayoutPanel soruSatiri = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 36,
                Padding = new Padding(0, 6, 0, 0),
                WrapContents = false
            };

            _txtAiSoru.Properties.NullValuePrompt = "Örn: Gecikmede olan kargoları özetle veya gelir dağılımını yorumla...";
            _txtAiSoru.Properties.NullValuePromptShowForEmptyValue = true;
            _txtAiSoru.Size = new Size(520, 28);
            _txtAiSoru.Margin = new Padding(0, 2, 8, 2);

            _btnAiSor.Text = "Asistana Sor";
            _btnAiSor.Size = new Size(115, 28);
            _btnAiSor.Click += BtnAiSor_Click;

            soruSatiri.Controls.Add(_txtAiSoru);
            soruSatiri.Controls.Add(_btnAiSor);

            FlowLayoutPanel hazirButonlar = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 36,
                Padding = new Padding(0, 4, 0, 0),
                WrapContents = false
            };

            _btnAiRiskAnalizi.Text = "Gecikme Riski Analizi (AI)";
            _btnAiRiskAnalizi.Size = new Size(175, 28);
            _btnAiRiskAnalizi.Margin = new Padding(0, 2, 8, 2);
            _btnAiRiskAnalizi.Click += BtnAiRiskAnalizi_Click;

            _btnAiKargoOzet.Text = "Seçili Kargo Özeti (AI)";
            _btnAiKargoOzet.Size = new Size(160, 28);
            _btnAiKargoOzet.Margin = new Padding(0, 2, 8, 2);
            _btnAiKargoOzet.Click += BtnAiKargoOzet_Click;

            _btnAiMusteriMesaj.Text = "Müşteri Mesajı Üret (AI)";
            _btnAiMusteriMesaj.Size = new Size(165, 28);
            _btnAiMusteriMesaj.Margin = new Padding(0, 2, 8, 2);
            _btnAiMusteriMesaj.Click += BtnAiMusteriMesaj_Click;

            SimpleButton btnRiskYenile = ButonOlustur("Risk Tablosunu Yenile", 150, (_, _) => RiskTablosunuYukle());
            SimpleButton btnRiskPdf = ButonOlustur("Risk PDF Raporu", 130, BtnRiskPdf_Click);

            hazirButonlar.Controls.AddRange(new Control[]
            {
                _btnAiRiskAnalizi, _btnAiKargoOzet, _btnAiMusteriMesaj, btnRiskYenile, btnRiskPdf
            });

            ustPanel.Controls.Add(hazirButonlar);
            ustPanel.Controls.Add(soruSatiri);
            ustPanel.Controls.Add(_lblAiDurum);

            SplitContainerControl bolme = new SplitContainerControl
            {
                Dock = DockStyle.Fill,
                SplitterPosition = 640
            };

            PanelControl solPanel = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(8) };
            LabelControl lblYanitBaslik = new LabelControl
            {
                Text = "Gemini AI Yanıtı",
                Dock = DockStyle.Top,
                Appearance = { Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) }
            };
            _txtAiYanit.Dock = DockStyle.Fill;
            _txtAiYanit.Properties.ReadOnly = true;
            _txtAiYanit.Properties.ScrollBars = ScrollBars.Vertical;
            _txtAiYanit.Properties.Appearance.Font = new Font("Segoe UI", 10f);
            solPanel.Controls.Add(_txtAiYanit);
            solPanel.Controls.Add(lblYanitBaslik);
            bolme.Panel1.Controls.Add(solPanel);

            PanelControl sagPanel = new PanelControl { Dock = DockStyle.Fill, Padding = new Padding(8) };
            LabelControl lblRiskBaslik = new LabelControl
            {
                Text = "Canlı Gecikme Riski Skorları (0-100)",
                Dock = DockStyle.Top,
                Appearance = { Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) }
            };
            GridAyarla(_gridRiskler, _viewRiskler, false);
            sagPanel.Controls.Add(_gridRiskler);
            sagPanel.Controls.Add(lblRiskBaslik);
            bolme.Panel2.Controls.Add(sagPanel);

            sayfa.Controls.Add(bolme);
            sayfa.Controls.Add(ustPanel);
        }

        private PanelControl KpiKartiOlustur(string baslik, LabelControl degerEtiketi, Color vurguRengi)
        {
            PanelControl kart = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(4), Padding = new Padding(10, 6, 10, 6) };
            LabelControl lblBaslik = new LabelControl
            {
                Text = baslik,
                Dock = DockStyle.Top,
                Appearance = { ForeColor = Color.DimGray, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold) }
            };
            degerEtiketi.Dock = DockStyle.Fill;
            degerEtiketi.Appearance.ForeColor = vurguRengi;
            degerEtiketi.Appearance.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            kart.Controls.Add(degerEtiketi);
            kart.Controls.Add(lblBaslik);
            return kart;
        }

        private static SimpleButton ButonOlustur(string metin, int genislik, EventHandler tiklama)
        {
            SimpleButton btn = new SimpleButton
            {
                Text = metin,
                Size = new Size(genislik, 30),
                Margin = new Padding(0, 2, 6, 2)
            };
            btn.Click += tiklama;
            return btn;
        }

        private static void GridAyarla(GridControl grid, GridView view, bool filtreSatiriAcik)
        {
            grid.Dock = DockStyle.Fill;
            grid.MainView = view;
            view.GridControl = grid;
            grid.ViewCollection.Add(view);

            view.OptionsBehavior.Editable = false;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowAutoFilterRow = filtreSatiriAcik;
            view.OptionsSelection.EnableAppearanceFocusedCell = false;
            view.FocusRectStyle = DrawFocusRectStyle.RowFocus;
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
                KargoDurumu? durumFiltresi = _cmbDurumFiltre.EditValue is KargoDurumu durum ? durum : null;
                List<KargoListeItem> liste = _kargoServisi.ListeGorunumuGetir(durumFiltresi, _txtKargoAra.Text);
                _gridKargolar.DataSource = liste;
                _viewKargolar.BestFitColumns();

                Dictionary<KargoDurumu, int> dagilim = _kargoServisi.DurumBazliDagilimGetir();
                int toplam = dagilim.Values.Sum();
                _lblToplamKargo.Text = toplam.ToString();
                _lblDagitimda.Text = dagilim[KargoDurumu.Dagitimda].ToString();
                _lblGecikmede.Text = _kargoServisi.GecikenKargolariGetir().Count.ToString();
                _lblToplamGelir.Text = _kargoServisi.ToplamGelirGetir().ToString("C2");

                SeciliKargoDetayiniYukle();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Kargo Listeleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeciliKargoDetayiniYukle()
        {
            if (_viewKargolar.GetFocusedRow() is not KargoListeItem secili)
            {
                _txtSeciliKargoOzet.Text = "Detay görüntülemek için listeden bir kargo seçin.";
                _gridHareketler.DataSource = null;
                return;
            }

            try
            {
                KargoBase? detay = _kargoServisi.DetayliGetir(secili.Id);
                _txtSeciliKargoOzet.Text = detay != null ? detay.OzetBilgiGetir() : string.Empty;
                _gridHareketler.DataSource = _kargoServisi.HareketleriGetir(secili.Id);
                _viewHareketler.BestFitColumns();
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
                _gridMusteriler.DataSource = _musteriServisi.Ara(_txtMusteriAra.Text);
                _viewMusteriler.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Müşteri Listeleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SubeleriYukle()
        {
            try
            {
                _gridSubeler.DataSource = _subeServisi.TumunuGetir();
                _viewSubeler.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Şube Listeleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KuryeleriYukle()
        {
            try
            {
                _gridKuryeler.DataSource = _kuryeServisi.TumunuGetir();
                _viewKuryeler.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Kurye Listeleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RiskTablosunuYukle()
        {
            try
            {
                List<KargoBase> kargolar = _kargoServisi.TumunuGetir();
                _gridRiskler.DataSource = _riskAnalizcisi.TumRiskleriHesapla(kargolar);
                _viewRiskler.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Risk Hesaplama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AiDurumunuGuncelle()
        {
            bool hazir = _yapayZekaServisi.YapilandirildiMi();
            _lblAiDurum.Text = hazir
                ? "Gemini API Durumu: Hazır (Anahtar appsettings.json / ortam değişkeninden yüklendi)"
                : "Gemini API Durumu: Anahtar eksik (appsettings.json içindeki AiSettings:ApiKey alanına anahtarınızı girin)";
            _lblAiDurum.Appearance.ForeColor = hazir ? Color.SeaGreen : Color.DarkOrange;
        }

        private void BtnYeniKargo_Click(object? sender, EventArgs e)
        {
            using KargoForm form = new KargoForm(_kargoServisi, _musteriServisi, _subeServisi, _kuryeServisi);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                KargolariYukle();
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

            using KargoForm form = new KargoForm(_kargoServisi, _musteriServisi, _subeServisi, _kuryeServisi, kargo);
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

            using KargoDurumForm form = new KargoDurumForm(_kargoServisi, _subeServisi, secili.Id, secili.TakipNo, secili.Durum);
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
                MinimizeBox = false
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
            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Kargo Listesini PDF Olarak Kaydet",
                Filter = "PDF Dosyası (*.pdf)|*.pdf",
                FileName = $"KargoListesi_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _raporServisi.TabloPdfAktar(_gridKargolar, "Kargo Listesi Raporu", dialog.FileName);
                PdfAcOnayiSor(dialog.FileName);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "PDF Aktarma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRiskPdf_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Gecikme Riski Raporunu PDF Olarak Kaydet",
                Filter = "PDF Dosyası (*.pdf)|*.pdf",
                FileName = $"GecikmeRiskiRaporu_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _raporServisi.TabloPdfAktar(_gridRiskler, "Kargo Gecikme Riski Raporu", dialog.FileName);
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
                RiskTablosunuYukle();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnYeniMusteri_Click(object? sender, EventArgs e)
        {
            using MusteriForm form = new MusteriForm(_musteriServisi);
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

            using MusteriForm form = new MusteriForm(_musteriServisi, secili);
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
            using SubeForm form = new SubeForm(_subeServisi);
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

            using SubeForm form = new SubeForm(_subeServisi, secili);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                SubeleriYukle();
                KargolariYukle();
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
            using KuryeForm form = new KuryeForm(_kuryeServisi, _subeServisi);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                KuryeleriYukle();
            }
        }

        private void BtnKuryeGuncelle_Click(object? sender, EventArgs e)
        {
            if (_viewKuryeler.GetFocusedRow() is not Kurye secili)
            {
                XtraMessageBox.Show("Lütfen güncellenecek kuryeyi seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using KuryeForm form = new KuryeForm(_kuryeServisi, _subeServisi, secili);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                KuryeleriYukle();
                KargolariYukle();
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
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            base.OnFormClosed(e);
        }
    }
}
