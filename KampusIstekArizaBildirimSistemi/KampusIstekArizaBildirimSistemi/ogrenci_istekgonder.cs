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
    public partial class ogrenci_istekgonder : Form
    {
        private Ogrenci user;

        public ogrenci_istekgonder(Ogrenci ogrenci)
        {
            InitializeComponent();
            this.user = ogrenci;
        }

        private void btnIstekGonder_Click(object sender, EventArgs e)
        {
            string tur = txtIstekBasligi.Text.Trim();
            string konum = txtKonum.Text.Trim();
            string aciklama = txtAciklama.Text.Trim();

            if (tur == "" || konum == "" || aciklama == "")
            {
                MessageBox.Show("Lütfen bütün alanları doldurunuz.");
                return;
            }

            string mesaj = user.Istek_Gonder(tur, konum, aciklama);
            MessageBox.Show(mesaj);

            txtIstekBasligi.Text = "";
            txtKonum.Text = "";
            txtAciklama.Text = "";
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
            txtIstekBasligi.Text = "";
            txtKonum.Text = "";
            txtAciklama.Text = "";
        }

        private void btnMenuBildirimlerim_Click(object sender, EventArgs e)
        {
            ekran = new ogrenci_bildirimlerim(user);
            ekran.Show();
            this.Close();
        }

        private void btnMenuCikis_Click(object sender, EventArgs e)
        {
            Girisekran.OturumuKapat(this);
        }
    }
}
