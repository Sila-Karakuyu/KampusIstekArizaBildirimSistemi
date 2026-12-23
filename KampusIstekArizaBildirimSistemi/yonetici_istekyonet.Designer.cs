namespace KampusIstekArizaBildirimSistemi
{
    partial class yonetici_istekyonet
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(yonetici_istekyonet));
            btnMenuCikis = new Button();
            btnMenuTumBildirimler = new Button();
            btnMenuIstekleriYonet = new Button();
            btnMenuArizalariYonet = new Button();
            btnMenuAnaSayfa = new Button();
            dgvGelenIstekler = new DataGridView();
            colNo = new DataGridViewTextBoxColumn();
            colOgrenci = new DataGridViewTextBoxColumn();
            colBaslik = new DataGridViewTextBoxColumn();
            colKonum = new DataGridViewTextBoxColumn();
            colTarih = new DataGridViewTextBoxColumn();
            colDurum = new DataGridViewTextBoxColumn();
            lblOgrenci = new Label();
            lblIstekBasligi = new Label();
            lblIstekKonum = new Label();
            lblIstekAciklama = new Label();
            cmbIstekDurum = new ComboBox();
            txtYoneticiYaniti = new TextBox();
            btnYanitiKaydet = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvGelenIstekler).BeginInit();
            SuspendLayout();
            // 
            // btnMenuCikis
            // 
            btnMenuCikis.BackColor = Color.Transparent;
            btnMenuCikis.Cursor = Cursors.Hand;
            btnMenuCikis.FlatAppearance.BorderSize = 0;
            btnMenuCikis.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnMenuCikis.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnMenuCikis.FlatStyle = FlatStyle.Flat;
            btnMenuCikis.Location = new Point(958, 341);
            btnMenuCikis.Name = "btnMenuCikis";
            btnMenuCikis.Size = new Size(130, 26);
            btnMenuCikis.TabIndex = 36;
            btnMenuCikis.UseVisualStyleBackColor = false;
            btnMenuCikis.Click += btnMenuCikis_Click;
            // 
            // btnMenuTumBildirimler
            // 
            btnMenuTumBildirimler.BackColor = Color.Transparent;
            btnMenuTumBildirimler.Cursor = Cursors.Hand;
            btnMenuTumBildirimler.FlatAppearance.BorderSize = 0;
            btnMenuTumBildirimler.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnMenuTumBildirimler.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnMenuTumBildirimler.FlatStyle = FlatStyle.Flat;
            btnMenuTumBildirimler.Location = new Point(958, 299);
            btnMenuTumBildirimler.Name = "btnMenuTumBildirimler";
            btnMenuTumBildirimler.Size = new Size(164, 28);
            btnMenuTumBildirimler.TabIndex = 35;
            btnMenuTumBildirimler.UseVisualStyleBackColor = false;
            btnMenuTumBildirimler.Click += btnMenuTumBildirimler_Click;
            // 
            // btnMenuIstekleriYonet
            // 
            btnMenuIstekleriYonet.BackColor = Color.Transparent;
            btnMenuIstekleriYonet.Cursor = Cursors.Hand;
            btnMenuIstekleriYonet.FlatAppearance.BorderSize = 0;
            btnMenuIstekleriYonet.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnMenuIstekleriYonet.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnMenuIstekleriYonet.FlatStyle = FlatStyle.Flat;
            btnMenuIstekleriYonet.Location = new Point(958, 259);
            btnMenuIstekleriYonet.Name = "btnMenuIstekleriYonet";
            btnMenuIstekleriYonet.Size = new Size(164, 25);
            btnMenuIstekleriYonet.TabIndex = 34;
            btnMenuIstekleriYonet.UseVisualStyleBackColor = false;
            btnMenuIstekleriYonet.Click += btnMenuIstekleriYonet_Click;
            // 
            // btnMenuArizalariYonet
            // 
            btnMenuArizalariYonet.BackColor = Color.Transparent;
            btnMenuArizalariYonet.Cursor = Cursors.Hand;
            btnMenuArizalariYonet.FlatAppearance.BorderSize = 0;
            btnMenuArizalariYonet.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnMenuArizalariYonet.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnMenuArizalariYonet.FlatStyle = FlatStyle.Flat;
            btnMenuArizalariYonet.Location = new Point(958, 213);
            btnMenuArizalariYonet.Name = "btnMenuArizalariYonet";
            btnMenuArizalariYonet.Size = new Size(164, 28);
            btnMenuArizalariYonet.TabIndex = 33;
            btnMenuArizalariYonet.UseVisualStyleBackColor = false;
            btnMenuArizalariYonet.Click += btnMenuArizalariYonet_Click;
            // 
            // btnMenuAnaSayfa
            // 
            btnMenuAnaSayfa.BackColor = Color.Transparent;
            btnMenuAnaSayfa.Cursor = Cursors.Hand;
            btnMenuAnaSayfa.FlatAppearance.BorderSize = 0;
            btnMenuAnaSayfa.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnMenuAnaSayfa.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnMenuAnaSayfa.FlatStyle = FlatStyle.Flat;
            btnMenuAnaSayfa.Location = new Point(958, 179);
            btnMenuAnaSayfa.Name = "btnMenuAnaSayfa";
            btnMenuAnaSayfa.Size = new Size(130, 28);
            btnMenuAnaSayfa.TabIndex = 32;
            btnMenuAnaSayfa.UseVisualStyleBackColor = false;
            btnMenuAnaSayfa.Click += btnMenuAnaSayfa_Click;
            // 
            // dgvGelenIstekler
            // 
            dgvGelenIstekler.AllowUserToAddRows = false;
            dgvGelenIstekler.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(234, 244, 236);
            dataGridViewCellStyle1.ForeColor = Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(175, 215, 188);
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            dgvGelenIstekler.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvGelenIstekler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGelenIstekler.BackgroundColor = Color.White;
            dgvGelenIstekler.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.DarkGreen;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.DarkGreen;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvGelenIstekler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvGelenIstekler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGelenIstekler.Columns.AddRange(new DataGridViewColumn[] { colNo, colOgrenci, colBaslik, colKonum, colTarih, colDurum });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(175, 215, 188);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvGelenIstekler.DefaultCellStyle = dataGridViewCellStyle3;
            dgvGelenIstekler.EnableHeadersVisualStyles = false;
            dgvGelenIstekler.Location = new Point(65, 223);
            dgvGelenIstekler.MultiSelect = false;
            dgvGelenIstekler.Name = "dgvGelenIstekler";
            dgvGelenIstekler.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(234, 244, 236);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(175, 215, 188);
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvGelenIstekler.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvGelenIstekler.RowHeadersVisible = false;
            dgvGelenIstekler.RowHeadersWidth = 51;
            dgvGelenIstekler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGelenIstekler.Size = new Size(801, 153);
            dgvGelenIstekler.TabIndex = 37;
            dgvGelenIstekler.CellDoubleClick += dgvGelenIstekler_CellDoubleClick;
            // 
            // colNo
            // 
            colNo.HeaderText = "No";
            colNo.MinimumWidth = 6;
            colNo.Name = "colNo";
            colNo.ReadOnly = true;
            // 
            // colOgrenci
            // 
            colOgrenci.HeaderText = "Öğrenci";
            colOgrenci.MinimumWidth = 6;
            colOgrenci.Name = "colOgrenci";
            colOgrenci.ReadOnly = true;
            // 
            // colBaslik
            // 
            colBaslik.HeaderText = "Başlık";
            colBaslik.MinimumWidth = 6;
            colBaslik.Name = "colBaslik";
            colBaslik.ReadOnly = true;
            // 
            // colKonum
            // 
            colKonum.HeaderText = "Konum";
            colKonum.MinimumWidth = 6;
            colKonum.Name = "colKonum";
            colKonum.ReadOnly = true;
            // 
            // colTarih
            // 
            colTarih.HeaderText = "Tarih";
            colTarih.MinimumWidth = 6;
            colTarih.Name = "colTarih";
            colTarih.ReadOnly = true;
            // 
            // colDurum
            // 
            colDurum.HeaderText = "Durum";
            colDurum.MinimumWidth = 6;
            colDurum.Name = "colDurum";
            colDurum.ReadOnly = true;
            // 
            // lblOgrenci
            // 
            lblOgrenci.AutoSize = true;
            lblOgrenci.BackColor = Color.WhiteSmoke;
            lblOgrenci.Location = new Point(74, 489);
            lblOgrenci.Name = "lblOgrenci";
            lblOgrenci.Size = new Size(0, 20);
            lblOgrenci.TabIndex = 38;
            // 
            // lblIstekBasligi
            // 
            lblIstekBasligi.AutoSize = true;
            lblIstekBasligi.BackColor = Color.WhiteSmoke;
            lblIstekBasligi.Location = new Point(274, 489);
            lblIstekBasligi.Name = "lblIstekBasligi";
            lblIstekBasligi.Size = new Size(0, 20);
            lblIstekBasligi.TabIndex = 39;
            // 
            // lblIstekKonum
            // 
            lblIstekKonum.AutoSize = true;
            lblIstekKonum.BackColor = Color.WhiteSmoke;
            lblIstekKonum.Location = new Point(479, 489);
            lblIstekKonum.Name = "lblIstekKonum";
            lblIstekKonum.Size = new Size(0, 20);
            lblIstekKonum.TabIndex = 40;
            // 
            // lblIstekAciklama
            // 
            lblIstekAciklama.AutoSize = true;
            lblIstekAciklama.BackColor = Color.WhiteSmoke;
            lblIstekAciklama.Location = new Point(74, 572);
            lblIstekAciklama.Name = "lblIstekAciklama";
            lblIstekAciklama.Size = new Size(0, 20);
            lblIstekAciklama.TabIndex = 41;
            // 
            // cmbIstekDurum
            // 
            cmbIstekDurum.BackColor = Color.WhiteSmoke;
            cmbIstekDurum.FlatStyle = FlatStyle.Flat;
            cmbIstekDurum.FormattingEnabled = true;
            cmbIstekDurum.Items.AddRange(new object[] { "Beklemede", "Onaylandı", "Reddedildi" });
            cmbIstekDurum.Location = new Point(679, 486);
            cmbIstekDurum.Name = "cmbIstekDurum";
            cmbIstekDurum.Size = new Size(151, 28);
            cmbIstekDurum.TabIndex = 42;
            // 
            // txtYoneticiYaniti
            // 
            txtYoneticiYaniti.BackColor = Color.WhiteSmoke;
            txtYoneticiYaniti.BorderStyle = BorderStyle.None;
            txtYoneticiYaniti.Location = new Point(392, 572);
            txtYoneticiYaniti.Multiline = true;
            txtYoneticiYaniti.Name = "txtYoneticiYaniti";
            txtYoneticiYaniti.Size = new Size(279, 72);
            txtYoneticiYaniti.TabIndex = 43;
            // 
            // btnYanitiKaydet
            // 
            btnYanitiKaydet.BackColor = Color.Transparent;
            btnYanitiKaydet.Cursor = Cursors.Hand;
            btnYanitiKaydet.FlatAppearance.BorderSize = 0;
            btnYanitiKaydet.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnYanitiKaydet.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnYanitiKaydet.FlatStyle = FlatStyle.Flat;
            btnYanitiKaydet.Location = new Point(712, 568);
            btnYanitiKaydet.Name = "btnYanitiKaydet";
            btnYanitiKaydet.Size = new Size(142, 76);
            btnYanitiKaydet.TabIndex = 44;
            btnYanitiKaydet.UseVisualStyleBackColor = false;
            btnYanitiKaydet.Click += btnYanitiKaydet_Click;
            // 
            // yonetici_istekyonet
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1182, 703);
            Controls.Add(btnYanitiKaydet);
            Controls.Add(txtYoneticiYaniti);
            Controls.Add(cmbIstekDurum);
            Controls.Add(lblIstekAciklama);
            Controls.Add(lblIstekKonum);
            Controls.Add(lblIstekBasligi);
            Controls.Add(lblOgrenci);
            Controls.Add(dgvGelenIstekler);
            Controls.Add(btnMenuCikis);
            Controls.Add(btnMenuTumBildirimler);
            Controls.Add(btnMenuIstekleriYonet);
            Controls.Add(btnMenuArizalariYonet);
            Controls.Add(btnMenuAnaSayfa);
            DoubleBuffered = true;
            Name = "yonetici_istekyonet";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "yonetici_istekyonet";
            ((System.ComponentModel.ISupportInitialize)dgvGelenIstekler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnMenuCikis;
        private Button btnMenuTumBildirimler;
        private Button btnMenuIstekleriYonet;
        private Button btnMenuArizalariYonet;
        private Button btnMenuAnaSayfa;
        private DataGridView dgvGelenIstekler;
        private Label lblOgrenci;
        private Label lblIstekBasligi;
        private Label lblIstekKonum;
        private Label lblIstekAciklama;
        private ComboBox cmbIstekDurum;
        private TextBox txtYoneticiYaniti;
        private Button btnYanitiKaydet;
        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colOgrenci;
        private DataGridViewTextBoxColumn colBaslik;
        private DataGridViewTextBoxColumn colKonum;
        private DataGridViewTextBoxColumn colTarih;
        private DataGridViewTextBoxColumn colDurum;
    }
}