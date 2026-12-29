using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ATSProje09
{
    public partial class PersonelForm : Form
    {
        public PersonelForm(string ad)
        {
            InitializeComponent();
            hesap.Text = ad;
            Ekran.TabloHazirla(tablo, "Aday", "Unvan", "Aşama");
            Ekran.FiltreDoldur(filtre, Ekran.Asamalar);
            ara.TextChanged += Listele;
            filtre.SelectedIndexChanged += Listele;
            Listele();
            tablo.SelectionChanged += Detay;
        }

        private void Listele(object sender = null, EventArgs e = null)
        {
            var liste = Veri.Listele("SELECT * FROM BasvuruListesi WHERE Oturum=@p0 ORDER BY Id DESC", Veri.Oturum);
            sayi0.Text = liste.Rows.Count.ToString();
            sayi1.Text = liste.Select("Aşama IN ('Ön görüşme','Mülakat')").Length.ToString();
            sayi2.Text = liste.Select("Aşama='Teklif gönderildi'").Length.ToString();
            Ekran.Goster(tablo, liste, ara.Text, filtre, "Aşama", bilgi);
            Detay();
        }

        private string OrtakBeceriler(string aranan, string aday)
        {
            var bildikleri = new List<string>();
            foreach (string beceri in aday.Split(','))
                bildikleri.Add(beceri.Trim().ToLowerInvariant().Replace('İ', 'i'));

            var ortak = new List<string>();
            foreach (string istek in aranan.Split(','))
            {
                string ad = istek.Trim();
                string arananAd = ad.ToLowerInvariant().Replace('İ', 'i');
                if (ad != "" && bildikleri.Contains(arananAd) && !ortak.Contains(ad))
                    ortak.Add(ad);
            }
            if (ortak.Count == 0) return "Yok";
            return string.Join(", ", ortak);
        }

        private void Detay(object sender = null, EventArgs e = null)
        {
            string asama = Ekran.Oku(tablo, "Aşama");
            string aday = Ekran.Oku(tablo, "Beceriler");
            secim.Text = Ekran.Oku(tablo, "Aday");
            ozet.Text = Ekran.Oku(tablo, "Unvan");
            beceriler.Text = "Aday: " + aday + "\nOrtak: " + OrtakBeceriler(Ekran.Oku(tablo, "Aranan"), aday);
            if (asama == "") beceriler.Text = "Başvuru seçin.";

            tarih.Enabled = asama == "Başvuru" || asama == "Ön görüşme";
            tarih.Value = DateTime.Today.AddDays(1).AddHours(10);
            tarih.Checked = false;
            tutar.Enabled = asama == "Mülakat";
            tutar.Value = 0;
            if (asama != "") tutar.Value = Convert.ToDecimal(Ekran.Oku(tablo, "Teklif"));
            ipucu.Text = Ekran.Oku(tablo, "Gorusme");
            if (ipucu.Text != "") ipucu.Text = "Görüşme: " + ipucu.Text;

            btnIlerle.Visible = btnRet.Visible = tarih.Enabled || tutar.Enabled;
            if (asama == "Başvuru") btnIlerle.Text = "Ön görüşmeye al";
            if (asama == "Ön görüşme") btnIlerle.Text = "Mülakata al";
            if (asama == "Mülakat") btnIlerle.Text = "Teklif gönder";
        }

        private void IslemYap(object sender, EventArgs e)
        {
            if (tablo.CurrentRow == null) return;
            string asama = Ekran.Oku(tablo, "Aşama");
            string yeni;
            string zaman = "";
            int teklif = 0;

            if (sender == btnRet) yeni = "Olumsuz";
            else if (asama == "Başvuru") yeni = "Ön görüşme";
            else if (asama == "Ön görüşme") yeni = "Mülakat";
            else if (asama == "Mülakat")
            {
                yeni = "Teklif gönderildi";
                teklif = (int)tutar.Value;
                if (teklif == 0)
                {
                    MessageBox.Show("Önce teklif tutarını girin.");
                    return;
                }
            }
            else return;

            if (tarih.Enabled && tarih.Checked && sender != btnRet)
            {
                if (tarih.Value <= DateTime.Now)
                {
                    MessageBox.Show("İleri bir tarih seçin.");
                    return;
                }
                zaman = tarih.Value.ToString("dd.MM.yyyy HH:mm");
            }

            string mesaj = secim.Text + " / " + ozet.Text + "\n" + yeni + " " + zaman;
            if (teklif > 0) mesaj += " / " + teklif + " TL";
            if (MessageBox.Show(mesaj, "Onaylıyor musunuz?", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            Veri.Calistir(@"UPDATE Basvurular SET Asama=@p0, Gorusme=@p1, Teklif=@p2
                WHERE Id=@p3 AND Oturum=@p4", yeni, zaman, teklif, Ekran.Oku(tablo, "Id"), Veri.Oturum);
            Listele();
        }

        private void PozisyonAc(object sender, EventArgs e)
        {
            using (var ekran = new PozisyonForm())
                ekran.ShowDialog(this);
        }
    }
}
