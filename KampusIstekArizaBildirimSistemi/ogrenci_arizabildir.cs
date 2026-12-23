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
    public partial class ogrenci_arizabildir : Form
    {
        private Ogrenci user;
        public ogrenci_arizabildir(Ogrenci ogrenci)
        {
            InitializeComponent();
            this.user = ogrenci;
        }

        private void btnArizaBildir_Click(object sender, EventArgs e)
        {
            string tur = cmbArizaTuru.Text.Trim();
            string konum = txtKonum.Text.Trim();
            string acıklama = txtAciklama.Text.Trim();

            if (tur == "" || konum == "" || acıklama == "")
            {
                MessageBox.Show("Lütfen bütün alanları doldurunuz.");
                return;
            }

            string mesaj = user.Ariza_Bildir(tur, konum, acıklama);
            MessageBox.Show(mesaj);

            cmbArizaTuru.SelectedIndex = -1;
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
            cmbArizaTuru.SelectedIndex = -1;
            txtKonum.Text = "";
            txtAciklama.Text = "";
        }

        private void btnMenuIstekGonder_Click(object sender, EventArgs e)
        {
            ekran = new ogrenci_istekgonder(user);
            ekran.Show();
            this.Close();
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
