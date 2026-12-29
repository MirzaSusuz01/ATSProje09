using System;
using System.Windows.Forms;

namespace ATSProje09
{
    public partial class AdayForm : Form
    {
        private string aday;

        public AdayForm(string ad)
        {
            InitializeComponent();
            aday = ad;
            Ekran.TabloHazirla(tablo, "Unvan", "Şehir", "Model", "Durum");
            Ekran.FiltreDoldur(filtre, Ekran.Modeller);
            ara.TextChanged += Listele;
            filtre.SelectedIndexChanged += Listele;
            Listele();
            tablo.SelectionChanged += Detay;
        }

        private void Listele(object sender = null, EventArgs e = null)
        {
            var ilanlar = Veri.Listele(@"SELECT p.Id, p.Unvan, p.Departman, p.Sehir AS Şehir,
                p.Model, p.Beceriler, IFNULL(b.Beceriler,'') AS Onceki,
                CASE WHEN b.Id IS NULL THEN 'Açık' ELSE 'Başvuruldu' END AS Durum
                FROM Pozisyon p LEFT JOIN Basvurular b
                ON p.Id=b.PozisyonId AND b.Aday=@p0 AND b.Oturum=@p1
                WHERE p.Aktif=1 ORDER BY p.Id", aday, Veri.Oturum);

            sayi0.Text = ilanlar.Rows.Count.ToString();
            sayi1.Text = ilanlar.Select("Durum='Başvuruldu'").Length.ToString();
            sayi2.Text = ilanlar.Select("Durum='Açık'").Length.ToString();
            Ekran.Goster(tablo, ilanlar, ara.Text, filtre, "Model", bilgi);
            Detay();
        }

        private void Detay(object sender = null, EventArgs e = null)
        {
            secim.Text = Ekran.Oku(tablo, "Unvan");
            ozet.Text = Ekran.Oku(tablo, "Departman");
            beceriler.Text = Ekran.Oku(tablo, "Beceriler");
            txtBeceri.Text = Ekran.Oku(tablo, "Onceki");
            btnBasvur.Enabled = tablo.CurrentRow != null;
            btnBasvur.Text = "Başvuru yap";
            if (Ekran.Oku(tablo, "Durum") == "Başvuruldu")
                btnBasvur.Text = "Tekrar başvur";
        }

        private void Basvur(object sender, EventArgs e)
        {
            string ilan = Ekran.Oku(tablo, "Id");
            string beceri = txtBeceri.Text.Trim();
            if (ilan == "" || beceri.Replace(",", "").Trim() == "")
            {
                MessageBox.Show("İlan seçin ve en az bir beceri girin.");
                return;
            }

            int adet;
            if (Ekran.Oku(tablo, "Durum") == "Açık")
            {
                adet = Veri.Calistir(@"INSERT OR IGNORE INTO Basvurular (Aday,PozisyonId,Beceriler,Oturum)
                    SELECT @p0,Id,@p2,@p3 FROM Pozisyon WHERE Id=@p1 AND Aktif=1",
                    aday, ilan, beceri, Veri.Oturum);
            }
            else
            {
                string soru = "Önceki başvuru ve varsa teklif arşivlensin, süreç baştan başlasın mı?";
                if (MessageBox.Show(soru, "Tekrar başvur", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

                adet = Veri.Calistir(@"UPDATE Basvurular SET Beceriler=@p2, Asama='Başvuru',
                    Gorusme='', Teklif=0, KayitZamani=CURRENT_TIMESTAMP
                    WHERE Aday=@p0 AND PozisyonId=@p1 AND Oturum=@p3
                    AND PozisyonId IN (SELECT Id FROM Pozisyon WHERE Aktif=1)",
                    aday, ilan, beceri, Veri.Oturum);
            }

            if (adet == 1) MessageBox.Show("Başvuru alındı.");
            else MessageBox.Show("İlan değişti. Listeyi kontrol edin.");
            Listele();
            foreach (DataGridViewRow satir in tablo.Rows)
                if (((System.Data.DataRowView)satir.DataBoundItem)["Id"].ToString() == ilan)
                    tablo.CurrentCell = satir.Cells["Unvan"];
        }

        private void TakipAc(object sender, EventArgs e)
        {
            using (var ekran = new TakipForm(aday))
                ekran.ShowDialog(this);
        }
    }
}
