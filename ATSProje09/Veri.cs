using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace ATSProje09
{
    static class Veri
    {
        public static readonly string Oturum = Guid.NewGuid().ToString();

        static string klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OkulATS");
        static string baglantiMetni;

        public static void Hazirla()
        {
            Directory.CreateDirectory(klasor);
            var ayar = new SQLiteConnectionStringBuilder();
            ayar.DataSource = Path.Combine(klasor, "Ats.db");
            ayar.ForeignKeys = true;
            baglantiMetni = ayar.ConnectionString;

            string dosya = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Kurulum.sql");
            Calistir(File.ReadAllText(dosya));
        }

        static void ParametreEkle(SQLiteCommand komut, object[] degerler)
        {
            for (int i = 0; i < degerler.Length; i++)
                komut.Parameters.AddWithValue("@p" + i, degerler[i]);
        }

        public static int Calistir(string sql, params object[] degerler)
        {
            using (var baglanti = new SQLiteConnection(baglantiMetni))
            using (var komut = new SQLiteCommand(sql, baglanti))
            {
                baglanti.Open();
                ParametreEkle(komut, degerler);
                return komut.ExecuteNonQuery();
            }
        }

        public static DataTable Listele(string sql, params object[] degerler)
        {
            using (var baglanti = new SQLiteConnection(baglantiMetni))
            using (var komut = new SQLiteCommand(sql, baglanti))
            {
                baglanti.Open();
                ParametreEkle(komut, degerler);
                DataTable tablo = new DataTable();
                using (var okuyucu = komut.ExecuteReader())
                    tablo.Load(okuyucu);
                return tablo;
            }
        }
    }
}
