namespace MovieMate1
{
    partial class OneriForm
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
            this.lblNeden = new System.Windows.Forms.Label();
            this.dgvOneriler = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOneriler)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNeden
            // 
            this.lblNeden.AutoSize = true;
            this.lblNeden.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblNeden.Location = new System.Drawing.Point(59, 24);
            this.lblNeden.Name = "lblNeden";
            this.lblNeden.Size = new System.Drawing.Size(79, 29);
            this.lblNeden.TabIndex = 0;
            this.lblNeden.Text = "label1";
            // 
            // dgvOneriler
            // 
            this.dgvOneriler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOneriler.Location = new System.Drawing.Point(64, 106);
            this.dgvOneriler.Name = "dgvOneriler";
            this.dgvOneriler.RowHeadersWidth = 51;
            this.dgvOneriler.RowTemplate.Height = 24;
            this.dgvOneriler.Size = new System.Drawing.Size(627, 317);
            this.dgvOneriler.TabIndex = 1;
            // 
            // OneriForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvOneriler);
            this.Controls.Add(this.lblNeden);
            this.Name = "OneriForm";
            this.Text = "OneriForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvOneriler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNeden;
        private System.Windows.Forms.DataGridView dgvOneriler;
    }
}