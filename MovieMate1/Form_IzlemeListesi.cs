using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing; // Renkler için gerekli

namespace MovieMate1
{
    public partial class Form_IzlemeListesi : Form
    {
        // Bağlantı adresi
        /* HOCAM DİKKAT: 
    Projeyi kendi bilgisayarınızda çalıştırmak için lütfen aşağıdaki "Data Source" kısmını 
    kendi SQL Server sunucu adınızla değiştiriniz.
    Örnek: Data Source=.;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True
*/

        // Mevcut Bağlantı Adresi:
        SqlConnection baglanti = new SqlConnection(@"Data Source=ERAY\SQLEXPRESS;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True");
        private int _userId;

        
        public Form_IzlemeListesi(int userId)
        {
            InitializeComponent();
            _userId = userId;

            
            TasarimAyarla();
            ListemiGetir();
        }

        
        private void Form_IzlemeListesi_Load(object sender, EventArgs e) { }

        void ListemiGetir()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                
                string sorgu = @"
                    SELECT 
                        L.ListeID, 
                        F.FilmAdi AS [Film], 
                        Y.AdSoyad AS [Yönetmen], 
                        F.IMDBPuan AS [Puan],
                        L.EklenmeTarihi AS [Tarih]
                    FROM Tbl_IzlemeListesi L
                    INNER JOIN Tbl_Filmler F ON L.FilmID = F.FilmID
                    INNER JOIN Tbl_Yonetmenler Y ON F.YonetmenID = Y.YonetmenID
                    WHERE L.KullaniciID = @k1
                    ORDER BY L.EklenmeTarihi DESC";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                da.SelectCommand.Parameters.AddWithValue("@k1", _userId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvListem.DataSource = dt;

                
                if (dgvListem.Columns["ListeID"] != null)
                    dgvListem.Columns["ListeID"].Visible = false;

                
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Listeniz şu an boş görünüyor. Ana sayfadan film eklediniz mi?", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri Çekme Hatası: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        void TasarimAyarla()
        {
            // Form Rengi
            this.BackColor = Color.FromArgb(20, 20, 20);
            this.StartPosition = FormStartPosition.CenterScreen; // Ekranın ortasında açılsın
            this.Text = "İzleme Listem 🍿";

            // Grid Ayarları (Netflix Teması)
            dgvListem.BackgroundColor = Color.FromArgb(20, 20, 20);
            dgvListem.BorderStyle = BorderStyle.None;
            dgvListem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvListem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvListem.RowHeadersVisible = false;
            dgvListem.AllowUserToAddRows = false; // Boş satırı kaldırır
            dgvListem.ReadOnly = true;

            // Başlık Stili
            dgvListem.EnableHeadersVisualStyles = false;
            dgvListem.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvListem.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(229, 9, 20); // Kırmızı
            dgvListem.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvListem.ColumnHeadersHeight = 40;

            // Satır Stili
            dgvListem.DefaultCellStyle.BackColor = Color.FromArgb(25, 25, 25);
            dgvListem.DefaultCellStyle.ForeColor = Color.White;
            dgvListem.DefaultCellStyle.SelectionBackColor = Color.FromArgb(60, 60, 60);
            dgvListem.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        private void btnCikar_Click(object sender, EventArgs e)
        {
            if (dgvListem.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden çıkarılacak filmi seçin.");
                return;
            }

            if (MessageBox.Show("Bu filmi listenizden kaldırmak istiyor musunuz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int listeID = Convert.ToInt32(dgvListem.CurrentRow.Cells["ListeID"].Value);

                    if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                    SqlCommand komutSil = new SqlCommand("DELETE FROM Tbl_IzlemeListesi WHERE ListeID=@id", baglanti);
                    komutSil.Parameters.AddWithValue("@id", listeID);
                    komutSil.ExecuteNonQuery();

                    MessageBox.Show("Film listenizden çıkarıldı.");
                    ListemiGetir(); // Listeyi yenile
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme Hatası: " + ex.Message);
                }
                finally
                {
                    if (baglanti.State == ConnectionState.Open) baglanti.Close();
                }
            }
        }
    }
}