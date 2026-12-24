using AkilliKargoTakip.Entities;
using AkilliKargoTakip.Services;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace AkilliKargoTakip.UI
{
    public class KargoDurumForm : XtraForm
    {
        private readonly IKargoServisi _kargoServisi;
        private readonly ISubeServisi _subeServisi;
        private readonly int _kargoId;
        private readonly string _takipNo;
        private readonly KargoDurumu _mevcutDurum;

        private readonly ComboBoxEdit _cmbDurum = new ComboBoxEdit();
        private readonly LookUpEdit _lkpSube = new LookUpEdit();
        private readonly TextEdit _txtLokasyon = new TextEdit();
        private readonly MemoEdit _txtAciklama = new MemoEdit();
        private readonly SimpleButton _btnGuncelle = new SimpleButton();
        private readonly SimpleButton _btnIptal = new SimpleButton();

        public KargoDurumForm(
            IKargoServisi kargoServisi,
            ISubeServisi subeServisi,
            int kargoId,
            string takipNo,
            KargoDurumu mevcutDurum)
        {
            _kargoServisi = kargoServisi;
            _subeServisi = subeServisi;
            _kargoId = kargoId;
            _takipNo = takipNo;
            _mevcutDurum = mevcutDurum;

            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            Text = $"Durum Güncelle — {_takipNo}";
            Size = new Size(460, 325);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            _cmbDurum.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            foreach (KargoDurumu durum in Enum.GetValues<KargoDurumu>())
            {
                _cmbDurum.Properties.Items.Add(durum);
            }
            _cmbDurum.EditValue = _mevcutDurum;

            List<Sube> subeler = _subeServisi.TumunuGetir();
            _lkpSube.Properties.DataSource = subeler;
            _lkpSube.Properties.DisplayMember = "SubeAdi";
            _lkpSube.Properties.ValueMember = "Id";
            _lkpSube.Properties.NullText = "İsteğe bağlı şube seçin...";
            _lkpSube.Properties.Columns.Add(new LookUpColumnInfo("SubeKodu", "Kod"));
            _lkpSube.Properties.Columns.Add(new LookUpColumnInfo("SubeAdi", "Şube Adı"));
            _lkpSube.EditValueChanged += (_, _) =>
            {
                if (_lkpSube.GetSelectedDataRow() is Sube seciliSube)
                {
                    _txtLokasyon.Text = seciliSube.SubeAdi;
                }
            };

            int y = 20;
            AlanEkle("Yeni Durum:", _cmbDurum, ref y);
            AlanEkle("Şube (Opsiyonel):", _lkpSube, ref y);
            AlanEkle("Lokasyon:", _txtLokasyon, ref y);

            LabelControl lblAciklama = new LabelControl { Text = "Açıklama:", Location = new Point(20, y + 4) };
            _txtAciklama.Location = new Point(145, y);
            _txtAciklama.Size = new Size(280, 76);
            Controls.Add(lblAciklama);
            Controls.Add(_txtAciklama);
            y += 90;

            _btnGuncelle.Text = "Güncelle";
            _btnGuncelle.Location = new Point(235, y);
            _btnGuncelle.Size = new Size(90, 32);
            _btnGuncelle.Click += BtnGuncelle_Click;

            _btnIptal.Text = "İptal";
            _btnIptal.Location = new Point(335, y);
            _btnIptal.Size = new Size(90, 32);
            _btnIptal.Click += (_, _) => DialogResult = DialogResult.Cancel;

            Controls.Add(_btnGuncelle);
            Controls.Add(_btnIptal);
            AcceptButton = _btnGuncelle;
            CancelButton = _btnIptal;
        }

        private void AlanEkle(string etiket, Control kontrol, ref int y)
        {
            LabelControl lbl = new LabelControl { Text = etiket, Location = new Point(20, y + 4) };
            kontrol.Location = new Point(145, y);
            kontrol.Size = new Size(280, 24);
            Controls.Add(lbl);
            Controls.Add(kontrol);
            y += 34;
        }

        private void BtnGuncelle_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_cmbDurum.EditValue is not KargoDurumu yeniDurum)
                {
                    throw new InvalidOperationException("Lütfen geçerli bir durum seçiniz.");
                }

                int? subeId = _lkpSube.EditValue is int id ? id : null;
                _kargoServisi.KargoDurumGuncelle(_kargoId, yeniDurum, _txtLokasyon.Text, _txtAciklama.Text, subeId);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Durum Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
