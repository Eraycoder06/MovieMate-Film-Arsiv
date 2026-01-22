using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;

namespace MovieMate1
{
    public partial class OneriForm : Form
    {
        /* HOCAM DİKKAT: 
    Projeyi kendi bilgisayarınızda çalıştırmak için lütfen aşağıdaki "Data Source" kısmını 
    kendi SQL Server sunucu adınızla değiştiriniz.
    Örnek: Data Source=.;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True
*/

        // Mevcut Bağlantı Adresi:
        SqlConnection baglanti = new SqlConnection(@"Data Source=ERAY\SQLEXPRESS;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True");
        private int _userId;

        public OneriForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            TasarimAyarla();
            OneriMotorunuCalistir();
        }

        void OneriMotorunuCalistir()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                
                string analizSorgusu = @"
                    SELECT TOP 1 T.TurID, T.TurAdi, COUNT(*) as Sayi
                    FROM Tbl_FilmTurleri FT
                    LEFT JOIN Tbl_IzlemeListesi L ON FT.FilmID = L.FilmID
                    LEFT JOIN Tbl_Puanlar P ON FT.FilmID = P.FilmID
                    JOIN Tbl_Turler T ON FT.TurID = T.TurID
                    WHERE L.KullaniciID = @u OR P.KullaniciID = @u
                    GROUP BY T.TurID, T.TurAdi
                    ORDER BY Sayi DESC";

                SqlCommand komutAnaliz = new SqlCommand(analizSorgusu, baglanti);
                komutAnaliz.Parameters.AddWithValue("@u", _userId);

                SqlDataReader dr = komutAnaliz.ExecuteReader();

                int favoriTurID = 0;
                string favoriTurAdi = "";

                if (dr.Read())
                {
                    favoriTurID = Convert.ToInt32(dr["TurID"]);
                    favoriTurAdi = dr["TurAdi"].ToString();
                }
                dr.Close();

                // 2. ADIM: O TÜRDE İZLEMEDİĞİ EN İYİ FİLMLERİ GETİR (ÖNERİ)
                string oneriSorgusu = "";

                if (favoriTurID > 0)
                {
                    // Kullanıcının geçmişi varsa: O türde, izlemediği, yüksek puanlı 5 film
                    lblNeden.Text = $"🤖 Algoritmamız {favoriTurAdi} türünü sevdiğinizi tespit etti!\nİşte size özel seçkilerimiz:";

                    oneriSorgusu = @"
                        SELECT TOP 5 F.FilmAdi, F.IMDBPuan, Y.AdSoyad AS Yonetmen
                        FROM Tbl_Filmler F
                        JOIN Tbl_FilmTurleri FT ON F.FilmID = FT.FilmID
                        JOIN Tbl_Yonetmenler Y ON F.YonetmenID = Y.YonetmenID
                        WHERE FT.TurID = @turID
                        AND F.FilmID NOT IN (SELECT FilmID FROM Tbl_IzlemeListesi WHERE KullaniciID = @u)
                        AND F.FilmID NOT IN (SELECT FilmID FROM Tbl_Puanlar WHERE KullaniciID = @u)
                        ORDER BY F.IMDBPuan DESC";
                }
                else
                {
                    // Kullanıcı yeni ise (Hiç verisi yoksa): Genel en iyi 5 film
                    lblNeden.Text = "Henüz sizi yeterince tanıyamadık.\nAma herkesin bayıldığı bu şaheserlere göz atmalısınız:";

                    oneriSorgusu = @"
                        SELECT TOP 5 F.FilmAdi, F.IMDBPuan, Y.AdSoyad AS Yonetmen
                        FROM Tbl_Filmler F
                        JOIN Tbl_Yonetmenler Y ON F.YonetmenID = Y.YonetmenID
                        ORDER BY F.IMDBPuan DESC";
                }

                SqlDataAdapter da = new SqlDataAdapter(oneriSorgusu, baglanti);
                if (favoriTurID > 0) da.SelectCommand.Parameters.AddWithValue("@turID", favoriTurID);
                da.SelectCommand.Parameters.AddWithValue("@u", _userId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvOneriler.DataSource = dt;

                if (dt.Rows.Count == 0 && favoriTurID > 0)
                {
                    lblNeden.Text += "\n(Vay canına! Bu türdeki en iyi filmlerin hepsini zaten izlemişsiniz.)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yapay Zeka Hatası: " + ex.Message);
            }
            finally { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

        void TasarimAyarla()
        {
            this.Text = "Sizin İçin Önerilenler ✨";
            this.Size = new Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 20, 30); 

            lblNeden.ForeColor = Color.Gold;
            lblNeden.Font = new Font("Segoe UI", 11, FontStyle.Italic);
            lblNeden.AutoSize = false;
            lblNeden.Size = new Size(550, 60);
            lblNeden.TextAlign = ContentAlignment.MiddleCenter;

            dgvOneriler.BackgroundColor = Color.FromArgb(25, 20, 30);
            dgvOneriler.BorderStyle = BorderStyle.None;
            dgvOneriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOneriler.RowHeadersVisible = false;
            dgvOneriler.ReadOnly = true;
            dgvOneriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvOneriler.EnableHeadersVisualStyles = false;
            dgvOneriler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 40, 60);
            dgvOneriler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvOneriler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvOneriler.ColumnHeadersHeight = 35;

            dgvOneriler.DefaultCellStyle.BackColor = Color.FromArgb(35, 30, 40);
            dgvOneriler.DefaultCellStyle.ForeColor = Color.WhiteSmoke;
            dgvOneriler.DefaultCellStyle.SelectionBackColor = Color.Gold;
            dgvOneriler.DefaultCellStyle.SelectionForeColor = Color.Black;
        }
    }
}