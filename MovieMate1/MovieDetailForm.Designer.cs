namespace MovieMate1
{
    partial class MovieDetailForm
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
            this.lblFilmAdi = new System.Windows.Forms.Label();
            this.txtOzet = new System.Windows.Forms.TextBox();
            this.dgvReviews = new System.Windows.Forms.DataGridView();
            this.lstOyuncular = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblYil = new System.Windows.Forms.Label();
            this.lblYonetmen = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbPuan = new System.Windows.Forms.ComboBox();
            this.txtYorum = new System.Windows.Forms.TextBox();
            this.btnPuanVer = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbDurum = new System.Windows.Forms.ComboBox();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.txtKullaniciNotu = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnDurumKaydet = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).BeginInit();
            this.SuspendLayout();
            // 
            // lblFilmAdi
            // 
            this.lblFilmAdi.AutoSize = true;
            this.lblFilmAdi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFilmAdi.Location = new System.Drawing.Point(52, 23);
            this.lblFilmAdi.Name = "lblFilmAdi";
            this.lblFilmAdi.Size = new System.Drawing.Size(52, 25);
            this.lblFilmAdi.TabIndex = 0;
            this.lblFilmAdi.Text = "Film";
            // 
            // txtOzet
            // 
            this.txtOzet.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOzet.Location = new System.Drawing.Point(31, 134);
            this.txtOzet.Multiline = true;
            this.txtOzet.Name = "txtOzet";
            this.txtOzet.ReadOnly = true;
            this.txtOzet.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOzet.Size = new System.Drawing.Size(471, 132);
            this.txtOzet.TabIndex = 4;
            // 
            // dgvReviews
            // 
            this.dgvReviews.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReviews.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReviews.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvReviews.Location = new System.Drawing.Point(0, 380);
            this.dgvReviews.Name = "dgvReviews";
            this.dgvReviews.RowHeadersWidth = 51;
            this.dgvReviews.RowTemplate.Height = 24;
            this.dgvReviews.Size = new System.Drawing.Size(1271, 220);
            this.dgvReviews.TabIndex = 6;
            // 
            // lstOyuncular
            // 
            this.lstOyuncular.FormattingEnabled = true;
            this.lstOyuncular.ItemHeight = 16;
            this.lstOyuncular.Location = new System.Drawing.Point(580, 75);
            this.lstOyuncular.Name = "lstOyuncular";
            this.lstOyuncular.Size = new System.Drawing.Size(262, 132);
            this.lstOyuncular.TabIndex = 7;
            this.lstOyuncular.SelectedIndexChanged += new System.EventHandler(this.lstOyuncular_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(577, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 16);
            this.label1.TabIndex = 8;
            this.label1.Text = "Oyuncu Kadrosu";
            // 
            // lblYil
            // 
            this.lblYil.AutoSize = true;
            this.lblYil.Location = new System.Drawing.Point(38, 75);
            this.lblYil.Name = "lblYil";
            this.lblYil.Size = new System.Drawing.Size(22, 16);
            this.lblYil.TabIndex = 9;
            this.lblYil.Text = "Yıl";
            this.lblYil.Click += new System.EventHandler(this.lblYil_Click);
            // 
            // lblYonetmen
            // 
            this.lblYonetmen.AutoSize = true;
            this.lblYonetmen.Location = new System.Drawing.Point(97, 75);
            this.lblYonetmen.Name = "lblYonetmen";
            this.lblYonetmen.Size = new System.Drawing.Size(68, 16);
            this.lblYonetmen.TabIndex = 10;
            this.lblYonetmen.Text = "Yönetmen";
            this.lblYonetmen.Click += new System.EventHandler(this.lblYonetmen_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(38, 397);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 16);
            this.label2.TabIndex = 11;
            this.label2.Text = "Puanınız";
            // 
            // cmbPuan
            // 
            this.cmbPuan.FormattingEnabled = true;
            this.cmbPuan.Location = new System.Drawing.Point(120, 394);
            this.cmbPuan.Name = "cmbPuan";
            this.cmbPuan.Size = new System.Drawing.Size(121, 24);
            this.cmbPuan.TabIndex = 12;
            // 
            // txtYorum
            // 
            this.txtYorum.Location = new System.Drawing.Point(31, 446);
            this.txtYorum.Multiline = true;
            this.txtYorum.Name = "txtYorum";
            this.txtYorum.Size = new System.Drawing.Size(274, 142);
            this.txtYorum.TabIndex = 13;
            // 
            // btnPuanVer
            // 
            this.btnPuanVer.Location = new System.Drawing.Point(447, 493);
            this.btnPuanVer.Name = "btnPuanVer";
            this.btnPuanVer.Size = new System.Drawing.Size(239, 36);
            this.btnPuanVer.TabIndex = 14;
            this.btnPuanVer.Text = "Puanla ve Yorum Yap";
            this.btnPuanVer.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(28, 427);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 16);
            this.label3.TabIndex = 15;
            this.label3.Text = "Yorumunuz";
            // 
            // cmbDurum
            // 
            this.cmbDurum.FormattingEnabled = true;
            this.cmbDurum.Items.AddRange(new object[] {
            "İzlendi",
            "İzlenecek",
            "Yarım Bıraktım",
            "Tekrar İzleyeceğim"});
            this.cmbDurum.Location = new System.Drawing.Point(978, 66);
            this.cmbDurum.Name = "cmbDurum";
            this.cmbDurum.Size = new System.Drawing.Size(121, 24);
            this.cmbDurum.TabIndex = 16;
            // 
            // dtpTarih
            // 
            this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTarih.Location = new System.Drawing.Point(978, 132);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(108, 22);
            this.dtpTarih.TabIndex = 17;
            // 
            // txtKullaniciNotu
            // 
            this.txtKullaniciNotu.Location = new System.Drawing.Point(978, 198);
            this.txtKullaniciNotu.Multiline = true;
            this.txtKullaniciNotu.Name = "txtKullaniciNotu";
            this.txtKullaniciNotu.Size = new System.Drawing.Size(100, 22);
            this.txtKullaniciNotu.TabIndex = 18;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(975, 170);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(190, 16);
            this.label4.TabIndex = 19;
            this.label4.Text = "Film hakkında kendime notlar...";
            // 
            // btnDurumKaydet
            // 
            this.btnDurumKaydet.BackColor = System.Drawing.Color.SeaGreen;
            this.btnDurumKaydet.Location = new System.Drawing.Point(978, 248);
            this.btnDurumKaydet.Name = "btnDurumKaydet";
            this.btnDurumKaydet.Size = new System.Drawing.Size(149, 35);
            this.btnDurumKaydet.TabIndex = 20;
            this.btnDurumKaydet.Text = "Durumu Güncelle";
            this.btnDurumKaydet.UseVisualStyleBackColor = false;
            this.btnDurumKaydet.Click += new System.EventHandler(this.btnDurumKaydet_Click);
            // 
            // MovieDetailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1271, 600);
            this.Controls.Add(this.btnDurumKaydet);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtKullaniciNotu);
            this.Controls.Add(this.dtpTarih);
            this.Controls.Add(this.cmbDurum);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnPuanVer);
            this.Controls.Add(this.txtYorum);
            this.Controls.Add(this.cmbPuan);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblYonetmen);
            this.Controls.Add(this.lblYil);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lstOyuncular);
            this.Controls.Add(this.dgvReviews);
            this.Controls.Add(this.txtOzet);
            this.Controls.Add(this.lblFilmAdi);
            this.Name = "MovieDetailForm";
            this.Text = "MovieDetailForm";
            this.Load += new System.EventHandler(this.MovieDetailForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReviews)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFilmAdi;
        private System.Windows.Forms.TextBox txtOzet;
        private System.Windows.Forms.DataGridView dgvReviews;
        private System.Windows.Forms.ListBox lstOyuncular;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblYil;
        private System.Windows.Forms.Label lblYonetmen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbPuan;
        private System.Windows.Forms.TextBox txtYorum;
        private System.Windows.Forms.Button btnPuanVer;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbDurum;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.TextBox txtKullaniciNotu;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnDurumKaydet;
    }
}