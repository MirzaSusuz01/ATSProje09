using System;
using System.Windows.Forms;

namespace ATSProje09
{
    public partial class PozisyonForm : Form
    {
        public PozisyonForm()
        {
            InitializeComponent();
            model.Items.AddRange(Ekran.Modeller);
            model.SelectedIndex = 0;
            Ekran.TabloHazirla(tablo, "Unvan", "Departman", "Şehir", "Durum");
            Ekran.FiltreDoldur(filtre, new string[] { "Açık", "Kapalı" });
            ara.TextChanged += Listele;
            filtre.SelectedIndexChanged += Listele;
            Listele();
            tablo.SelectionChanged += Detay;
        }

        private void Listele(object sender = null, EventArgs e = null)
        {
            var liste = Veri.Listele(@"SELECT Id, Unvan, Departman, Sehir AS Şehir, Model, Beceriler,
                CASE WHEN Aktif=1 THEN 'Açık' ELSE 'Kapalı' END AS Durum FROM Pozisyon ORDER BY Id DESC");
            sayi0.Text = liste.Rows.Count.ToString();
            sayi1.Text = liste.Select("Durum='Açık'").Length.ToString();
            sayi2.Text = liste.Select("Durum='Kapalı'").Length.ToString();
            Ekran.Goster(tablo, liste, ara.Text, filtre, "Durum", bilgi);
            Detay();
        }

        private void Detay(object sender = null, EventArgs e = null)
        {
            durum.Enabled = tablo.CurrentRow != null;
            if (!durum.Enabled) return;
            bilgi.Text = Ekran.Oku(tablo, "Model") + " / " + Ekran.Oku(tablo, "Beceriler");
            durum.Text = "Seçili ilanı kapat";
            if (Ekran.Oku(tablo, "Durum") == "Kapalı") durum.Text = "Seçili ilanı aç";
        }

        private void DurumDegistir(object sender, EventArgs e)
        {
            int aktif = 0;
            if (Ekran.Oku(tablo, "Durum") == "Kapalı") aktif = 1;
            string soru = Ekran.Oku(tablo, "Unvan") + " / " + durum.Text;
            if (MessageBox.Show(soru, "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            Veri.Calistir("UPDATE Pozisyon SET Aktif=@p0 WHERE Id=@p1", aktif, Ekran.Oku(tablo, "Id"));
            Listele();
        }

        private void Ekle(object sender, EventArgs e)
        {
            string bolum = txtBolum.Text.Trim();
            string unvan = txtUnvan.Text.Trim();
            string beceri = txtBeceri.Text.Trim();
            string il = sehir.Text.Trim();
            if (bolum == "" || unvan == "" || il == "" || beceri.Replace(",", "").Trim() == "")
            {
                MessageBox.Show("Tüm alanları doldurun.");
                return;
            }

            int adet = Veri.Calistir(@"INSERT OR IGNORE INTO Pozisyon
                (Departman,Unvan,Beceriler,Sehir,Model) VALUES (@p0,@p1,@p2,@p3,@p4)",
                bolum, unvan, beceri, il, model.Text);
            if (adet == 0)
            {
                MessageBox.Show("Bu ilan zaten var.");
                return;
            }

            txtBolum.Clear();
            txtUnvan.Clear();
            txtBeceri.Clear();
            sehir.Clear();
            ara.Clear();
            filtre.SelectedIndex = 0;
            Listele();
        }
    }
}
