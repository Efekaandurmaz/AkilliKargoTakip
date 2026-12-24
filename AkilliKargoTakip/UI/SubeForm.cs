using AkilliKargoTakip.Entities;
using AkilliKargoTakip.Services;
using DevExpress.XtraEditors;

namespace AkilliKargoTakip.UI
{
    public class SubeForm : XtraForm
    {
        private readonly ISubeServisi _subeServisi;
        private readonly Sube? _duzenlenecek;

        private readonly TextEdit _txtSubeKodu = new TextEdit();
        private readonly TextEdit _txtSubeAdi = new TextEdit();
        private readonly TextEdit _txtSehir = new TextEdit();
        private readonly TextEdit _txtIlce = new TextEdit();
        private readonly TextEdit _txtTelefon = new TextEdit();
        private readonly MemoEdit _txtAdres = new MemoEdit();
        private readonly CheckEdit _chkAktif = new CheckEdit();
        private readonly SimpleButton _btnKaydet = new SimpleButton();
        private readonly SimpleButton _btnIptal = new SimpleButton();

        public SubeForm(ISubeServisi subeServisi, Sube? duzenlenecek = null)
        {
            _subeServisi = subeServisi;
            _duzenlenecek = duzenlenecek;

            ArayuzuOlustur();
            VerileriDoldur();
        }

        private void ArayuzuOlustur()
        {
            Text = _duzenlenecek == null ? "Yeni Şube" : "Şube Güncelle";
            Size = new Size(460, 415);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            int y = 20;
            AlanEkle("Şube Kodu:", _txtSubeKodu, ref y);
            AlanEkle("Şube Adı:", _txtSubeAdi, ref y);
            AlanEkle("Şehir:", _txtSehir, ref y);
            AlanEkle("İlçe:", _txtIlce, ref y);
            AlanEkle("Telefon:", _txtTelefon, ref y);

            LabelControl lblAdres = new LabelControl { Text = "Adres:", Location = new Point(20, y + 4) };
            _txtAdres.Location = new Point(145, y);
            _txtAdres.Size = new Size(280, 68);
            Controls.Add(lblAdres);
            Controls.Add(_txtAdres);
            y += 78;

            _chkAktif.Text = "Aktif Şube";
            _chkAktif.Checked = true;
            _chkAktif.Location = new Point(145, y);
            _chkAktif.Size = new Size(180, 22);
            Controls.Add(_chkAktif);
            y += 34;

            _btnKaydet.Text = "Kaydet";
            _btnKaydet.Location = new Point(235, y + 8);
            _btnKaydet.Size = new Size(90, 32);
            _btnKaydet.Click += BtnKaydet_Click;

            _btnIptal.Text = "İptal";
            _btnIptal.Location = new Point(335, y + 8);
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

            _txtSubeKodu.Text = _duzenlenecek.SubeKodu;
            _txtSubeAdi.Text = _duzenlenecek.SubeAdi;
            _txtSehir.Text = _duzenlenecek.Sehir;
            _txtIlce.Text = _duzenlenecek.Ilce;
            _txtTelefon.Text = _duzenlenecek.Telefon;
            _txtAdres.Text = _duzenlenecek.Adres;
            _chkAktif.Checked = _duzenlenecek.AktifMi;
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            try
            {
                Sube sube = new Sube(
                    _txtSubeKodu.Text,
                    _txtSubeAdi.Text,
                    _txtSehir.Text,
                    _txtIlce.Text,
                    _txtAdres.Text,
                    _txtTelefon.Text,
                    _chkAktif.Checked);

                if (_duzenlenecek == null)
                {
                    _subeServisi.Ekle(sube);
                }
                else
                {
                    sube.Id = _duzenlenecek.Id;
                    _subeServisi.Guncelle(sube);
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
