namespace KampusIstekArizaBildirimSistemi
{
    partial class ogrenci_arizabildir
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ogrenci_arizabildir));
            txtKonum = new TextBox();
            txtAciklama = new TextBox();
            cmbArizaTuru = new ComboBox();
            btnArizaBildir = new Button();
            btnMenuCikis = new Button();
            btnMenuBildirimlerim = new Button();
            btnMenuIstekGonder = new Button();
            btnMenuArizaBildir = new Button();
            btnMenuAnaSayfa = new Button();
            SuspendLayout();
            // 
            // txtKonum
            // 
            txtKonum.BackColor = Color.WhiteSmoke;
            txtKonum.BorderStyle = BorderStyle.None;
            txtKonum.Location = new Point(85, 364);
            txtKonum.Multiline = true;
            txtKonum.Name = "txtKonum";
            txtKonum.Size = new Size(748, 44);
            txtKonum.TabIndex = 1;
            // 
            // txtAciklama
            // 
            txtAciklama.BackColor = Color.WhiteSmoke;
            txtAciklama.BorderStyle = BorderStyle.None;
            txtAciklama.Location = new Point(85, 485);
            txtAciklama.Multiline = true;
            txtAciklama.Name = "txtAciklama";
            txtAciklama.ScrollBars = ScrollBars.Vertical;
            txtAciklama.Size = new Size(748, 74);
            txtAciklama.TabIndex = 2;
            // 
            // cmbArizaTuru
            // 
            cmbArizaTuru.BackColor = Color.WhiteSmoke;
            cmbArizaTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbArizaTuru.FlatStyle = FlatStyle.Flat;
            cmbArizaTuru.FormattingEnabled = true;
            cmbArizaTuru.Items.AddRange(new object[] { "İnternet / Wi-Fi Arızası", "Elektrik Arızası", "Aydınlatma Arızası", "Su / Tesisat Arızası", "Isıtma / Soğutma Arızası", "Bilgisayar / Projeksiyon Arızası", "Mobilya / Donanım Arızası", "Temizlik / Hijyen Sorunu", "Diğer" });
            cmbArizaTuru.Location = new Point(85, 257);
            cmbArizaTuru.Name = "cmbArizaTuru";
            cmbArizaTuru.Size = new Size(748, 28);
            cmbArizaTuru.TabIndex = 3;
            // 
            // btnArizaBildir
            // 
            btnArizaBildir.BackColor = Color.Transparent;
            btnArizaBildir.Cursor = Cursors.Hand;
            btnArizaBildir.FlatAppearance.BorderSize = 0;
            btnArizaBildir.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnArizaBildir.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnArizaBildir.FlatStyle = FlatStyle.Flat;
            btnArizaBildir.Location = new Point(76, 600);
            btnArizaBildir.Name = "btnArizaBildir";
            btnArizaBildir.Size = new Size(768, 50);
            btnArizaBildir.TabIndex = 4;
            btnArizaBildir.UseVisualStyleBackColor = false;
            btnArizaBildir.Click += btnArizaBildir_Click;
            // 
            // btnMenuCikis
            // 
            btnMenuCikis.BackColor = Color.Transparent;
            btnMenuCikis.Cursor = Cursors.Hand;
            btnMenuCikis.FlatAppearance.BorderSize = 0;
            btnMenuCikis.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnMenuCikis.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnMenuCikis.FlatStyle = FlatStyle.Flat;
            btnMenuCikis.Location = new Point(956, 337);
            btnMenuCikis.Name = "btnMenuCikis";
            btnMenuCikis.Size = new Size(132, 26);
            btnMenuCikis.TabIndex = 11;
            btnMenuCikis.UseVisualStyleBackColor = false;
            btnMenuCikis.Click += btnMenuCikis_Click;
            // 
            // btnMenuBildirimlerim
            // 
            btnMenuBildirimlerim.BackColor = Color.Transparent;
            btnMenuBildirimlerim.Cursor = Cursors.Hand;
            btnMenuBildirimlerim.FlatAppearance.BorderSize = 0;
            btnMenuBildirimlerim.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnMenuBildirimlerim.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnMenuBildirimlerim.FlatStyle = FlatStyle.Flat;
            btnMenuBildirimlerim.Location = new Point(956, 295);
            btnMenuBildirimlerim.Name = "btnMenuBildirimlerim";
            btnMenuBildirimlerim.Size = new Size(158, 28);
            btnMenuBildirimlerim.TabIndex = 10;
            btnMenuBildirimlerim.UseVisualStyleBackColor = false;
            btnMenuBildirimlerim.Click += btnMenuBildirimlerim_Click;
            // 
            // btnMenuIstekGonder
            // 
            btnMenuIstekGonder.BackColor = Color.Transparent;
            btnMenuIstekGonder.Cursor = Cursors.Hand;
            btnMenuIstekGonder.FlatAppearance.BorderSize = 0;
            btnMenuIstekGonder.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnMenuIstekGonder.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnMenuIstekGonder.FlatStyle = FlatStyle.Flat;
            btnMenuIstekGonder.Location = new Point(956, 257);
            btnMenuIstekGonder.Name = "btnMenuIstekGonder";
            btnMenuIstekGonder.Size = new Size(158, 28);
            btnMenuIstekGonder.TabIndex = 9;
            btnMenuIstekGonder.UseVisualStyleBackColor = false;
            btnMenuIstekGonder.Click += btnMenuIstekGonder_Click;
            // 
            // btnMenuArizaBildir
            // 
            btnMenuArizaBildir.BackColor = Color.Transparent;
            btnMenuArizaBildir.Cursor = Cursors.Hand;
            btnMenuArizaBildir.FlatAppearance.BorderSize = 0;
            btnMenuArizaBildir.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnMenuArizaBildir.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnMenuArizaBildir.FlatStyle = FlatStyle.Flat;
            btnMenuArizaBildir.Location = new Point(956, 209);
            btnMenuArizaBildir.Name = "btnMenuArizaBildir";
            btnMenuArizaBildir.Size = new Size(142, 34);
            btnMenuArizaBildir.TabIndex = 8;
            btnMenuArizaBildir.UseVisualStyleBackColor = false;
            btnMenuArizaBildir.Click += btnMenuArizaBildir_Click;
            // 
            // btnMenuAnaSayfa
            // 
            btnMenuAnaSayfa.BackColor = Color.Transparent;
            btnMenuAnaSayfa.Cursor = Cursors.Hand;
            btnMenuAnaSayfa.FlatAppearance.BorderSize = 0;
            btnMenuAnaSayfa.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnMenuAnaSayfa.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnMenuAnaSayfa.FlatStyle = FlatStyle.Flat;
            btnMenuAnaSayfa.Location = new Point(956, 175);
            btnMenuAnaSayfa.Name = "btnMenuAnaSayfa";
            btnMenuAnaSayfa.Size = new Size(132, 28);
            btnMenuAnaSayfa.TabIndex = 7;
            btnMenuAnaSayfa.UseVisualStyleBackColor = false;
            btnMenuAnaSayfa.Click += btnMenuAnaSayfa_Click;
            // 
            // ogrenci_arizabildir
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1182, 703);
            Controls.Add(btnMenuCikis);
            Controls.Add(btnMenuBildirimlerim);
            Controls.Add(btnMenuIstekGonder);
            Controls.Add(btnMenuArizaBildir);
            Controls.Add(btnMenuAnaSayfa);
            Controls.Add(btnArizaBildir);
            Controls.Add(cmbArizaTuru);
            Controls.Add(txtAciklama);
            Controls.Add(txtKonum);
            DoubleBuffered = true;
            Name = "ogrenci_arizabildir";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ogrenci_arizabildir";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtKonum;
        private TextBox txtAciklama;
        private ComboBox cmbArizaTuru;
        private Button btnArizaBildir;
        private Button btnMenuCikis;
        private Button btnMenuBildirimlerim;
        private Button btnMenuIstekGonder;
        private Button btnMenuArizaBildir;
        private Button btnMenuAnaSayfa;
    }
}