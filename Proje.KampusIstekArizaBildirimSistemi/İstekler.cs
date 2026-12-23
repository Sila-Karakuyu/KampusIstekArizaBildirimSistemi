using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proje.KampusIstekArizaBildirimSistemi
{
    public class İstekler : Bildirim
    {
        public string Istek_turu { get; set; }
        public string Yonetici_Yaniti {  get; set; }

        public string GirilenYanit { get; set; } = "";

        public İstekler(string Kullaniciadi, string Ikonum, string Iaciklama, string istekturu) : base(Kullaniciadi ,Ikonum, Iaciklama)
        {
            this.Istek_turu = istekturu;
            this.Yonetici_Yaniti = "";
        }

        public override void yanit_ver ()
        {
            this.Yonetici_Yaniti = this.GirilenYanit;
        }

        public override string Tur
        {
            get { return "İstek"; }
        }

        public override string Baslik
        {
            get { return Istek_turu; }
        }

        public override void Durum_Guncelle(string yeni_durum)
        {
            base.Durum_Guncelle(yeni_durum);
        }

        public override string YanitBilgisi()
        {
            return Yonetici_Yaniti;
        }
    }
}