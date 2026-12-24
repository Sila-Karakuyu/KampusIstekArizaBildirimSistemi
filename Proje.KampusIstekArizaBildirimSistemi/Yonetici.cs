using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proje.KampusIstekArizaBildirimSistemi
{
    public class Yonetici : Kullanicilar
    {
        private List<Bildirim> bildirimler;
        private List<Kullanicilar> kullanicilar;

        public Yonetici(string Kullaniciad, string Ksifre, List<Bildirim> Bildirimler, List<Kullanicilar> Kullanicilar) : base(Kullaniciad, Ksifre, "Yonetici")
        {
            this.bildirimler = Bildirimler;
            this.kullanicilar = Kullanicilar;
        }

        public List<Bildirim> TumBildirimler()
        {
            List<Bildirim> TumBildirim = new List<Bildirim>();

            for (int i = bildirimler.Count - 1; i >= 0; i-- )
            {
                TumBildirim.Add(bildirimler[i]);
            }

            return TumBildirim;
        }

        public List<Arizalar> TumArizalar()
        {
            List<Arizalar> arizalar = new List<Arizalar>();

            for (int i = bildirimler.Count-1; i>=0; i-- )
            {
                if (bildirimler[i] is Arizalar ariza)
                {
                    arizalar.Add(ariza);
                }
            }

            return arizalar;
        }

        public List<İstekler> TumIstekler()
        {
            List<İstekler> istekler = new List<İstekler>();

            for (int i = bildirimler.Count - 1; i >= 0; i--)
            {
                if (bildirimler[i] is İstekler istek)
                {
                    istekler.Add(istek);
                }
            }

            return istekler;
        }

        public List<TeknikServis> teknikpersoneller()
        {
            List<TeknikServis> personeller = new List<TeknikServis>();

            foreach (Kullanicilar k in kullanicilar)
            {
                if (k is TeknikServis personel)
                {
                    personeller.Add(personel);
                }
            }

            return personeller;
        }

        public int BekleyenIstekSayisi()
        {
            List<İstekler> l_istekler = this.TumIstekler();
            int sayac = 0;

            for (int i = l_istekler.Count - 1; i >= 0; i--)
            {
                if (l_istekler[i].Durum == "Beklemede")
                {
                    sayac++;
                }
            }

            return sayac;
        }

        public int AktifArizaSayisi()
        {
            List<Arizalar> l_arizalar = this.TumArizalar();
            int sayac = 0;

            for (int i = l_arizalar.Count - 1; i >= 0; i--)
            {
                if (l_arizalar[i].Durum != "Tamamlandı")
                {
                    sayac++;
                }
            }

            return sayac;
        }

        public string ArizaYonet(Arizalar ariza, string yeni_oncelik, string teknik_personel)
        {
            string mesaj = "";
            if (yeni_oncelik != null)
            {
                ariza.Oncelik_Guncelle(yeni_oncelik);
                mesaj += "Öncelik güncellendi.";
            }

            if (teknik_personel != null)
            {
                ariza.Teknik_Servis = teknik_personel;
                if (ariza.Durum == "Beklemede")
                {
                    ariza.Durum_Guncelle("Atandı");
                }
                mesaj += "Teknik personel atandı.";
            }

            return mesaj;
        }

        public string IstekYonet(İstekler istek, string yeni_durum, string yanit)
        {
            istek.GirilenYanit = yanit;
            istek.yanit_ver();
            istek.Durum_Guncelle(yeni_durum);
            return "Yanıt kaydedildi.";
        }
    }
}
