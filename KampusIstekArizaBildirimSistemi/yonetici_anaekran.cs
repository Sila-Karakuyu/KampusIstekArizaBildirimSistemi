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
    public partial class yonetici_anaekran : Form
    {
        private Yonetici user;
        public yonetici_anaekran(Yonetici yonetici)
        {
            InitializeComponent();
            this.user = yonetici;

            bosluklaridoldur();
        }

        private void bosluklaridoldur()
        {
            lblBekleyenIstekSayisi.Text = user.BekleyenIstekSayisi().ToString();
            lblAktifArizaSayisi.Text = user.AktifArizaSayisi().ToString();

            List<Bildirim> bildirimler = user.TumBildirimler();

            dgvSonGelenBildirimler.Rows.Clear();

            foreach (Bildirim b in bildirimler.Take(5))
            {
                dgvSonGelenBildirimler.Rows.Add(b.Tur, b.Baslik, b.Konum, b.Durum);
            }

        }

        Form ekran;

        private void btnMenuAnaSayfa_Click(object sender, EventArgs e)
        {
            bosluklaridoldur();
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
            ekran = new yonetici_tumbildirimler(user);
            ekran.Show();
            this.Close();
        }

        private void btnTumunuGor_Click(object sender, EventArgs e)
        {
            ekran = new yonetici_tumbildirimler(user);
            ekran.Show();
            this.Close();
        }

        private void btnMenuCikis_Click(object sender, EventArgs e)
        {
            Girisekran.OturumuKapat(this);
        }
    }
}
