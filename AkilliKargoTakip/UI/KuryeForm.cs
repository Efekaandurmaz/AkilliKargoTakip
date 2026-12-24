using AkilliKargoTakip.Entities;
using AkilliKargoTakip.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AkilliKargoTakip.UI
{
    public class KuryeForm : XtraForm
    {
        private readonly IKuryeServisi _kuryeServisi;
        private readonly ISubeServisi _subeServisi;
        private readonly Kurye? _duzenlenecek;

        private readonly TextEdit _txtAdSoyad = new TextEdit();
        private readonly TextEdit _txtTelefon = new TextEdit();
        private readonly TextEdit _txtAracPlaka = new TextEdit();
        private readonly ComboBoxEdit _cmbAracTipi = new ComboBoxEdit();
        private readonly ComboBoxEdit _cmbDurum = new ComboBoxEdit();
        private readonly LookUpEdit _lkpSube = new LookUpEdit();
        private readonly SimpleButton _btnKaydet = new SimpleButton();
        private readonly SimpleButton _btnIptal = new SimpleButton();

        public KuryeForm(IKuryeServisi kuryeServisi, ISubeServisi subeServisi, Kurye? duzenlenecek = null)
        {
            _kuryeServisi = kuryeServisi;
            _subeServisi = subeServisi;
            _duzenlenecek = duzenlenecek;

            ArayuzuOlustur();
            VerileriDoldur();
        }

        private void ArayuzuOlustur()
        {
            Text = _duzenlenecek == null ? "Yeni Kurye" : "Kurye Güncelle";
            Size = new Size(450, 325);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            _cmbAracTipi.Properties.Items.AddRange(new object[] { "Panelvan", "Motosiklet", "Kamyonet", "Minibüs" });
            _cmbAracTipi.SelectedIndex = 0;

            _cmbDurum.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            foreach (KuryeDurumu durum in Enum.GetValues<KuryeDurumu>())
            {
                _cmbDurum.Properties.Items.Add(durum);
            }
            _cmbDurum.SelectedIndex = 0;

            List<Sube> subeler = _subeServisi.TumunuGetir();
            _lkpSube.Properties.DataSource = subeler;
            _lkpSube.Properties.DisplayMember = "SubeAdi";
            _lkpSube.Properties.ValueMember = "Id";
            _lkpSube.Properties.NullText = "Şube seçiniz...";
            _lkpSube.Properties.Columns.Add(new LookUpColumnInfo("SubeKodu", "Kod"));
            _lkpSube.Properties.Columns.Add(new LookUpColumnInfo("SubeAdi", "Şube Adı"));
            _lkpSube.Properties.Columns.Add(new LookUpColumnInfo("Sehir", "Şehir"));

            int y = 20;
            AlanEkle("Ad Soyad:", _txtAdSoyad, ref y);
            AlanEkle("Telefon:", _txtTelefon, ref y);
            AlanEkle("Araç Plakası:", _txtAracPlaka, ref y);
            AlanEkle("Araç Tipi:", _cmbAracTipi, ref y);
            AlanEkle("Bağlı Şube:", _lkpSube, ref y);
            AlanEkle("Durum:", _cmbDurum, ref y);

            _btnKaydet.Text = "Kaydet";
            _btnKaydet.Location = new Point(225, y + 12);
            _btnKaydet.Size = new Size(90, 32);
            _btnKaydet.Click += BtnKaydet_Click;

            _btnIptal.Text = "İptal";
            _btnIptal.Location = new Point(325, y + 12);
            _btnIptal.Size = new Size(90, 32);
            _btnIptal.Click += (_, _) => DialogResult = DialogResult.Cancel;

            Controls.Add(_btnKaydet);
            Controls.Add(_btnIptal);
            AcceptButton = _btnKaydet;
            CancelButton = _btnIptal;
        }

        private void AlanEkle(string etiket, Control kontrol, ref int y)
        {
            LabelControl lbl = new LabelControl { Text = etiket, Location = new Point(20, y + 4) };
            kontrol.Location = new Point(135, y);
            kontrol.Size = new Size(280, 24);
            Controls.Add(lbl);
            Controls.Add(kontrol);
            y += 34;
        }

        private void VerileriDoldur()
        {
            if (_duzenlenecek == null)
            {
                return;
            }

            _txtAdSoyad.Text = _duzenlenecek.AdSoyad;
            _txtTelefon.Text = _duzenlenecek.Telefon;
            _txtAracPlaka.Text = _duzenlenecek.AracPlaka;
            _cmbAracTipi.Text = _duzenlenecek.AracTipi;
            _lkpSube.EditValue = _duzenlenecek.SubeId;
            _cmbDurum.EditValue = _duzenlenecek.Durum;
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_lkpSube.EditValue is not int subeId)
                {
                    throw new InvalidOperationException("Lütfen bağlı şubeyi seçiniz.");
                }

                KuryeDurumu durum = _cmbDurum.EditValue is KuryeDurumu d ? d : KuryeDurumu.Musait;
                Kurye kurye = new Kurye(
                    _txtAdSoyad.Text,
                    _txtTelefon.Text,
                    _txtAracPlaka.Text,
                    subeId,
                    _cmbAracTipi.Text,
                    durum);

                if (_duzenlenecek == null)
                {
                    _kuryeServisi.Ekle(kurye);
                }
                else
                {
                    kurye.Id = _duzenlenecek.Id;
                    _kuryeServisi.Guncelle(kurye);
                }

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Doğrulama / Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
