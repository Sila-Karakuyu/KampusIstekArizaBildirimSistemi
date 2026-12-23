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
    public partial class ogreci_anaekran : Form
    {
        private Ogrenci user;
        public ogreci_anaekran( Ogrenci ogrenci)
        {
            InitializeComponent();
            this.user = ogrenci;

            sonbildirimlerim();
        }

        private void sonbildirimlerim()
        {
            dgvSonBildirimler.Rows.Clear();

            foreach (Bildirim b in user.bildirimlerim().Take(5))
            {
                dgvSonBildirimler.Rows.Add(b.Tur, b.Baslik, b.Tarih.ToString("dd.MM.yyyy HH:mm"), b.Durum);
            }
        }

        Form ekran;

        private void btnMenuArizaBildir_Click(object sender, EventArgs e)
        {
            ekran = new ogrenci_arizabildir(user);
            ekran.Show();
            this.Close();
        }

        private void btnarizabildir_Click(object sender, EventArgs e)
        {
            ekran = new ogrenci_arizabildir(user);
            ekran.Show();
            this.Close();
        }

        private void btnistekgonder_Click(object sender, EventArgs e)
        {
            ekran = new ogrenci_istekgonder(user);
            ekran.Show();
            this.Close();
        }

        private void btnMenuIstekGonder_Click(object sender, EventArgs e)
        {
            ekran = new ogrenci_istekgonder(user);
            ekran.Show();
            this.Close();
        }

        private void btnTumunuGor_Click(object sender, EventArgs e)
        {
            ekran = new ogrenci_bildirimlerim(user);
            ekran.Show();
            this.Close();
        }

        private void btnMenuBildirimlerim_Click(object sender, EventArgs e)
        {
            ekran = new ogrenci_bildirimlerim(user);
            ekran.Show();
            this.Close();
        }

        private void btnMenuAnaSayfa_Click(object sender, EventArgs e)
        {
            sonbildirimlerim();
        }

        private void btnMenuCikis_Click(object sender, EventArgs e)
        {
            Girisekran.OturumuKapat(this);
        }
    }

}
