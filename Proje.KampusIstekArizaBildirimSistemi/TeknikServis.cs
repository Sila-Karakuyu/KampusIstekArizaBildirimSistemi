using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proje.KampusIstekArizaBildirimSistemi
{
    public class TeknikServis : Kullanicilar
    {
        private List<Bildirim> bildirimler;

        public TeknikServis(string Kullaniciad, string Ksifre, List<Bildirim> Bildirimler ) : base(Kullaniciad, Ksifre, "TeknikServis")
        {
            this.bildirimler = Bildirimler;
        }

        public List<Arizalar> AtananArizalar()
        {
            List<Arizalar> arizalarim = new List<Arizalar>();

            for (int i = bildirimler.Count - 1; i >= 0; i--)
            {
                if (bildirimler[i] is Arizalar ariza && ariza.Teknik_Servis == Kullanici_adi)
                {
                    arizalarim.Add(ariza);
                }
            }

            return arizalarim;
        }

        public int AtananArizaSayisi()
        {
            int sayac = 0;

            for (int i = bildirimler.Count-1; i>=0; i-- )
            {
                if (bildirimler[i] is Arizalar ariza && ariza.Teknik_Servis == Kullanici_adi && ariza.Durum == "Atandı")
                {
                    sayac++;
                }
            }

            return sayac;
        }

        public int DevamEdenArizaSayisi()
        {
            int sayac = 0;

            for (int i = bildirimler.Count - 1; i >= 0; i--)
            {
                if (bildirimler[i] is Arizalar ariza && ariza.Teknik_Servis == Kullanici_adi && ariza.Durum == "İşlemde")
                {
                    sayac++;
                }
            }

            return sayac;
        }

        public string ArizaGuncelle(Arizalar ariza, string yeni_durum, string Not)
        {
            ariza.GirilenNot = Not;
            ariza.yanit_ver();
            ariza.Durum_Guncelle(yeni_durum);
            return "Güncellemeler kaydedildi.";
        }
    }
}
