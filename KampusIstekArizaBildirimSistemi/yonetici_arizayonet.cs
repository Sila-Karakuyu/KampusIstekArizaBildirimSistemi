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
    public partial class yonetici_arizayonet : Form
    {
        private Yonetici user;
        public yonetici_arizayonet(Yonetici yonetici)
        {
            InitializeComponent();
            this.user = yonetici;

            TabloDuldurma();
        }

        private void TabloDuldurma()
        {
            dgvGelenArizalar.Rows.Clear();

            List<Arizalar> arizalar = user.TumArizalar();
            int sayac = 0;

            foreach (Arizalar a in arizalar)
            {
                sayac++;
                int index = dgvGelenArizalar.Rows.Add(sayac, a.Baslik, a.Konum, a.Tarih.ToString("dd.MM.yyyy HH:mm"), a.Oncelik, a.Durum);
                dgvGelenArizalar.Rows[index].Tag = a;
            }

            cmbTeknikPersonelAta.Items.Clear();

            foreach (TeknikServis t in user.teknikpersoneller())
                cmbTeknikPersonelAta.Items.Add(t.Kullanici_adi);
        }

        private void dgvGelenArizalar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Arizalar a = dgvGelenArizalar.Rows[e.RowIndex].Tag as Arizalar;
            if (a == null)
                return;

            seciliAriza = a;

            cmbOncelikDegistir.SelectedIndex = cmbOncelikDegistir.Items.IndexOf(a.Oncelik);
            cmbTeknikPersonelAta.SelectedIndex = cmbTeknikPersonelAta.Items.IndexOf(a.Teknik_Servis);

            lblArizaBasligi.Text = a.Ariza_turu;
            lblArizaKonum.Text = a.Konum;
            lblSistemOnceligi.Text = a.SistemOnceligi;
            lblArizaAciklama.Text = a.Aciklama;
            lblBenzerBildirimSayisi.Text = a.BenzerBildirimSayisi(a).ToString();
        }

        private Arizalar seciliAriza;

        private void btnKaydetAta_Click(object sender, EventArgs e)
        {
            Arizalar a = seciliAriza;
            if (a == null)
            {
                MessageBox.Show("Lütfen tablodan bir kayda çift tıklayınız.");
                return;
            }

            if (cmbOncelikDegistir.SelectedItem == null)
            {
                MessageBox.Show("Lütfen arızanın önceliğini seçiniz.");
                return;
            }

            string yenioncelik = cmbOncelikDegistir.SelectedItem.ToString();
            string teknikp = cmbTeknikPersonelAta.SelectedItem?.ToString();

            string mesaj = user.ArizaYonet(seciliAriza, yenioncelik, teknikp);
            MessageBox.Show(mesaj);

            TabloDuldurma();

            seciliAriza = null;

            lblArizaBasligi.Text = "";
            lblArizaKonum.Text = "";
            lblSistemOnceligi.Text = "";
            lblArizaAciklama.Text = "";
            lblBenzerBildirimSayisi.Text = "";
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
            TabloDuldurma();

            seciliAriza = null;

            lblArizaBasligi.Text = "";
            lblArizaKonum.Text = "";
            lblSistemOnceligi.Text = "";
            lblArizaAciklama.Text = "";
            lblBenzerBildirimSayisi.Text = "";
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

        private void btnMenuCikis_Click(object sender, EventArgs e)
        {
            Girisekran.OturumuKapat(this);
        }
    }
}
