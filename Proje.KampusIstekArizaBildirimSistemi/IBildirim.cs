using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proje.KampusIstekArizaBildirimSistemi
{
    public interface IBildirim
    {
        void Durum_Guncelle(string yeni_durum );

        void Oncelik_Guncelle( string yeni_oncelik );

        void yanit_ver();

        string YanitBilgisi();

        string Tur { get; }

        string Baslik { get; }
    }
}
