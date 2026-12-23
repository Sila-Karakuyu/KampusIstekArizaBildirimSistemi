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
    public partial class teknikservis_anaekran : Form
    {
        private TeknikServis user;

        public teknikservis_anaekran(TeknikServis teknik)
        {
            InitializeComponent();
            this.user = teknik;

            bosluklaridoldur();
        }

        private void bosluklaridoldur()
        {
            lblAtananArizaSayisi.Text = user.AtananArizaSayisi().ToString();
            lblDevamEdenArizaSayisi.Text = user.DevamEdenArizaSayisi().ToString();

            dgvSonAtananArizalar.Rows.Clear();

            List<Arizalar> arizalar = user.AtananArizalar();
            int sayac = 0;

            foreach (Arizalar a in arizalar.Take(5))
            {
                sayac++;
                dgvSonAtananArizalar.Rows.Add(sayac, a.Baslik, a.Konum, a.Oncelik, a.Durum);
            }
        }

        Form ekran;

        private void btnMenuAnaSayfa_Click(object sender, EventArgs e)
        {
            bosluklaridoldur();
        }

        private void btnMenuArizalarim_Click(object sender, EventArgs e)
        {
            ekran = new teknikservis_arizalarim(user);
            ekran.Show();
            this.Close();
        }

        private void btnTumunuGor_Click(object sender, EventArgs e)
        {
            ekran = new teknikservis_arizalarim(user);
            ekran.Show();
            this.Close();
        }

        private void btnMenuCikis_Click(object sender, EventArgs e)
        {
            Girisekran.OturumuKapat(this);
        }
    }
}
