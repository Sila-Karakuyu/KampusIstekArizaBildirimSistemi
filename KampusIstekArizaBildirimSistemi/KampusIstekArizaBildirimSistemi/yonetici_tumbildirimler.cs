using Proje.KampusIstekArizaBildirimSistemi;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KampusIstekArizaBildirimSistemi
{
    public partial class yonetici_tumbildirimler : Form
    {
        private Yonetici user;
        public yonetici_tumbildirimler(Yonetici yonetici)
        {
            InitializeComponent();
            this.user = yonetici;

            tumbildirimler();
        }

        private void tumbildirimler()
        {
            dgvTumBildirimler.Columns["colTur"].HeaderText = "Tür";
            dgvTumBildirimler.Columns["colOgrenci"].HeaderText = "Öğrenci";
            dgvTumBildirimler.Columns["colBaslik"].HeaderText = "Başlık";
            dgvTumBildirimler.Columns["colKonum"].HeaderText = "Konum";

            dgvTumBildirimler.Rows.Clear();

            List<Bildirim> bildirimler = user.TumBildirimler();

            int sayac = 0;

            foreach (Bildirim b in bildirimler)
            {
                sayac++;
                int index = dgvTumBildirimler.Rows.Add(sayac, b.Tur, b.Kullanici_adi, b.Baslik, b.Konum, b.Durum);
                dgvTumBildirimler.Rows[index].Tag = b;
            }
        }

        private void arizabildirimleri()
        {
            dgvTumBildirimler.Columns["colTur"].HeaderText = "Arıza Türü";
            dgvTumBildirimler.Columns["colOgrenci"].HeaderText = "Konum";
            dgvTumBildirimler.Columns["colBaslik"].HeaderText = "Tarih";
            dgvTumBildirimler.Columns["colKonum"].HeaderText = "Öncelik";

            dgvTumBildirimler.Rows.Clear();

            List<Arizalar> arizalar = user.TumArizalar();

            int sayac = 0;

            foreach (Arizalar a in arizalar)
            {
                sayac++;
                int index = dgvTumBildirimler.Rows.Add(sayac, a.Ariza_turu, a.Konum, a.Tarih.ToString("dd.MM.yyyy HH:mm"), a.Oncelik, a.Durum);
                dgvTumBildirimler.Rows[index].Tag = a;
            }
        }

        private void istekbildirimleri()
        {
            dgvTumBildirimler.Columns["colTur"].HeaderText = "Öğrenci";
            dgvTumBildirimler.Columns["colOgrenci"].HeaderText = "Başlık";
            dgvTumBildirimler.Columns["colBaslik"].HeaderText = "Konum";
            dgvTumBildirimler.Columns["colKonum"].HeaderText = "Tarih";

            dgvTumBildirimler.Rows.Clear();

            List<İstekler> istekler = user.TumIstekler();

            int sayac = 0;

            foreach (İstekler i in istekler)
            {
                sayac++;
                int index = dgvTumBildirimler.Rows.Add(sayac, i.Kullanici_adi, i.Baslik, i.Konum, i.Tarih.ToString("dd.MM.yyyy HH:mm"), i.Durum);
                dgvTumBildirimler.Rows[index].Tag = i;
            }
        }


        private void btnFiltreTumu_Click(object sender, EventArgs e)
        {
            tumbildirimler();
        }

        private void btnFiltreArizalar_Click(object sender, EventArgs e)
        {
            arizabildirimleri();
        }

        private void btnFiltreIstekler_Click(object sender, EventArgs e)
        {
            istekbildirimleri();
        }

        private void dgvTumBildirimler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Bildirim b = dgvTumBildirimler.Rows[e.RowIndex].Tag as Bildirim;
            if (b == null) return;

            string detay = "---Bildirim Detayı---" + "\n" +
                "Tür: " + b.Tur + "\n" +
                "Başlık: " + b.Baslik + "\n" +
                "Konum: " + b.Konum + "\n" +
                "Tarih: " + b.Tarih.ToString("dd.MM.yyyy HH:mm") + "\n" +
                "Açıklama: " + b.Aciklama + "\n" +
                "Durum: " + b.Durum + "\n";

            if (b is İstekler)
            {
                detay += $"Verilen yanıt: {((İstekler)b).YanitBilgisi()}";
            }

            else if (b is Arizalar)
            {
                detay += $"Benzer Bildirim Sayısı: {((Arizalar)b).BenzerBildirimSayisi((Arizalar)b)} \n Sistem Önceliği: {((Arizalar)b).SistemOnceligi} \n Öncelik: {((Arizalar)b).Oncelik} \n Teknik Servis Yanıtı: {((Arizalar)b).YanitBilgisi()}";
            }

            MessageBox.Show(detay);

        }

        Form ekran;

        private void btnMenuAnaSayfa_Click(object sender, EventArgs e)
        {
            ekran = new yonetici_anaekran(user);
            ekran.Show();
            this.Close();
        }

        private void btnMenuArizalariYonet_Click(object sender, EventArgs e)
        {
            ekran = new yonetici_arizayonet(user);
            ekran.Show();
            this.Close();
        }

        private void btnMenuIstekleriYonet_Click(object sender, EventArgs e)
        {
            ekran = new yonetici_istekyonet(user);
            ekran.Show();
            this.Close();
        }

        private void btnMenuTumBildirimler_Click(object sender, EventArgs e)
        {
            tumbildirimler();
        }

        private void btnMenuCikis_Click(object sender, EventArgs e)
        {
            Girisekran.OturumuKapat(this);
        }
    }
}
