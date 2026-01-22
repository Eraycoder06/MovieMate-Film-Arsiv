using System.Drawing;
using System.Windows.Forms;

namespace MovieMate1
{
    public static class Temalar
    {
        // Bu metodu çağırdığın her form anında Dark Mode olur!
        public static void Uygula(Form form)
        {
            // 1. FORM RENGİ
            form.BackColor = Color.FromArgb(20, 20, 20); // Koyu Antrasit
            form.ForeColor = Color.White;

            // 2. KONTROLLERİ TARA VE BOY
            Renklendir(form.Controls);
        }

        private static void Renklendir(Control.ControlCollection controls)
        {
            foreach (Control item in controls)
            {
                // BUTONLAR (Kırmızı - Netflix Tarzı)
                if (item is Button btn)
                {
                    btn.BackColor = Color.FromArgb(229, 9, 20);
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Cursor = Cursors.Hand;
                    btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    btn.UseVisualStyleBackColor = false; // Beyaz kutu sorununu çözer
                }
                // KUTULAR (TextBox, ComboBox)
                else if (item is TextBox || item is ComboBox || item is NumericUpDown)
                {
                    item.BackColor = Color.FromArgb(50, 50, 50);
                    item.ForeColor = Color.White;
                }
                // LİSTELER (Her türlü DataGridView'i bulur ve boyar)
                else if (item is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.FromArgb(20, 20, 20);
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.GridColor = Color.FromArgb(40, 40, 40);
                    dgv.EnableHeadersVisualStyles = false;

                    // Başlık
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(229, 9, 20);
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6);
                    dgv.ColumnHeadersHeight = 45;

                    // Satırlar
                    dgv.DefaultCellStyle.BackColor = Color.FromArgb(25, 25, 25);
                    dgv.DefaultCellStyle.ForeColor = Color.WhiteSmoke;
                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(60, 60, 60);
                    dgv.DefaultCellStyle.SelectionForeColor = Color.White;
                    dgv.RowHeadersVisible = false;
                }
                // PANELLER (İçindekileri de boyaması için Recursive çağıralım)
                else if (item is Panel || item is GroupBox)
                {
                    item.BackColor = Color.Transparent; // Arka planı formdan alsın
                    item.ForeColor = Color.White;
                    Renklendir(item.Controls); // Panelin içindeki butonları da bul!
                }
                // YAZILAR
                else if (item is Label)
                {
                    item.ForeColor = Color.LightGray;
                }
            }
        }
    }
}