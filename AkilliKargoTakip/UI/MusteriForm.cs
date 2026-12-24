using AkilliKargoTakip.Entities;
using AkilliKargoTakip.Services;
using DevExpress.XtraEditors;

namespace AkilliKargoTakip.UI
{
    public class MusteriForm : XtraForm
    {
        private readonly IMusteriServisi _musteriServisi;
        private readonly Musteri? _duzenlenecek;

        private readonly TextEdit _txtAdSoyad = new TextEdit();
        private readonly TextEdit _txtTelefon = new TextEdit();
        private readonly TextEdit _txtEposta = new TextEdit();
        private readonly TextEdit _txtSehir = new TextEdit();
        private readonly MemoEdit _txtAdres = new MemoEdit();
        private readonly CheckEdit _chkKurumsal = new CheckEdit();
        private readonly TextEdit _txtVergiNo = new TextEdit();
        private readonly SimpleButton _btnKaydet = new SimpleButton();
        private readonly SimpleButton _btnIptal = new SimpleButton();

        public MusteriForm(IMusteriServisi musteriServisi, Musteri? duzenlenecek = null)
        {
            _musteriServisi = musteriServisi;
            _duzenlenecek = duzenlenecek;

            ArayuzuOlustur();
            VerileriDoldur();
        }

        private void ArayuzuOlustur()
        {
            Text = _duzenlenecek == null ? "Yeni Müşteri" : "Müşteri Güncelle";
            Size = new Size(460, 410);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            int y = 20;
            AlanEkle("Ad Soyad / Firma:", _txtAdSoyad, ref y);
            AlanEkle("Telefon:", _txtTelefon, ref y);
            AlanEkle("E-Posta:", _txtEposta, ref y);
            AlanEkle("Şehir:", _txtSehir, ref y);

            LabelControl lblAdres = new LabelControl { Text = "Adres:", Location = new Point(20, y + 4) };
            _txtAdres.Location = new Point(145, y);
            _txtAdres.Size = new Size(280, 68);
            Controls.Add(lblAdres);
            Controls.Add(_txtAdres);
            y += 78;

            _chkKurumsal.Text = "Kurumsal Müşteri";
            _chkKurumsal.Location = new Point(145, y);
            _chkKurumsal.Size = new Size(200, 22);
            Controls.Add(_chkKurumsal);
            y += 32;

            AlanEkle("Vergi / TC No:", _txtVergiNo, ref y);

            _btnKaydet.Text = "Kaydet";
            _btnKaydet.Location = new Point(235, y + 12);
            _btnKaydet.Size = new Size(90, 32);
            _btnKaydet.Click += BtnKaydet_Click;

            _btnIptal.Text = "İptal";
            _btnIptal.Location = new Point(335, y + 12);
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
            kontrol.Location = new Point(145, y);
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
            _txtEposta.Text = _duzenlenecek.Eposta ?? string.Empty;
            _txtSehir.Text = _duzenlenecek.Sehir;
            _txtAdres.Text = _duzenlenecek.Adres;
            _chkKurumsal.Checked = _duzenlenecek.KurumsalMi;
            _txtVergiNo.Text = _duzenlenecek.VergiNo ?? string.Empty;
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            try
            {
                Musteri musteri = new Musteri(
                    _txtAdSoyad.Text,
                    _txtTelefon.Text,
                    _txtSehir.Text,
                    _txtAdres.Text,
                    string.IsNullOrWhiteSpace(_txtEposta.Text) ? null : _txtEposta.Text,
                    _chkKurumsal.Checked,
                    string.IsNullOrWhiteSpace(_txtVergiNo.Text) ? null : _txtVergiNo.Text);

                if (_duzenlenecek == null)
                {
                    _musteriServisi.Ekle(musteri);
                }
                else
                {
                    musteri.Id = _duzenlenecek.Id;
                    _musteriServisi.Guncelle(musteri);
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
