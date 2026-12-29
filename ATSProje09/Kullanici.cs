using System.Windows.Forms;

namespace ATSProje09
{
    public abstract class Kullanici
    {
        public string Ad { get; private set; }

        protected Kullanici(string ad)
        {
            Ad = ad;
        }

        public abstract Form PanelOlustur();
    }

    public class Aday : Kullanici
    {
        public Aday(string ad) : base(ad) { }

        public override Form PanelOlustur()
        {
            return new AdayForm(Ad);
        }
    }

    public class Personel : Kullanici
    {
        public Personel(string ad) : base(ad) { }

        public override Form PanelOlustur()
        {
            return new PersonelForm(Ad);
        }
    }
}
