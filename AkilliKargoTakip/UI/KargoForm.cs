using AkilliKargoTakip.Entities;
using AkilliKargoTakip.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AkilliKargoTakip.UI
{
    public class KargoForm : XtraForm
    {
        private readonly IKargoServisi _kargoServisi;
        private readonly IMusteriServisi _musteriServisi;
        private readonly ISubeServisi _subeServisi;
        private readonly IKuryeServisi _kuryeServisi;
        private readonly KargoBase? _duzenlenecek;

        private readonly ComboBoxEdit _cmbTur = new ComboBoxEdit();
        private readonly LookUpEdit _lkpGonderici = new LookUpEdit();
        private readonly LookUpEdit _lkpAlici = new LookUpEdit();
        private readonly LookUpEdit _lkpCikisSubesi = new LookUpEdit();
        private readonly LookUpEdit _lkpVarisSubesi = new LookUpEdit();
        private readonly LookUpEdit _lkpKurye = new LookUpEdit();
        private readonly SpinEdit _spnAgirlik = new SpinEdit();
        private readonly SpinEdit _spnDesi = new SpinEdit();
        private readonly SpinEdit _spnMesafe = new SpinEdit();
        private readonly MemoEdit _txtAciklama = new MemoEdit();

        private readonly PanelControl _pnlStandart = new PanelControl();
        private readonly CheckEdit _chkKapidaOdeme = new CheckEdit();

        private readonly PanelControl _pnlHizli = new PanelControl();
        private readonly ComboBoxEdit _cmbOncelik = new ComboBoxEdit();
        private readonly CheckEdit _chkSms = new CheckEdit();

        private readonly PanelControl _pnlHassas = new PanelControl();
        private readonly SpinEdit _spnSigorta = new SpinEdit();
        private readonly CheckEdit _chkOzelAmbalaj = new CheckEdit();
        private readonly TextEdit _txtKirilganlik = new TextEdit();

        private readonly LabelControl _lblOnizleme = new LabelControl();
        private readonly SimpleButton _btnKaydet = new SimpleButton();
        private readonly SimpleButton _btnIptal = new SimpleButton();

        public KargoForm(
            IKargoServisi kargoServisi,
            IMusteriServisi musteriServisi,
            ISubeServisi subeServisi,
            IKuryeServisi kuryeServisi,
            KargoBase? duzenlenecek = null)
        {
            _kargoServisi = kargoServisi;
            _musteriServisi = musteriServisi;
            _subeServisi = subeServisi;
            _kuryeServisi = kuryeServisi;
            _duzenlenecek = duzenlenecek;

            ArayuzuOlustur();
            VerileriDoldur();
            TurPaneliniGuncelle();
            OnizlemeHesapla();
        }

        private void ArayuzuOlustur()
        {
            Text = _duzenlenecek == null ? "Yeni Kargo Oluştur" : $"Kargo Güncelle — {_duzenlenecek.TakipNo}";
            Size = new Size(540, 625);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            _cmbTur.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _cmbTur.Properties.Items.AddRange(new object[] { "Standart Kargo", "Hızlı Kargo", "Hassas Kargo" });
            _cmbTur.SelectedIndex = 0;
            _cmbTur.SelectedIndexChanged += (_, _) =>
            {
                TurPaneliniGuncelle();
                OnizlemeHesapla();
            };

            List<Musteri> musteriler = _musteriServisi.TumunuGetir();
            LookUpAyarla(_lkpGonderici, musteriler, "AdSoyad", "Gönderici seçiniz...", new LookUpColumnInfo("AdSoyad", "Ad Soyad"), new LookUpColumnInfo("Sehir", "Şehir"));
            LookUpAyarla(_lkpAlici, musteriler, "AdSoyad", "Alıcı seçiniz...", new LookUpColumnInfo("AdSoyad", "Ad Soyad"), new LookUpColumnInfo("Sehir", "Şehir"));

            List<Sube> subeler = _subeServisi.TumunuGetir();
            LookUpAyarla(_lkpCikisSubesi, subeler, "SubeAdi", "Çıkış şubesi seçiniz...", new LookUpColumnInfo("SubeKodu", "Kod"), new LookUpColumnInfo("SubeAdi", "Şube Adı"));
            LookUpAyarla(_lkpVarisSubesi, subeler, "SubeAdi", "Varış şubesi seçiniz...", new LookUpColumnInfo("SubeKodu", "Kod"), new LookUpColumnInfo("SubeAdi", "Şube Adı"));

            List<Kurye> kuryeler = _kuryeServisi.TumunuGetir();
            LookUpAyarla(_lkpKurye, kuryeler, "AdSoyad", "İsteğe bağlı kurye...", new LookUpColumnInfo("AdSoyad", "Kurye"), new LookUpColumnInfo("AracPlaka", "Plaka"));

            SpinAyarla(_spnAgirlik, -10m, 1500m, 0.5m, 2m, true);
            SpinAyarla(_spnDesi, -10m, 1500m, 0.5m, 2m, true);
            SpinAyarla(_spnMesafe, -10m, 6000m, 25m, 350m, true);

            int y = 16;
            AlanEkle("Kargo Türü:", _cmbTur, ref y);
            AlanEkle("Gönderici:", _lkpGonderici, ref y);
            AlanEkle("Alıcı:", _lkpAlici, ref y);
            AlanEkle("Çıkış Şubesi:", _lkpCikisSubesi, ref y);
            AlanEkle("Varış Şubesi:", _lkpVarisSubesi, ref y);
            AlanEkle("Kurye (Opsiyonel):", _lkpKurye, ref y);
            AlanEkle("Ağırlık (kg):", _spnAgirlik, ref y);
            AlanEkle("Desi:", _spnDesi, ref y);
            AlanEkle("Mesafe (km):", _spnMesafe, ref y);

            int ozelPanelY = y;
            StandartPaneliOlustur(ozelPanelY);
            HizliPaneliOlustur(ozelPanelY);
            HassasPaneliOlustur(ozelPanelY);
            y += 108;

            LabelControl lblAciklama = new LabelControl { Text = "Açıklama:", Location = new Point(20, y + 4) };
            _txtAciklama.Location = new Point(155, y);
            _txtAciklama.Size = new Size(345, 52);
            Controls.Add(lblAciklama);
            Controls.Add(_txtAciklama);
            y += 62;

            _lblOnizleme.AutoSizeMode = LabelAutoSizeMode.None;
            _lblOnizleme.Location = new Point(20, y);
            _lblOnizleme.Size = new Size(480, 38);
            _lblOnizleme.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _lblOnizleme.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            Controls.Add(_lblOnizleme);
            y += 46;

            _btnKaydet.Text = "Kaydet";
            _btnKaydet.Location = new Point(310, y);
            _btnKaydet.Size = new Size(90, 32);
            _btnKaydet.Click += BtnKaydet_Click;

            _btnIptal.Text = "İptal";
            _btnIptal.Location = new Point(410, y);
            _btnIptal.Size = new Size(90, 32);
            _btnIptal.Click += (_, _) => DialogResult = DialogResult.Cancel;

            Controls.Add(_btnKaydet);
            Controls.Add(_btnIptal);
            AcceptButton = _btnKaydet;
            CancelButton = _btnIptal;
        }

        private void StandartPaneliOlustur(int y)
        {
            _pnlStandart.Location = new Point(20, y);
            _pnlStandart.Size = new Size(480, 96);
            _chkKapidaOdeme.Text = "Kapıda Ödeme (+25 ₺)";
            _chkKapidaOdeme.Location = new Point(135, 34);
            _chkKapidaOdeme.Size = new Size(220, 22);
            _chkKapidaOdeme.CheckedChanged += (_, _) => OnizlemeHesapla();
            _pnlStandart.Controls.Add(_chkKapidaOdeme);
            Controls.Add(_pnlStandart);
        }

        private void HizliPaneliOlustur(int y)
        {
            _pnlHizli.Location = new Point(20, y);
            _pnlHizli.Size = new Size(480, 96);

            LabelControl lblOncelik = new LabelControl { Text = "Öncelik Seviyesi:", Location = new Point(12, 18) };
            _cmbOncelik.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _cmbOncelik.Properties.Items.AddRange(new object[] { "1 - Aynı Gün (+80 ₺)", "2 - Ertesi Gün (+45 ₺)", "3 - Ekspres (+20 ₺)" });
            _cmbOncelik.SelectedIndex = 1;
            _cmbOncelik.Location = new Point(135, 14);
            _cmbOncelik.Size = new Size(330, 24);
            _cmbOncelik.SelectedIndexChanged += (_, _) => OnizlemeHesapla();

            _chkSms.Text = "SMS Bildirimi Aktif";
            _chkSms.Checked = true;
            _chkSms.Location = new Point(135, 50);
            _chkSms.Size = new Size(200, 22);

            _pnlHizli.Controls.Add(lblOncelik);
            _pnlHizli.Controls.Add(_cmbOncelik);
            _pnlHizli.Controls.Add(_chkSms);
            Controls.Add(_pnlHizli);
        }

        private void HassasPaneliOlustur(int y)
        {
            _pnlHassas.Location = new Point(20, y);
            _pnlHassas.Size = new Size(480, 96);

            LabelControl lblSigorta = new LabelControl { Text = "Sigorta Bedeli (₺):", Location = new Point(12, 12) };
            SpinAyarla(_spnSigorta, -100m, 1000000m, 250m, 2500m, true);
            _spnSigorta.Location = new Point(135, 8);
            _spnSigorta.Size = new Size(150, 24);

            _chkOzelAmbalaj.Text = "Özel Ambalaj (+40 ₺)";
            _chkOzelAmbalaj.Checked = true;
            _chkOzelAmbalaj.Location = new Point(300, 10);
            _chkOzelAmbalaj.Size = new Size(170, 22);
            _chkOzelAmbalaj.CheckedChanged += (_, _) => OnizlemeHesapla();

            LabelControl lblNot = new LabelControl { Text = "Kırılganlık Notu:", Location = new Point(12, 48) };
            _txtKirilganlik.Text = "Kırılabilir ürün - Dikkatli taşıyınız";
            _txtKirilganlik.Location = new Point(135, 44);
            _txtKirilganlik.Size = new Size(330, 24);

            _pnlHassas.Controls.Add(lblSigorta);
            _pnlHassas.Controls.Add(_spnSigorta);
            _pnlHassas.Controls.Add(_chkOzelAmbalaj);
            _pnlHassas.Controls.Add(lblNot);
            _pnlHassas.Controls.Add(_txtKirilganlik);
            Controls.Add(_pnlHassas);
        }

        private void LookUpAyarla(LookUpEdit lkp, object dataSource, string displayMember, string nullText, params LookUpColumnInfo[] kolonlar)
        {
            lkp.Properties.DataSource = dataSource;
            lkp.Properties.DisplayMember = displayMember;
            lkp.Properties.ValueMember = "Id";
            lkp.Properties.NullText = nullText;
            lkp.Properties.Columns.AddRange(kolonlar);
        }

        private void SpinAyarla(SpinEdit spn, decimal min, decimal max, decimal step, decimal varsayilan, bool ondalikli)
        {
            spn.Properties.MinValue = min;
            spn.Properties.MaxValue = max;
            spn.Properties.Increment = step;
            spn.Properties.IsFloatValue = ondalikli;
            spn.Value = varsayilan;
            spn.EditValueChanged += (_, _) => OnizlemeHesapla();
        }

        private void AlanEkle(string etiket, Control kontrol, ref int y)
        {
            LabelControl lbl = new LabelControl { Text = etiket, Location = new Point(20, y + 4) };
            kontrol.Location = new Point(155, y);
            kontrol.Size = new Size(345, 24);
            Controls.Add(lbl);
            Controls.Add(kontrol);
            y += 32;
        }

        private void VerileriDoldur()
        {
            if (_duzenlenecek == null)
            {
                return;
            }

            _cmbTur.SelectedIndex = _duzenlenecek switch
            {
                HizliKargo => 1,
                HassasKargo => 2,
                _ => 0
            };
            _cmbTur.Properties.ReadOnly = true;

            _lkpGonderici.EditValue = _duzenlenecek.GondericiId;
            _lkpAlici.EditValue = _duzenlenecek.AliciId;
            _lkpCikisSubesi.EditValue = _duzenlenecek.CikisSubesiId;
            _lkpVarisSubesi.EditValue = _duzenlenecek.VarisSubesiId;
            _lkpKurye.EditValue = _duzenlenecek.KuryeId;
            _spnAgirlik.Value = (decimal)_duzenlenecek.AgirlikKg;
            _spnDesi.Value = (decimal)_duzenlenecek.Desi;
            _spnMesafe.Value = (decimal)_duzenlenecek.MesafeKm;
            _txtAciklama.Text = _duzenlenecek.Aciklama;

            if (_duzenlenecek is StandartKargo standart)
            {
                _chkKapidaOdeme.Checked = standart.KapidaOdemeMi;
            }
            else if (_duzenlenecek is HizliKargo hizli)
            {
                _cmbOncelik.SelectedIndex = Math.Clamp(hizli.OncelikSeviyesi - 1, 0, 2);
                _chkSms.Checked = hizli.SmsBildirimiAktifMi;
            }
            else if (_duzenlenecek is HassasKargo hassas)
            {
                _spnSigorta.Value = hassas.SigortaBedeli;
                _chkOzelAmbalaj.Checked = hassas.OzelAmbalajGerekliMi;
                _txtKirilganlik.Text = hassas.KirilganlikNotu;
            }
        }

        private void TurPaneliniGuncelle()
        {
            _pnlStandart.Visible = _cmbTur.SelectedIndex == 0;
            _pnlHizli.Visible = _cmbTur.SelectedIndex == 1;
            _pnlHassas.Visible = _cmbTur.SelectedIndex == 2;
        }

        private KargoBase KargoNesnesiOlustur(int gondericiId, int aliciId, int cikisSubesiId, int varisSubesiId)
        {
            double agirlik = (double)_spnAgirlik.Value;
            double desi = (double)_spnDesi.Value;
            double mesafe = (double)_spnMesafe.Value;
            string aciklama = _txtAciklama.Text;

            KargoBase kargo = _cmbTur.SelectedIndex switch
            {
                1 => new HizliKargo(
                    gondericiId,
                    aliciId,
                    cikisSubesiId,
                    varisSubesiId,
                    agirlik,
                    desi,
                    mesafe,
                    _cmbOncelik.SelectedIndex + 1,
                    _chkSms.Checked,
                    aciklama),
                2 => new HassasKargo(
                    gondericiId,
                    aliciId,
                    cikisSubesiId,
                    varisSubesiId,
                    agirlik,
                    desi,
                    mesafe,
                    _spnSigorta.Value,
                    _chkOzelAmbalaj.Checked,
                    _txtKirilganlik.Text,
                    aciklama),
                _ => new StandartKargo(
                    gondericiId,
                    aliciId,
                    cikisSubesiId,
                    varisSubesiId,
                    agirlik,
                    desi,
                    mesafe,
                    _chkKapidaOdeme.Checked,
                    aciklama)
            };

            kargo.KuryeId = _lkpKurye.EditValue is int kuryeId ? kuryeId : null;
            return kargo;
        }

        private void OnizlemeHesapla()
        {
            try
            {
                KargoBase ornek = KargoNesnesiOlustur(1, 2, 1, 2);
                int gun = ornek.TahminiTeslimatGunSayisi();
                string gunMetni = gun == 0 ? "Aynı Gün" : $"{gun} Gün";
                _lblOnizleme.Text = $"Tahmini Ücret ({ornek.KargoTuruAdi}): {ornek.Ucret:C2}  |  Tahmini Teslimat: {gunMetni}";
                _lblOnizleme.Appearance.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                _lblOnizleme.Text = $"Doğrulama Uyarısı: {ex.Message}";
                _lblOnizleme.Appearance.ForeColor = Color.Firebrick;
            }
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_lkpGonderici.EditValue is not int gondericiId)
                {
                    throw new InvalidOperationException("Lütfen gönderici müşteriyi seçiniz.");
                }

                if (_lkpAlici.EditValue is not int aliciId)
                {
                    throw new InvalidOperationException("Lütfen alıcı müşteriyi seçiniz.");
                }

                if (_lkpCikisSubesi.EditValue is not int cikisSubesiId)
                {
                    throw new InvalidOperationException("Lütfen çıkış şubesini seçiniz.");
                }

                if (_lkpVarisSubesi.EditValue is not int varisSubesiId)
                {
                    throw new InvalidOperationException("Lütfen varış şubesini seçiniz.");
                }

                KargoBase kargo = KargoNesnesiOlustur(gondericiId, aliciId, cikisSubesiId, varisSubesiId);

                if (_duzenlenecek == null)
                {
                    _kargoServisi.KargoOlustur(kargo);
                }
                else
                {
                    kargo.Id = _duzenlenecek.Id;
                    kargo.Durum = _duzenlenecek.Durum;
                    _kargoServisi.Guncelle(kargo);
                }

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Kargo Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
