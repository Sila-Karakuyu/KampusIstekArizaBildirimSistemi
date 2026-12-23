using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proje.KampusIstekArizaBildirimSistemi
{
    public class Arizalar : Bildirim
    {
        
        public string Ariza_turu { get; set; }
        public string Oncelik { get; set; }
        public string TeknikS_Notu { get; set; }
        public string Teknik_Servis { get; set; }
        public string GirilenNot { get; set; } = "";
        public string SistemOnceligi { get; set; }

        private List<Bildirim> list_bildirim;

        public Arizalar (string Kullaniciadi, string Akonum, string Aaciklama, string arizaturu, List<Bildirim> bildirimler) : base (Kullaniciadi, Akonum, Aaciklama)
        {
            this.Ariza_turu = arizaturu;
            this.Oncelik = "Düşük";
            this.TeknikS_Notu = "";
            this.Teknik_Servis = "";
            this.list_bildirim = bildirimler;
        }
        public override void yanit_ver()
        {
            this.TeknikS_Notu = this.GirilenNot;
        }

        public override string Tur
        {
            get { return "Arıza"; }
        }

        public override string Baslik
        {
            get { return Ariza_turu; }
        }

        public int BenzerBildirimSayisi(Arizalar a)
        {
            int sayac = 0;

            List<Arizalar> arizalar = new List<Arizalar>();
            foreach (Bildirim b in list_bildirim)
            {
                if (b is Arizalar)
                    arizalar.Add((Arizalar)b);
            }

            for (int i = 0; i < arizalar.Count; i++)
            {
                if (a != arizalar[i] && arizalar[i].Durum != "Tamamlandı" && arizalar[i].Ariza_turu == a.Ariza_turu && arizalar[i].Konum.ToUpper() == a.Konum.ToUpper())
                {
                    sayac++;
                }
            }

            return sayac;
        }

        public string SistemOnceligiHesapla( Arizalar a)
        {
            int benzerbildirim = BenzerBildirimSayisi(a);
            if (benzerbildirim > 5)
                return "Yüksek";
            else if (benzerbildirim > 2)
                return "Orta";
            else
                return "Düşük";
        }

        public override void Oncelik_Guncelle(string yeni_oncelik)
        {
            this.Oncelik = yeni_oncelik;
        }

        public override void Durum_Guncelle(string yeni_durum)
        {
            base.Durum_Guncelle(yeni_durum);
        }

        public override string YanitBilgisi()
        {
            return TeknikS_Notu;
        }
    }
}
