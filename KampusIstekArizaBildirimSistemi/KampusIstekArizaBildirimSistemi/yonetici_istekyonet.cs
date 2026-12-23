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
    public partial class yonetici_istekyonet : Form
    {
        private Yonetici user;
        public yonetici_istekyonet(Yonetici yonetici)
        {
            InitializeComponent();
            this.user = yonetici;

            TabloDuldurma();
        }

        private void TabloDuldurma()
        {
            dgvGelenIstekler.Rows.Clear();

            List<İstekler> istekler = user.TumIstekler();
            int sayac = 0;

            foreach (İstekler i in istekler)
            {
                sayac++;
                int index = dgvGelenIstekler.Rows.Add(sayac, i.Kullanici_adi, i.Baslik, i.Konum, i.Tarih.ToString("dd.MM.yyyy HH:mm"), i.Durum);
                dgvGelenIstekler.Rows[index].Tag = i;
            }
        }

        private void dgvGelenIstekler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            İstekler i = dgvGelenIstekler.Rows[e.RowIndex].Tag as İstekler;
            if (i == null)
                return;

            seciliIstek = i;

            txtYoneticiYaniti.Text = i.Yonetici_Yaniti;
            cmbIstekDurum.SelectedIndex = cmbIstekDurum.Items.IndexOf(i.Durum);

            lblOgrenci.Text = i.Kullanici_adi;
            lblIstekBasligi.Text = i.Baslik;
            lblIstekKonum.Text = i.Konum;
            lblIstekAciklama.Text = i.Aciklama;
        }

        private İstekler seciliIstek;

        private void btnYanitiKaydet_Click(object sender, EventArgs e)
        {
            İstekler i = seciliIstek;
            if (i == null)
            {
                MessageBox.Show("Lütfen tablodan bir kayda çift tıklayınız.");
                return;
            }

            if (cmbIstekDurum.SelectedItem == null)
            {
                MessageBox.Show("Lütfen isteğin durumunu seçiniz.");
                return;
            }

            string yenidurum = cmbIstekDurum.SelectedItem.ToString();
            string not = txtYoneticiYaniti.Text;

            string mesaj = user.IstekYonet(i, yenidurum, not);
            MessageBox.Show(mesaj);

            TabloDuldurma();

            seciliIstek = null;

            txtYoneticiYaniti.Clear();
            cmbIstekDurum.SelectedIndex = -1;

            lblOgrenci.Text = "";
            lblIstekBasligi.Text = "";
            lblIstekKonum.Text = "";
            lblIstekAciklama.Text = "";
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
            TabloDuldurma();

            seciliIstek = null;

            lblOgrenci.Text = "";
            lblIstekBasligi.Text = "";
            lblIstekKonum.Text = "";
            lblIstekAciklama.Text = "";
        }

        private void btnMenuTumBildirimler_Click(object sender, EventArgs e)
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
