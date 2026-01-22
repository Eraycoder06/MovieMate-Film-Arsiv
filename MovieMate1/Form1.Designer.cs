namespace MovieMate1
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.pTop = new System.Windows.Forms.Panel();
            this.btnRastgele = new System.Windows.Forms.Button();
            this.btnOner = new System.Windows.Forms.Button();
            this.cmbSirala = new System.Windows.Forms.ComboBox();
            this.btnListem = new System.Windows.Forms.Button();
            this.btnWatchlist = new System.Windows.Forms.Button();
            this.btnFilterGenre = new System.Windows.Forms.Button();
            this.cmbFilterGenre = new System.Windows.Forms.ComboBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnAddMovie = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.dosyaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listemiExcelOlarakİndirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.çıkışYapToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hesapToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.profilAyarlarımToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yonetimToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yöneticiPaneliToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dgvMovies = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.listemeEkleDüzenleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel1.SuspendLayout();
            this.pTop.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovies)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.pTop, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.dgvMovies, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1799, 773);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // pTop
            // 
            this.pTop.Controls.Add(this.btnRastgele);
            this.pTop.Controls.Add(this.btnOner);
            this.pTop.Controls.Add(this.cmbSirala);
            this.pTop.Controls.Add(this.btnListem);
            this.pTop.Controls.Add(this.btnWatchlist);
            this.pTop.Controls.Add(this.btnFilterGenre);
            this.pTop.Controls.Add(this.cmbFilterGenre);
            this.pTop.Controls.Add(this.lblUser);
            this.pTop.Controls.Add(this.btnAddMovie);
            this.pTop.Controls.Add(this.btnRefresh);
            this.pTop.Controls.Add(this.btnSearch);
            this.pTop.Controls.Add(this.txtSearch);
            this.pTop.Controls.Add(this.menuStrip1);
            this.pTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pTop.Location = new System.Drawing.Point(3, 3);
            this.pTop.Name = "pTop";
            this.pTop.Size = new System.Drawing.Size(1793, 64);
            this.pTop.TabIndex = 2;
            // 
            // btnRastgele
            // 
            this.btnRastgele.BackColor = System.Drawing.Color.DarkViolet;
            this.btnRastgele.ForeColor = System.Drawing.Color.White;
            this.btnRastgele.Location = new System.Drawing.Point(1105, 27);
            this.btnRastgele.Name = "btnRastgele";
            this.btnRastgele.Size = new System.Drawing.Size(189, 40);
            this.btnRastgele.TabIndex = 13;
            this.btnRastgele.Text = "🎲 Ne İzlesem?";
            this.btnRastgele.UseVisualStyleBackColor = false;
            this.btnRastgele.Click += new System.EventHandler(this.btnRastgele_Click);
            // 
            // btnOner
            // 
            this.btnOner.BackColor = System.Drawing.Color.Gold;
            this.btnOner.Location = new System.Drawing.Point(892, 28);
            this.btnOner.Name = "btnOner";
            this.btnOner.Size = new System.Drawing.Size(191, 37);
            this.btnOner.TabIndex = 12;
            this.btnOner.Text = "✨ Bana Film Öner";
            this.btnOner.UseVisualStyleBackColor = false;
            this.btnOner.Click += new System.EventHandler(this.btnOner_Click);
            // 
            // cmbSirala
            // 
            this.cmbSirala.FormattingEnabled = true;
            this.cmbSirala.Items.AddRange(new object[] {
            "Varsayılan (Puana Göre)",
            "En Yeniler (Yıla Göre)",
            "En Eskiler",
            "İsim (A-Z)",
            "İsim (Z-A)",
            "En Çok Yorumlananlar"});
            this.cmbSirala.Location = new System.Drawing.Point(508, 40);
            this.cmbSirala.Name = "cmbSirala";
            this.cmbSirala.Size = new System.Drawing.Size(152, 24);
            this.cmbSirala.TabIndex = 11;
            // 
            // btnListem
            // 
            this.btnListem.Location = new System.Drawing.Point(1332, 29);
            this.btnListem.Name = "btnListem";
            this.btnListem.Size = new System.Drawing.Size(142, 36);
            this.btnListem.TabIndex = 10;
            this.btnListem.Text = "İzleme Listem";
            this.btnListem.UseVisualStyleBackColor = true;
            this.btnListem.Click += new System.EventHandler(this.btnListem_Click);
            // 
            // btnWatchlist
            // 
            this.btnWatchlist.Location = new System.Drawing.Point(1494, 28);
            this.btnWatchlist.Name = "btnWatchlist";
            this.btnWatchlist.Size = new System.Drawing.Size(183, 37);
            this.btnWatchlist.TabIndex = 9;
            this.btnWatchlist.Text = "İzleme Listeme Ekle";
            this.btnWatchlist.UseVisualStyleBackColor = true;
            this.btnWatchlist.Click += new System.EventHandler(this.btnWatchlist_Click);
            // 
            // btnFilterGenre
            // 
            this.btnFilterGenre.Location = new System.Drawing.Point(677, 36);
            this.btnFilterGenre.Name = "btnFilterGenre";
            this.btnFilterGenre.Size = new System.Drawing.Size(75, 26);
            this.btnFilterGenre.TabIndex = 8;
            this.btnFilterGenre.Text = "Filtrele";
            this.btnFilterGenre.UseVisualStyleBackColor = true;
            // 
            // cmbFilterGenre
            // 
            this.cmbFilterGenre.FormattingEnabled = true;
            this.cmbFilterGenre.Location = new System.Drawing.Point(357, 38);
            this.cmbFilterGenre.Name = "cmbFilterGenre";
            this.cmbFilterGenre.Size = new System.Drawing.Size(134, 24);
            this.cmbFilterGenre.TabIndex = 7;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.BackColor = System.Drawing.Color.DarkGray;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10.12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblUser.ForeColor = System.Drawing.Color.Gold;
            this.lblUser.Location = new System.Drawing.Point(226, 6);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(59, 23);
            this.lblUser.TabIndex = 5;
            this.lblUser.Text = "label1";
            this.lblUser.Click += new System.EventHandler(this.lblUser_Click);
            // 
            // btnAddMovie
            // 
            this.btnAddMovie.Location = new System.Drawing.Point(768, 35);
            this.btnAddMovie.Name = "btnAddMovie";
            this.btnAddMovie.Size = new System.Drawing.Size(105, 27);
            this.btnAddMovie.TabIndex = 3;
            this.btnAddMovie.Text = "Film Ekle";
            this.btnAddMovie.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(276, 39);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 26);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Yenile";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(195, 38);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 26);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Ara";
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(9, 39);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(166, 22);
            this.txtSearch.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dosyaToolStripMenuItem,
            this.hesapToolStripMenuItem,
            this.yonetimToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1793, 28);
            this.menuStrip1.TabIndex = 14;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // dosyaToolStripMenuItem
            // 
            this.dosyaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.listemiExcelOlarakİndirToolStripMenuItem,
            this.çıkışYapToolStripMenuItem});
            this.dosyaToolStripMenuItem.Name = "dosyaToolStripMenuItem";
            this.dosyaToolStripMenuItem.Size = new System.Drawing.Size(64, 24);
            this.dosyaToolStripMenuItem.Text = "Dosya";
            // 
            // listemiExcelOlarakİndirToolStripMenuItem
            // 
            this.listemiExcelOlarakİndirToolStripMenuItem.Name = "listemiExcelOlarakİndirToolStripMenuItem";
            this.listemiExcelOlarakİndirToolStripMenuItem.Size = new System.Drawing.Size(283, 26);
            this.listemiExcelOlarakİndirToolStripMenuItem.Text = "📥 Listemi Excel Olarak İndir";
            this.listemiExcelOlarakİndirToolStripMenuItem.Click += new System.EventHandler(this.listemiExcelOlarakİndirToolStripMenuItem_Click);
            // 
            // çıkışYapToolStripMenuItem
            // 
            this.çıkışYapToolStripMenuItem.Name = "çıkışYapToolStripMenuItem";
            this.çıkışYapToolStripMenuItem.Size = new System.Drawing.Size(283, 26);
            this.çıkışYapToolStripMenuItem.Text = "🚪 Çıkış Yap";
            this.çıkışYapToolStripMenuItem.Click += new System.EventHandler(this.çıkışYapToolStripMenuItem_Click);
            // 
            // hesapToolStripMenuItem
            // 
            this.hesapToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.profilAyarlarımToolStripMenuItem});
            this.hesapToolStripMenuItem.Name = "hesapToolStripMenuItem";
            this.hesapToolStripMenuItem.Size = new System.Drawing.Size(65, 24);
            this.hesapToolStripMenuItem.Text = "Hesap";
            // 
            // profilAyarlarımToolStripMenuItem
            // 
            this.profilAyarlarımToolStripMenuItem.Name = "profilAyarlarımToolStripMenuItem";
            this.profilAyarlarımToolStripMenuItem.Size = new System.Drawing.Size(220, 26);
            this.profilAyarlarımToolStripMenuItem.Text = "👤 Profil Ayarlarım";
            this.profilAyarlarımToolStripMenuItem.Click += new System.EventHandler(this.profilAyarlarımToolStripMenuItem_Click);
            // 
            // yonetimToolStripMenuItem
            // 
            this.yonetimToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.yöneticiPaneliToolStripMenuItem});
            this.yonetimToolStripMenuItem.Name = "yonetimToolStripMenuItem";
            this.yonetimToolStripMenuItem.Size = new System.Drawing.Size(77, 24);
            this.yonetimToolStripMenuItem.Text = "Yönetim";
            // 
            // yöneticiPaneliToolStripMenuItem
            // 
            this.yöneticiPaneliToolStripMenuItem.Name = "yöneticiPaneliToolStripMenuItem";
            this.yöneticiPaneliToolStripMenuItem.Size = new System.Drawing.Size(212, 26);
            this.yöneticiPaneliToolStripMenuItem.Text = "🛠️ Yönetici Paneli";
            this.yöneticiPaneliToolStripMenuItem.Click += new System.EventHandler(this.yöneticiPaneliToolStripMenuItem_Click);
            // 
            // dgvMovies
            // 
            this.dgvMovies.ColumnHeadersHeight = 32;
            this.dgvMovies.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvMovies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMovies.Location = new System.Drawing.Point(3, 73);
            this.dgvMovies.Name = "dgvMovies";
            this.dgvMovies.RowHeadersVisible = false;
            this.dgvMovies.RowHeadersWidth = 51;
            this.dgvMovies.RowTemplate.Height = 24;
            this.dgvMovies.Size = new System.Drawing.Size(1793, 697);
            this.dgvMovies.TabIndex = 3;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.listemeEkleDüzenleToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(254, 28);
            // 
            // listemeEkleDüzenleToolStripMenuItem
            // 
            this.listemeEkleDüzenleToolStripMenuItem.Name = "listemeEkleDüzenleToolStripMenuItem";
            this.listemeEkleDüzenleToolStripMenuItem.Size = new System.Drawing.Size(253, 24);
            this.listemeEkleDüzenleToolStripMenuItem.Text = "📝 Listeme Ekle / Düzenle";
            this.listemeEkleDüzenleToolStripMenuItem.Click += new System.EventHandler(this.listemeEkleDüzenleToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1799, 773);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.pTop.ResumeLayout(false);
            this.pTop.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovies)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel pTop;
        private System.Windows.Forms.Button btnFilterGenre;
        private System.Windows.Forms.ComboBox cmbFilterGenre;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnAddMovie;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgvMovies;
        private System.Windows.Forms.Button btnWatchlist;
        private System.Windows.Forms.Button btnListem;
        private System.Windows.Forms.ComboBox cmbSirala;
        private System.Windows.Forms.Button btnOner;
        private System.Windows.Forms.Button btnRastgele;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem dosyaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listemiExcelOlarakİndirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem çıkışYapToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hesapToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem profilAyarlarımToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yonetimToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yöneticiPaneliToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem listemeEkleDüzenleToolStripMenuItem;
    }
}

