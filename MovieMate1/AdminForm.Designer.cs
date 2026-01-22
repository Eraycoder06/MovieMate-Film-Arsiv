namespace MovieMate1
{
    partial class AdminForm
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
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.txtSummary = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvAdminMovies = new System.Windows.Forms.DataGridView();
            this.pTop = new System.Windows.Forms.Panel();
            this.cmbYonetmen = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtGenreName = new System.Windows.Forms.TextBox();
            this.btnGenreAdd = new System.Windows.Forms.Button();
            this.btnGenreDelete = new System.Windows.Forms.Button();
            this.lstGenres = new System.Windows.Forms.ListBox();
            this.cmbGenres = new System.Windows.Forms.ComboBox();
            this.btnAssignGenre = new System.Windows.Forms.Button();
            this.btnRemoveGenre = new System.Windows.Forms.Button();
            this.lstMovieGenres = new System.Windows.Forms.ListBox();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminMovies)).BeginInit();
            this.pTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(136, 25);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(100, 22);
            this.txtTitle.TabIndex = 0;
            // 
            // txtYear
            // 
            this.txtYear.Location = new System.Drawing.Point(136, 74);
            this.txtYear.Name = "txtYear";
            this.txtYear.Size = new System.Drawing.Size(100, 22);
            this.txtYear.TabIndex = 1;
            // 
            // txtSummary
            // 
            this.txtSummary.Location = new System.Drawing.Point(579, 45);
            this.txtSummary.Multiline = true;
            this.txtSummary.Name = "txtSummary";
            this.txtSummary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSummary.Size = new System.Drawing.Size(200, 150);
            this.txtSummary.TabIndex = 3;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(27, 244);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 30);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "Ekle";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(108, 240);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(121, 38);
            this.btnUpdate.TabIndex = 5;
            this.btnUpdate.Text = "Güncelle";
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(235, 247);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(91, 30);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Sil";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(332, 245);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(109, 31);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Temizle";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // dgvAdminMovies
            // 
            this.dgvAdminMovies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdminMovies.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvAdminMovies.Location = new System.Drawing.Point(0, 451);
            this.dgvAdminMovies.Name = "dgvAdminMovies";
            this.dgvAdminMovies.RowHeadersWidth = 51;
            this.dgvAdminMovies.RowTemplate.Height = 24;
            this.dgvAdminMovies.Size = new System.Drawing.Size(1296, 250);
            this.dgvAdminMovies.TabIndex = 8;
            // 
            // pTop
            // 
            this.pTop.Controls.Add(this.cmbYonetmen);
            this.pTop.Controls.Add(this.txtSummary);
            this.pTop.Controls.Add(this.label4);
            this.pTop.Controls.Add(this.label3);
            this.pTop.Controls.Add(this.label2);
            this.pTop.Controls.Add(this.label1);
            this.pTop.Controls.Add(this.txtTitle);
            this.pTop.Controls.Add(this.txtYear);
            this.pTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pTop.Location = new System.Drawing.Point(0, 0);
            this.pTop.Name = "pTop";
            this.pTop.Size = new System.Drawing.Size(1296, 218);
            this.pTop.TabIndex = 9;
            // 
            // cmbYonetmen
            // 
            this.cmbYonetmen.FormattingEnabled = true;
            this.cmbYonetmen.Location = new System.Drawing.Point(136, 121);
            this.cmbYonetmen.Name = "cmbYonetmen";
            this.cmbYonetmen.Size = new System.Drawing.Size(121, 24);
            this.cmbYonetmen.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(451, 54);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 16);
            this.label4.TabIndex = 7;
            this.label4.Text = "Özet";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(43, 129);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Yönetmen";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(42, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(22, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "Yıl";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(32, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Film";
            // 
            // txtGenreName
            // 
            this.txtGenreName.Location = new System.Drawing.Point(447, 248);
            this.txtGenreName.Name = "txtGenreName";
            this.txtGenreName.Size = new System.Drawing.Size(100, 22);
            this.txtGenreName.TabIndex = 10;
            // 
            // btnGenreAdd
            // 
            this.btnGenreAdd.Location = new System.Drawing.Point(553, 245);
            this.btnGenreAdd.Name = "btnGenreAdd";
            this.btnGenreAdd.Size = new System.Drawing.Size(92, 31);
            this.btnGenreAdd.TabIndex = 11;
            this.btnGenreAdd.Text = "Tür Ekle";
            this.btnGenreAdd.UseVisualStyleBackColor = true;
            // 
            // btnGenreDelete
            // 
            this.btnGenreDelete.Location = new System.Drawing.Point(651, 246);
            this.btnGenreDelete.Name = "btnGenreDelete";
            this.btnGenreDelete.Size = new System.Drawing.Size(92, 32);
            this.btnGenreDelete.TabIndex = 12;
            this.btnGenreDelete.Text = "Tür Sil";
            this.btnGenreDelete.UseVisualStyleBackColor = true;
            // 
            // lstGenres
            // 
            this.lstGenres.FormattingEnabled = true;
            this.lstGenres.ItemHeight = 16;
            this.lstGenres.Location = new System.Drawing.Point(768, 246);
            this.lstGenres.Name = "lstGenres";
            this.lstGenres.Size = new System.Drawing.Size(120, 84);
            this.lstGenres.TabIndex = 13;
            // 
            // cmbGenres
            // 
            this.cmbGenres.FormattingEnabled = true;
            this.cmbGenres.Location = new System.Drawing.Point(970, 246);
            this.cmbGenres.Name = "cmbGenres";
            this.cmbGenres.Size = new System.Drawing.Size(121, 24);
            this.cmbGenres.TabIndex = 14;
            // 
            // btnAssignGenre
            // 
            this.btnAssignGenre.Location = new System.Drawing.Point(919, 282);
            this.btnAssignGenre.Name = "btnAssignGenre";
            this.btnAssignGenre.Size = new System.Drawing.Size(120, 39);
            this.btnAssignGenre.TabIndex = 15;
            this.btnAssignGenre.Text = "Filme Ekle";
            this.btnAssignGenre.UseVisualStyleBackColor = true;
            // 
            // btnRemoveGenre
            // 
            this.btnRemoveGenre.Location = new System.Drawing.Point(1045, 282);
            this.btnRemoveGenre.Name = "btnRemoveGenre";
            this.btnRemoveGenre.Size = new System.Drawing.Size(177, 39);
            this.btnRemoveGenre.TabIndex = 16;
            this.btnRemoveGenre.Text = "Filmden Kaldır";
            this.btnRemoveGenre.UseVisualStyleBackColor = true;
            // 
            // lstMovieGenres
            // 
            this.lstMovieGenres.FormattingEnabled = true;
            this.lstMovieGenres.ItemHeight = 16;
            this.lstMovieGenres.Location = new System.Drawing.Point(919, 327);
            this.lstMovieGenres.Name = "lstMovieGenres";
            this.lstMovieGenres.Size = new System.Drawing.Size(250, 116);
            this.lstMovieGenres.TabIndex = 17;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(967, 221);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 16);
            this.label5.TabIndex = 18;
            this.label5.Text = "Tüm Türler";
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1296, 701);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lstMovieGenres);
            this.Controls.Add(this.btnRemoveGenre);
            this.Controls.Add(this.btnAssignGenre);
            this.Controls.Add(this.cmbGenres);
            this.Controls.Add(this.lstGenres);
            this.Controls.Add(this.btnGenreDelete);
            this.Controls.Add(this.btnGenreAdd);
            this.Controls.Add(this.txtGenreName);
            this.Controls.Add(this.pTop);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvAdminMovies);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AdminForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminMovies)).EndInit();
            this.pTop.ResumeLayout(false);
            this.pTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.TextBox txtSummary;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvAdminMovies;
        private System.Windows.Forms.Panel pTop;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtGenreName;
        private System.Windows.Forms.Button btnGenreAdd;
        private System.Windows.Forms.Button btnGenreDelete;
        private System.Windows.Forms.ListBox lstGenres;
        private System.Windows.Forms.ComboBox cmbGenres;
        private System.Windows.Forms.Button btnAssignGenre;
        private System.Windows.Forms.Button btnRemoveGenre;
        private System.Windows.Forms.ListBox lstMovieGenres;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbYonetmen;
    }
}