namespace KampusIstekArizaBildirimSistemi
{
    partial class Girisekran
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Girisekran));
            btnGirisYap = new Button();
            txtSifre = new TextBox();
            txtKullaniciAdi = new TextBox();
            SuspendLayout();
            // 
            // btnGirisYap
            // 
            btnGirisYap.BackColor = Color.Transparent;
            btnGirisYap.Cursor = Cursors.Hand;
            btnGirisYap.FlatAppearance.BorderSize = 0;
            btnGirisYap.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnGirisYap.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnGirisYap.FlatStyle = FlatStyle.Flat;
            btnGirisYap.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnGirisYap.ForeColor = Color.Transparent;
            btnGirisYap.Location = new Point(409, 543);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(362, 50);
            btnGirisYap.TabIndex = 5;
            btnGirisYap.UseVisualStyleBackColor = false;
            btnGirisYap.Click += btnGirisYap_Click;
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.WhiteSmoke;
            txtSifre.BorderStyle = BorderStyle.None;
            txtSifre.Location = new Point(416, 442);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(355, 20);
            txtSifre.TabIndex = 4;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.BackColor = Color.WhiteSmoke;
            txtKullaniciAdi.BorderStyle = BorderStyle.None;
            txtKullaniciAdi.Location = new Point(416, 313);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(355, 20);
            txtKullaniciAdi.TabIndex = 2;
            // 
            // Girisekran
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(234, 244, 236);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1182, 703);
            Controls.Add(btnGirisYap);
            Controls.Add(txtSifre);
            Controls.Add(txtKullaniciAdi);
            DoubleBuffered = true;
            Name = "Girisekran";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Giriş Ekranı";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtKullaniciAdi;
        private Button btnGirisYap;
        private TextBox txtSifre;
    }
}
