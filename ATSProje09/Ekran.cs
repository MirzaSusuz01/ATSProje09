using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ATSProje09
{
    static class Ekran
    {
        public static string[] Modeller = { "Ofis", "Hibrit", "Uzaktan" };
        public static string[] Asamalar = { "Başvuru", "Ön görüşme", "Mülakat", "Teklif gönderildi", "Olumsuz" };

        public static void TabloHazirla(DataGridView tablo, params string[] alanlar)
        {
            tablo.AutoGenerateColumns = false;
            tablo.RowTemplate.Height = 36;
            tablo.ColumnHeadersDefaultCellStyle.BackColor = Color.AliceBlue;
            tablo.DefaultCellStyle.SelectionBackColor = Color.FromArgb(14, 110, 105);
            tablo.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 253);
            tablo.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            foreach (string ad in alanlar)
            {
                tablo.Columns.Add(ad, ad);
                tablo.Columns[ad].DataPropertyName = ad;
                if (ad == "Unvan") tablo.Columns[ad].FillWeight = 155;
                if (ad == "Aşama") tablo.Columns[ad].FillWeight = 135;
            }
        }

        public static void FiltreDoldur(ComboBox kutu, string[] secenekler)
        {
            kutu.Items.Add("Tümü");
            kutu.Items.AddRange(secenekler);
            kutu.SelectedIndex = 0;
        }

        public static string Oku(DataGridView tablo, string alan)
        {
            if (tablo.CurrentRow == null) return "";
            DataRowView satir = (DataRowView)tablo.CurrentRow.DataBoundItem;
            if (satir == null) return "";
            return satir[alan].ToString();
        }

        public static void Goster(DataGridView tablo, DataTable kayitlar, string arama,
                                  ComboBox filtre, string alan, Label bilgi)
        {
            DataTable sonuc = kayitlar.Clone();
            foreach (DataRow satir in kayitlar.Rows)
            {
                string metin = "";
                foreach (DataGridViewColumn kolon in tablo.Columns)
                    metin += satir[kolon.Name] + " ";
                if (kayitlar.Columns.Contains("Departman")) metin += satir["Departman"];
                bool uygun = filtre.SelectedIndex == 0 || satir[alan].ToString() == filtre.Text;
                if (uygun && metin.ToLower().Contains(arama.Trim().ToLower()))
                    sonuc.ImportRow(satir);
            }
            tablo.DataSource = sonuc;
            bilgi.Text = sonuc.Rows.Count + " kayıt";
            if (sonuc.Rows.Count == 0) bilgi.Text = "Gösterilecek kayıt yok.";
        }
    }
}
