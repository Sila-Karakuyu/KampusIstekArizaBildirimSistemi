using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  Proje.KampusIstekArizaBildirimSistemi
{
    public abstract class Bildirim : IBildirim
    {
        public string Kullanici_adi { get; set; }
        public string Konum { get; set; }
        public DateTime Tarih { get; set; }
        public string Aciklama { get; set; }
        public string Durum { get; set; }

        public Bildirim(string kullanici_adi, string konum, string aciklama)
        {
            this.Kullanici_adi = kullanici_adi;
            this.Konum = konum;
            this.Tarih = DateTime.Now;
            this.Aciklama = aciklama;
            this.Durum = "Beklemede";
        }
        public abstract string Tur { get; }
        public abstract string Baslik { get; }
        public abstract void yanit_ver();

        public virtual string YanitBilgisi()
        {
            return "";
        }
        public virtual void Durum_Guncelle(string yeni_durum)
        {
            this.Durum = yeni_durum;
        }

        public virtual void Oncelik_Guncelle(string yeni_oncelik)
        {
            //Öncelik özelliği bulunan classlarda kullanılır.
        }
    }
}