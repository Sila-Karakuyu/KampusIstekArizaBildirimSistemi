using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proje.KampusIstekArizaBildirimSistemi
{
    public class Ogrenci : Kullanicilar
    {
        private List<Bildirim> bildirimler;
        public Ogrenci(string Kullaniciad, string Ksifre,List<Bildirim> Bildirimler) : base(Kullaniciad, Ksifre, "Ogrenci")
        {
            this.bildirimler = Bildirimler;
        }

        public string Ariza_Bildir ( string ariza_turu , string konum , string acıklama )
        {
            Arizalar ariza = new Arizalar(Kullanici_adi, konum, acıklama, ariza_turu,bildirimler);
            ariza.SistemOnceligi = ariza.SistemOnceligiHesapla(ariza);
            ariza.Oncelik = ariza.SistemOnceligiHesapla(ariza);
            bildirimler.Add( ariza );
            return "Arıza yöneticiye gönderildi.";
        }

        public string Istek_Gonder ( string istek_basligi , string konum , string acıklama )
        {
            İstekler istek = new İstekler(Kullanici_adi, konum, acıklama, istek_basligi);
            bildirimler.Add(istek);
            return "İstek yöneticiye gönderildi.";
        }

        public List<Bildirim> bildirimlerim ()
        {
            List<Bildirim> Kbildirimler = new List<Bildirim>();

            for (int i = bildirimler.Count-1; i >= 0 ; i--)
            {
                if (bildirimler[i].Kullanici_adi == Kullanici_adi )
                {
                    Kbildirimler.Add(bildirimler[i]);
                }
            }

            return Kbildirimler;
        }
    }
}
