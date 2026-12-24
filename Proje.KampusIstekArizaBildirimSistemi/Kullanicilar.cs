using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proje.KampusIstekArizaBildirimSistemi
{
    public abstract class Kullanicilar
    {
        public string Kullanici_adi { get; set; }
        public string Sifre { get; set; }
        public string Yetki { get; set; }

        public Kullanicilar (string Kullaniciad, string Ksifre, string Kyetki)
        {
            this.Kullanici_adi = Kullaniciad;
            this.Sifre = Ksifre;
            this.Yetki = Kyetki;
        }
    }
}
