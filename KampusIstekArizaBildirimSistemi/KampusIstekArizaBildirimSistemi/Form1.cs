using Proje.KampusIstekArizaBildirimSistemi;

namespace KampusIstekArizaBildirimSistemi
{
    public partial class Girisekran : Form
    {
        private readonly List<Proje.KampusIstekArizaBildirimSistemi.Kullanicilar> list_kullanicilar = new List<Kullanicilar>();
        private readonly List<Proje.KampusIstekArizaBildirimSistemi.Bildirim> list_bildirimler = new List<Bildirim>();
        public Girisekran()
        {
            InitializeComponent();

            Ogrenci ogrenci1 = new Ogrenci("ogrenci1", "1234", list_bildirimler);
            Ogrenci ogrenci2 = new Ogrenci("ogrenci2", "1234", list_bildirimler);
            Yonetici yonetici = new Yonetici("yonetici", "1234", list_bildirimler, list_kullanicilar);
            TeknikServis teknik1 = new TeknikServis("tesisat", "1234", list_bildirimler);
            TeknikServis teknik2 = new TeknikServis("elektrik", "1234", list_bildirimler);

            list_kullanicilar.Add(ogrenci1);
            list_kullanicilar.Add(ogrenci2);
            list_kullanicilar.Add(yonetici);
            list_kullanicilar.Add(teknik1);
            list_kullanicilar.Add(teknik2);
        }

        public static void OturumuKapat(Form ekran)
        {
            var giris = Application.OpenForms.OfType<Girisekran>().First();
            giris.txtKullaniciAdi.Clear();
            giris.txtSifre.Clear();
            giris.Show();
            ekran.Close();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (kullaniciAdi == "" || sifre == "")
            {
                MessageBox.Show("Lütfen kullanýcý adý ve þifre giriniz.");
                return;
            }

            foreach ( Kullanicilar kullanici in list_kullanicilar )
            {

                if ( kullanici.Kullanici_adi == kullaniciAdi && kullanici.Sifre == sifre)
                {
                    Form Ana_ekran ;

                    if (kullanici is Ogrenci ogrenci)
                    {
                        Ana_ekran = new ogreci_anaekran(ogrenci);
                    }

                    else if (kullanici is Yonetici yonetici)
                    {
                        Ana_ekran = new yonetici_anaekran(yonetici);
                    }

                    else if (kullanici is TeknikServis teknikServis)
                    {
                        Ana_ekran = new teknikservis_anaekran(teknikServis);
                    }

                    else
                    {
                        MessageBox.Show("Kullanýcý yetkisi tanýmlý deðil.");
                        return;
                    }

                    Ana_ekran.Show();
                    this.Hide();
                    return;
                }
            }

            MessageBox.Show("Kullanýcý adý veya þifreyi yanlýþ girdiniz. Tekrar deneyiniz.");
            txtSifre.Clear();
        }
    }
}
