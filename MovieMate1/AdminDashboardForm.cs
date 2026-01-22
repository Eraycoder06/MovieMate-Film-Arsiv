using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace MovieMate1
{
    public partial class AdminDashboardForm : Form
    {
        /* HOCAM DİKKAT: 
    Projeyi kendi bilgisayarınızda çalıştırmak için lütfen aşağıdaki "Data Source" kısmını 
    kendi SQL Server sunucu adınızla değiştiriniz.
    Örnek: Data Source=.;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True
*/

        // Mevcut Bağlantı Adresi:
        SqlConnection baglanti = new SqlConnection(@"Data Source=ERAY\SQLEXPRESS;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True");
        public AdminDashboardForm()
        {
            InitializeComponent();

            // 1. Koyu Temayı Uygula
            Temalar.Uygula(this);

            
            RenkliKutularYap();

            // 3. Verileri Çek
            IstatistikleriGetir();
            GrafigiCiz();

            // Buton Olayı
            if (btnOpenManagement != null) btnOpenManagement.Click += BtnOpenManagement_Click;
        }

        private void RenkliKutularYap()
        {
            
            foreach (Control item in this.Controls)
            {
                if (item is Panel p)
                {
                    
                    if (p.Name.Contains("1")) p.BackColor = Color.FromArgb(0, 122, 204); // Mavi
                    else if (p.Name.Contains("2")) p.BackColor = Color.FromArgb(229, 9, 20); // Netflix Kırmızısı
                    else if (p.Name.Contains("3")) p.BackColor = Color.FromArgb(34, 139, 34); // Yeşil

                    // İçindeki yazıları beyaz yap
                    foreach (Control lbl in p.Controls) lbl.ForeColor = Color.White;
                }
            }
        }

        private void IstatistikleriGetir()
        {
            try
            {
                baglanti.Open();

                // İstatistik 1: Toplam Film
                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Tbl_Filmler", baglanti);
                // lblStat1 senin koyduğun label'ın adı olmalı
                if (this.Controls.Find("lblStat1", true).Length > 0)
                    this.Controls.Find("lblStat1", true)[0].Text = cmd1.ExecuteScalar().ToString();

                // İstatistik 2: En Yüksek Puanlı Film
                SqlCommand cmd2 = new SqlCommand("SELECT TOP 1 FilmAdi FROM Tbl_Filmler ORDER BY IMDBPuan DESC", baglanti);
                object enIyi = cmd2.ExecuteScalar();
                if (this.Controls.Find("lblStat2", true).Length > 0)
                    this.Controls.Find("lblStat2", true)[0].Text = enIyi != null ? enIyi.ToString() : "-";

                // İstatistik 3: Toplam Yorum
                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Tbl_Puanlar", baglanti);
                if (this.Controls.Find("lblStat3", true).Length > 0)
                    this.Controls.Find("lblStat3", true)[0].Text = cmd3.ExecuteScalar().ToString();

                baglanti.Close();
            }
            catch { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

        
        private void GrafigiCiz()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                // Türlere göre film sayısını çeken sorgu
                string sorgu = @"
                    SELECT T.TurAdi, COUNT(FT.FilmID) 
                    FROM Tbl_FilmTurleri FT
                    JOIN Tbl_Turler T ON FT.TurID = T.TurID
                    GROUP BY T.TurAdi";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                SqlDataReader dr = komut.ExecuteReader();

                
                if (this.Controls.Find("chartTurler", true).Length > 0)
                {
                    Chart grafik = (Chart)this.Controls.Find("chartTurler", true)[0];

                    grafik.Series[0].Points.Clear();
                    grafik.Series[0].ChartType = SeriesChartType.Doughnut; // Simit grafik
                    grafik.Series[0].IsValueShownAsLabel = true;

                    while (dr.Read())
                    {
                        grafik.Series[0].Points.AddXY(dr[0].ToString(), dr[1]);
                    }
                }
                dr.Close();
                baglanti.Close();
            }
            catch (Exception ex)
            {
                // Hata olursa bağlantıyı kapat
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
                MessageBox.Show("Grafik Hatası: " + ex.Message);
            }
        }



        private void BtnOpenManagement_Click(object sender, EventArgs e)
        {
            // Eski Admin Formunu Buradan Açıyoruz
            this.Hide(); // Dashboard'u gizle
            using (var frm = new AdminForm())
            {
                frm.ShowDialog(); // Yönetim panelini aç
            }
            this.Show(); // Kapatınca tekrar Dashboard'u göster (İstatistikler güncellensin diye tekrar yükle)
            IstatistikleriGetir();
        }


    }
}