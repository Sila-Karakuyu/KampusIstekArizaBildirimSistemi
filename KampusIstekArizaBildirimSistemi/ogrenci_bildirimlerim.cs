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
    public partial class ogrenci_bildirimlerim : Form
    {
        private Ogrenci user;
        public ogrenci_bildirimlerim(Ogrenci ogrenci)
        {
            InitializeComponent();
            this.user = ogrenci;

            TumBildirimlerim();
        }

        private void TumBildirimlerim()
        {
            int no = 0;
            dgvBildirimlerim.Rows.Clear();

            foreach (Bildirim b in user.bildirimlerim())
            {
                no++;
                int index = dgvBildirimlerim.Rows.Add(no, b.Tur, b.Baslik, b.Konum, b.Tarih.ToString("dd.MM.yyyy HH:mm"), b.Durum);
                dgvBildirimlerim.Rows[index].Tag = b;
            }
        }

        private void dgvBildirimlerim_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Bildirim b = dgvBildirimlerim.Rows[e.RowIndex].Tag as Bildirim;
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
                detay += $"Yönetici yanıtı: {((İstekler)b).YanitBilgisi()}";
            }

            else if (b is Arizalar)
            {
                detay += $"Teknik servis notu: {b.YanitBilgisi()}";
            }

            MessageBox.Show(detay);
                
        }

        Form ekran;

        private void btnMenuAnaSayfa_Click(object sender, EventArgs e)
        {
            ekran = new ogreci_anaekran(user);
            ekran.Show();
            this.Close();
        }

        private void btnMenuArizaBildir_Click(object sender, EventArgs e)
        {
            ekran = new ogrenci_arizabildir(user);
            ekran.Show();
            this.Close();
        }

        private void btnMenuIstekGonder_Click(object sender, EventArgs e)
        {
            ekran = new ogrenci_istekgonder(user);
            ekran.Show();
            this.Close();
        }

        private void btnMenuBildirimlerim_Click(object sender, EventArgs e)
        {
            TumBildirimlerim();
        }

        private void btnMenuCikis_Click(object sender, EventArgs e)
        {
            Girisekran.OturumuKapat(this);
        }
    }
}
