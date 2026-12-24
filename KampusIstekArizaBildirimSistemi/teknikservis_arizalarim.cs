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
    public partial class teknikservis_arizalarim : Form
    {
        private TeknikServis user;
        public teknikservis_arizalarim(TeknikServis teknik)
        {
            InitializeComponent();
            this.user = teknik;

            TabloDuldurma();
        }

        private void TabloDuldurma()
        {
            dgvAtananArizalar.Rows.Clear();

            List<Arizalar> arizalar = user.AtananArizalar();
            int sayac = 0;

            foreach (Arizalar a in arizalar)
            {
                sayac++;
                int index = dgvAtananArizalar.Rows.Add(sayac, a.Baslik, a.Konum, a.Oncelik, a.Durum);
                dgvAtananArizalar.Rows[index].Tag = a;
            }
        }

        private void dgvAtananArizalar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Arizalar a = dgvAtananArizalar.Rows[e.RowIndex].Tag as Arizalar;
            if (a == null)
                return;

            seciliAriza = a;

            cmbArizaDurumu.SelectedIndex = cmbArizaDurumu.Items.IndexOf(a.Durum);

            lblArizaBasligi.Text = a.Ariza_turu;
            lblArizaKonumu.Text = a.Konum;
            lblArizaOnceligi.Text = a.Oncelik;
            lblArizaAciklama.Text = a.Aciklama;
            txtTeknikServisNotu.Text = a.TeknikS_Notu;

        }

        private Arizalar seciliAriza;

        private void btnGuncellemeyiKaydet_Click(object sender, EventArgs e)
        {
            Arizalar a = seciliAriza;
            if (a == null)
            {
                MessageBox.Show("Lütfen tablodan bir kayda çift tıklayınız.");
                return;
            }
            
            if (cmbArizaDurumu.SelectedItem == null)
            {
                MessageBox.Show("Lütfen arızanın durumu seçiniz.");
                return;
            }

            string yeniDurum = cmbArizaDurumu.SelectedItem.ToString();
            string not = txtTeknikServisNotu.Text.Trim();

            string mesaj = user.ArizaGuncelle(a, yeniDurum, not);
            MessageBox.Show(mesaj);

            TabloDuldurma();

            seciliAriza = null;

            cmbArizaDurumu.SelectedIndex = -1;

            lblArizaBasligi.Text = "";
            lblArizaKonumu.Text = "";
            lblArizaOnceligi.Text = "";
            lblArizaAciklama.Text = "";
            txtTeknikServisNotu.Text = "";
        }

        Form ekran;

        private void btnMenuAnaSayfa_Click(object sender, EventArgs e)
        {
            ekran = new teknikservis_anaekran(user);
            ekran.Show();
            this.Close();
        }

        private void btnMenuArizalarim_Click(object sender, EventArgs e)
        {
            TabloDuldurma();

            seciliAriza = null;

            lblArizaBasligi.Text = "";
            lblArizaKonumu.Text = "";
            lblArizaOnceligi.Text = "";
            lblArizaAciklama.Text = "";
            txtTeknikServisNotu.Text = "";
        }

        private void btnMenuCikis_Click(object sender, EventArgs e)
        {
            Girisekran.OturumuKapat(this);
        }
    }
}
