namespace MovieMate1
{
    partial class Form_IzlemeListesi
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
            this.dgvListem = new System.Windows.Forms.DataGridView();
            this.btnCikar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListem)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvListem
            // 
            this.dgvListem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListem.Location = new System.Drawing.Point(57, 33);
            this.dgvListem.Name = "dgvListem";
            this.dgvListem.RowHeadersWidth = 51;
            this.dgvListem.RowTemplate.Height = 24;
            this.dgvListem.Size = new System.Drawing.Size(516, 334);
            this.dgvListem.TabIndex = 0;
            // 
            // btnCikar
            // 
            this.btnCikar.Location = new System.Drawing.Point(653, 335);
            this.btnCikar.Name = "btnCikar";
            this.btnCikar.Size = new System.Drawing.Size(75, 23);
            this.btnCikar.TabIndex = 1;
            this.btnCikar.Text = "Çıkar";
            this.btnCikar.UseVisualStyleBackColor = true;
            this.btnCikar.Click += new System.EventHandler(this.btnCikar_Click);
            // 
            // Form_IzlemeListesi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCikar);
            this.Controls.Add(this.dgvListem);
            this.Name = "Form_IzlemeListesi";
            this.Text = "Form_IzlemeListesi";
            ((System.ComponentModel.ISupportInitialize)(this.dgvListem)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvListem;
        private System.Windows.Forms.Button btnCikar;
    }
}