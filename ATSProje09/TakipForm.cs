using System;
using System.Windows.Forms;

namespace ATSProje09
{
    public partial class TakipForm : Form
    {
        private string aday;

        public TakipForm(string ad)
        {
            InitializeComponent();
            aday = ad;
            Ekran.TabloHazirla(tablo, "Unvan", "Departman", "Aşama");
            Ekran.FiltreDoldur(filtre, Ekran.Asamalar);
            ara.TextChanged += Listele;
            filtre.SelectedIndexChanged += Listele;
            Listele();
            tablo.SelectionChanged += Detay;
        }

        private void Listele(object sender = null, EventArgs e = null)
        {
            var liste = Veri.Listele(@"SELECT * FROM BasvuruListesi
                WHERE Aday=@p0 AND Oturum=@p1 ORDER BY Id DESC", aday, Veri.Oturum);

            sayi0.Text = liste.Rows.Count.ToString();
            sayi1.Text = liste.Select("Aşama IN ('Ön görüşme','Mülakat')").Length.ToString();
            sayi2.Text = liste.Select("Aşama='Teklif gönderildi'").Length.ToString();
            Ekran.Goster(tablo, liste, ara.Text, filtre, "Aşama", bilgi);
            Detay();
        }

        private void Detay(object sender = null, EventArgs e = null)
        {
            secim.Text = Ekran.Oku(tablo, "Unvan");
            ozet.Text = Ekran.Oku(tablo, "Departman");
            asama.Text = Ekran.Oku(tablo, "Aşama");
            beceriler.Text = Ekran.Oku(tablo, "Beceriler");
            tarih.Text = Ekran.Oku(tablo, "Gorusme");
            if (tarih.Text != "") tarih.Text = "Görüşme: " + tarih.Text;

            teklif.Text = "";
            ipucu.Text = "";
            if (asama.Text == "") ipucu.Text = "Gösterilecek başvuru yok.";
            if (asama.Text == "Başvuru") ipucu.Text = "Başvurun inceleme bekliyor.";
            if (asama.Text == "Teklif gönderildi")
                teklif.Text = Convert.ToInt32(Ekran.Oku(tablo, "Teklif")).ToString("N0") + " TL / ay";
        }
    }
}
