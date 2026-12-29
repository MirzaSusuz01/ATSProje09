using System;
using System.Windows.Forms;

namespace ATSProje09
{
    public partial class GirisForm : Form
    {
        public GirisForm()
        {
            InitializeComponent();
            TurDegisti(null, null);
        }

        private void TurDegisti(object sender, EventArgs e)
        {
            txtAd.Clear();
            txtSifre.Clear();
            if (rbAday.Checked)
                ipucu.Text = "Demo   •   aday  /  1234";
            else
                ipucu.Text = "Demo   •   personel  /  4321";
        }

        private void SifreGoster(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !goster.Checked;
        }

        private void GirisYap(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            string sifre = txtSifre.Text;
            Kullanici kisi;

            if (rbAday.Checked && (ad == "aday" || ad == "aday2") && sifre == "1234")
                kisi = new Aday(ad);
            else if (rbPersonel.Checked && ad == "personel" && sifre == "4321")
                kisi = new Personel(ad);
            else
            {
                MessageBox.Show("Hesap türünü, kullanıcı adını ve şifreyi kontrol edin.");
                return;
            }

            txtSifre.Clear();
            goster.Checked = false;
            using (Form ekran = kisi.PanelOlustur())
                ekran.ShowDialog(this);
        }
    }
}
