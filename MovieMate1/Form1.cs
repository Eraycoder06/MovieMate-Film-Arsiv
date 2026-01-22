using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.IO; 
using System.Text;

namespace MovieMate1
{
    public partial class Form1 : Form
    {
        private readonly int _userId;

        // BAĞLANTI ADRESİ
        /* HOCAM DİKKAT: 
    Projeyi kendi bilgisayarınızda çalıştırmak için lütfen aşağıdaki "Data Source" kısmını 
    kendi SQL Server sunucu adınızla değiştiriniz.
    Örnek: Data Source=.;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True
*/

        // Mevcut Bağlantı Adresi:
        SqlConnection baglanti = new SqlConnection(@"Data Source=ERAY\SQLEXPRESS;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True");

        public Form1(int userId)
        {
            InitializeComponent();
            _userId = userId;

            TasarimiGuzellestir();

            btnOner.BackColor = Color.Gold;
            btnOner.ForeColor = Color.Black;
            btnRastgele.BackColor = Color.BlueViolet;
            btnRastgele.ForeColor = Color.White;

            // Tasarım ve Grid Ayarları
            
            SetupMoviesGrid();
            LoadCurrentUser();
            LoadGenreFilter();
            YetkiKontrolu();

            
            // Sıralama kutusunun içini dolduruyoruz
            cmbSirala.Items.Clear();
            cmbSirala.Items.Add("Varsayılan (Puana Göre)");
            cmbSirala.Items.Add("En Yeniler");
            cmbSirala.Items.Add("En Eskiler");
            cmbSirala.Items.Add("İsim (A-Z)");
            cmbSirala.Items.Add("İsim (Z-A)");
            cmbSirala.Items.Add("Popüler (Yorum Sayısı)");

            cmbSirala.SelectedIndex = 0; // İlk açılışta "Varsayılan" seçili olsun

            // Sıralama değişince listeyi yenilemesi için bu kodu ekliyoruz:
            cmbSirala.SelectedIndexChanged += (s, e) => ApplyFilters();
            // ----------------------------------

            // İlk yükleme
            ApplyFilters();

            // Diğer Olay Bağlantıları 
            btnSearch.Click += btnSearch_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnAddMovie.Click += btnAddMovie_Click;
            dgvMovies.CellDoubleClick += dgvMovies_CellDoubleClick;
            
            
            btnFilterGenre.Click += btnFilterGenre_Click;
            txtSearch.TextChanged += txtSearch_TextChanged;

            
            
        }

        // --- TASARIM METODU (GÜÇLENDİRİLDİ) ---
        private void TasarimiGuzellestir()
        {
            // 1. ANA FORM RENGİ (Netflix Koyu Tema)
            this.BackColor = Color.FromArgb(20, 20, 20); // Simsiyah değil, çok koyu gri
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 9, FontStyle.Regular);

            // 2. TÜM ARAÇLARI TARAYIP RENKLENDİRME (Panel içindekileri de bulur)
            Renklendir(this.Controls);

            // 3. LİSTE (DATAGRIDVIEW) TASARIMI
            if (dgvMovies != null)
            {
                dgvMovies.BackgroundColor = Color.FromArgb(20, 20, 20);
                dgvMovies.BorderStyle = BorderStyle.None;
                dgvMovies.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                dgvMovies.GridColor = Color.FromArgb(40, 40, 40);

                // Başlık (Header)
                dgvMovies.EnableHeadersVisualStyles = false;
                dgvMovies.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
                dgvMovies.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(229, 9, 20); // Netflix Kırmızısı
                dgvMovies.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                dgvMovies.ColumnHeadersDefaultCellStyle.Padding = new Padding(10);
                dgvMovies.ColumnHeadersHeight = 50;

                // Satırlar
                dgvMovies.DefaultCellStyle.BackColor = Color.FromArgb(25, 25, 25);
                dgvMovies.DefaultCellStyle.ForeColor = Color.WhiteSmoke;
                dgvMovies.DefaultCellStyle.Padding = new Padding(5);
                dgvMovies.DefaultCellStyle.SelectionBackColor = Color.FromArgb(50, 50, 50); // Seçilince hafif gri
                dgvMovies.DefaultCellStyle.SelectionForeColor = Color.White;

                dgvMovies.RowHeadersVisible = false;
                dgvMovies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvMovies.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
        }

        // Yardımcı Metot: İç içe panellerdeki butonları da bulur
        private void Renklendir(Control.ControlCollection controls)
        {
            foreach (Control item in controls)
            {
                if (item is Button btn)
                {
                    btn.BackColor = Color.FromArgb(229, 9, 20); // Kırmızı Buton
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Cursor = Cursors.Hand;
                    btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    btn.UseVisualStyleBackColor = false; 
                }
                else if (item is TextBox || item is ComboBox)
                {
                    item.BackColor = Color.FromArgb(50, 50, 50);
                    item.ForeColor = Color.White;
                }
                else if (item is Label)
                {
                    item.ForeColor = Color.LightGray;
                }
                else if (item is Panel || item is GroupBox)
                {
                    item.BackColor = Color.FromArgb(20, 20, 20); 
                    
                    Renklendir(item.Controls);
                }
            }
        }

        // FİLMLERİ LİSTELEME
        // FİLMLERİ LİSTELEME (GELİŞMİŞ SIRALAMA İLE)
        private void LoadMovies(string searchText = "", int gid = 0)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                // --- 1. SIRALAMA MANTIĞI ---
                string siralamaKodu = "ORDER BY [Puan] DESC, F.FilmAdi ASC"; // Varsayılan

                if (cmbSirala.SelectedIndex == 1) siralamaKodu = "ORDER BY F.VizyonTarihi DESC"; // En Yeniler
                else if (cmbSirala.SelectedIndex == 2) siralamaKodu = "ORDER BY F.VizyonTarihi ASC"; // En Eskiler
                else if (cmbSirala.SelectedIndex == 3) siralamaKodu = "ORDER BY F.FilmAdi ASC"; // A-Z
                else if (cmbSirala.SelectedIndex == 4) siralamaKodu = "ORDER BY F.FilmAdi DESC"; // Z-A
                else if (cmbSirala.SelectedIndex == 5) siralamaKodu = "ORDER BY [Yorum Sayısı] DESC"; // Çok Konuşulanlar

                string sql = @"
                SELECT 
                    F.FilmID,
                    F.FilmAdi AS [Film],
                    YEAR(F.VizyonTarihi) AS [Çıkış Yılı],
                    Y.AdSoyad AS [Yönetmen],
                    ISNULL(
                        (SELECT STRING_AGG(T.TurAdi, ', ') 
                         FROM Tbl_FilmTurleri FT
                         JOIN Tbl_Turler T ON FT.TurID = T.TurID
                         WHERE FT.FilmID = F.FilmID), 'Belirtilmedi') AS [Türler],
                    ISNULL((SELECT AVG(CAST(Puan AS DECIMAL(3,1))) FROM Tbl_Puanlar P WHERE P.FilmID = F.FilmID), 0) AS [Puan],
                    ISNULL((SELECT COUNT(*) FROM Tbl_Puanlar P WHERE P.FilmID = F.FilmID), 0) AS [Yorum Sayısı]
                FROM Tbl_Filmler F
                INNER JOIN Tbl_Yonetmenler Y ON F.YonetmenID = Y.YonetmenID
                WHERE 
                (
                    @q = '' OR
                    F.FilmAdi LIKE @like OR
                    Y.AdSoyad LIKE @like OR
                    CAST(YEAR(F.VizyonTarihi) AS NVARCHAR) LIKE @like
                )
                AND 
                (
                    @gid = 0 OR EXISTS (
                        SELECT 1 FROM Tbl_FilmTurleri FT 
                        WHERE FT.FilmID = F.FilmID AND FT.TurID = @gid
                    )
                )
                " + siralamaKodu; // <-- DİNAMİK SIRALAMA BURAYA EKLENDİ

                SqlDataAdapter da = new SqlDataAdapter(sql, baglanti);
                string aranan = (searchText ?? "").Trim();
                da.SelectCommand.Parameters.AddWithValue("@q", aranan);
                da.SelectCommand.Parameters.AddWithValue("@like", "%" + aranan + "%");
                da.SelectCommand.Parameters.AddWithValue("@gid", gid);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMovies.DataSource = dt;

                if (dgvMovies.Columns["Puan"] != null)
                {
                    // "N1" kodu: Number (Sayı) olsun ve virgülden sonra 1 basamak göstersin demektir.
                    // Örnek: 10,00000 yerine -> 10,0 veya 7,532 yerine -> 7,5 yazar.
                    dgvMovies.Columns["Puan"].DefaultCellStyle.Format = "N1";
                }

                if (dgvMovies.Columns["FilmID"] != null) dgvMovies.Columns["FilmID"].Visible = false;
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            finally { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

        
        private void YetkiKontrolu()
        {
            
            yonetimToolStripMenuItem.Visible = false;

            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                // 2. İçerdeki kullanıcının yetkisine bak
                SqlCommand komut = new SqlCommand("SELECT IsAdmin FROM Tbl_Kullanicilar WHERE KullaniciID=@id", baglanti);
                komut.Parameters.AddWithValue("@id", _userId);

                // ExecuteScalar ile değeri alıyoruz (True/False veya 1/0 döner)
                object sonuc = komut.ExecuteScalar();

                if (sonuc != null && sonuc != DBNull.Value)
                {
                    bool isAdmin = Convert.ToBoolean(sonuc);

                    // 3. Eğer Admin ise menüyü GÖSTER
                    if (isAdmin)
                    {
                        yonetimToolStripMenuItem.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                // Hata olursa güvenlik gereği menü kapalı kalsın, bir şey yapma.
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void ListeyiExcelYap()
        {
            try
            {
                SaveFileDialog save = new SaveFileDialog();
                save.Filter = "Excel/CSV Dosyası|*.csv";
                save.FileName = "Film_Listem.csv";
                save.Title = "Listenizi Kaydedin";

                if (save.ShowDialog() == DialogResult.OK)
                {
                    if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                    // Kullanıcının listesini çekiyoruz
                    string sql = @"
                SELECT 
                    F.FilmAdi, 
                    ISNULL(L.Durum, 'Belirtilmedi') AS Durum,
                    ISNULL(P.Puan, 0) AS Puan,
                    ISNULL(L.KullaniciNotu, '-') AS Notlar,
                    ISNULL(FORMAT(L.IzlenmeTarihi, 'dd.MM.yyyy'), '-') AS Tarih
                FROM Tbl_IzlemeListesi L
                JOIN Tbl_Filmler F ON L.FilmID = F.FilmID
                LEFT JOIN Tbl_Puanlar P ON L.FilmID = P.FilmID AND L.KullaniciID = P.KullaniciID
                WHERE L.KullaniciID = @u
                ORDER BY L.IzlenmeTarihi DESC";

                    SqlCommand komut = new SqlCommand(sql, baglanti);
                    komut.Parameters.AddWithValue("@u", _userId);
                    SqlDataReader dr = komut.ExecuteReader();

                    StreamWriter sw = new StreamWriter(save.FileName, false, Encoding.UTF8);

                    // Başlıklar
                    sw.WriteLine("Film Adı;Durum;Puan;Not;Tarih");

                    // Satırlar
                    while (dr.Read())
                    {
                        string satir = $"{dr["FilmAdi"]};{dr["Durum"]};{dr["Puan"]};{dr["Notlar"].ToString().Replace(";", "-").Replace("\n", " ")};{dr["Tarih"]}";
                        sw.WriteLine(satir);
                    }

                    sw.Close();
                    dr.Close();
                    baglanti.Close();

                    MessageBox.Show("Dosya başarıyla kaydedildi! 📄");
                    System.Diagnostics.Process.Start(save.FileName); // Dosyayı aç
                }
            }
            catch (Exception ex)
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilters();

        
        private void ApplyFilters()
        {
            // 1. Tür seçili mi bak
            int gid = 0;
            if (cmbFilterGenre.SelectedValue != null && int.TryParse(cmbFilterGenre.SelectedValue.ToString(), out int val))
                gid = val;

            // 2. LoadMovies metodunu çağır (Artık sıralamayı kendisi cmbSirala'dan okuyor)
            LoadMovies(txtSearch.Text.Trim(), gid);
        }

        private void btnSearch_Click(object sender, EventArgs e) => ApplyFilters();
        private void btnFilterGenre_Click(object sender, EventArgs e) => ApplyFilters();

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            if (cmbFilterGenre.Items.Count > 0) cmbFilterGenre.SelectedIndex = 0;
            ApplyFilters();
        }

        private void SetupMoviesGrid()
        {
            // Grid ayarları TasarimiGuzellestir() içinde yapılıyor zaten.
            dgvMovies.AutoGenerateColumns = true;
            dgvMovies.AllowUserToAddRows = false;
            dgvMovies.ReadOnly = true;
            dgvMovies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMovies.MultiSelect = false;
        }

        private void LoadGenreFilter()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT TurID, TurAdi FROM Tbl_Turler ORDER BY TurAdi", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DataRow allRow = dt.NewRow();
                allRow["TurID"] = 0;
                allRow["TurAdi"] = "Tümü";
                dt.Rows.InsertAt(allRow, 0);

                cmbFilterGenre.DisplayMember = "TurAdi";
                cmbFilterGenre.ValueMember = "TurID";
                cmbFilterGenre.DataSource = dt;
            }
            catch { }
            finally { baglanti.Close(); }
        }

        

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var login = new LoginForm();
            login.Show();
            this.Close();
        }

        private void LoadCurrentUser()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();
                SqlCommand komut = new SqlCommand("SELECT KullaniciAdi FROM Tbl_Kullanicilar WHERE KullaniciID=@id", baglanti);
                komut.Parameters.AddWithValue("@id", _userId);
                object sonuc = komut.ExecuteScalar();
                lblUser.Text = "Hoş geldin: " + (sonuc?.ToString() ?? "Misafir");
            }
            catch { lblUser.Text = "Hoş geldin: (Hata)"; }
            finally { baglanti.Close(); }
        }

        private void dgvMovies_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvMovies.Rows[e.RowIndex].Cells["FilmID"].Value != null)
            {
                int movieId = Convert.ToInt32(dgvMovies.Rows[e.RowIndex].Cells["FilmID"].Value);
                using (var frm = new MovieDetailForm(movieId, _userId))
                {
                    frm.ShowDialog();
                }
                LoadMovies(txtSearch.Text.Trim());
            }
        }

        private void btnAddMovie_Click(object sender, EventArgs e)
        {
            using (var f = new AddMovieForm())
            {
                if (f.ShowDialog() == DialogResult.OK) LoadMovies();
            }
        }

        // --- İZLEME LİSTESİNE EKLEME BUTONU ---
        private void btnWatchlist_Click(object sender, EventArgs e)
        {
            // 1. Kullanıcı seçimi kontrolü
            if (dgvMovies.SelectedRows.Count == 0 && dgvMovies.CurrentRow == null)
            {
                MessageBox.Show("Lütfen önce listeden bir film seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Seçilen filmin ID'sini al
                int secilenFilmID = Convert.ToInt32(dgvMovies.CurrentRow.Cells["FilmID"].Value);

                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                // 3. Film daha önce eklenmiş mi kontrol et?
                SqlCommand komutKontrol = new SqlCommand("SELECT Count(*) FROM Tbl_IzlemeListesi WHERE KullaniciID=@k1 AND FilmID=@f1", baglanti);
                komutKontrol.Parameters.AddWithValue("@k1", _userId); 
                komutKontrol.Parameters.AddWithValue("@f1", secilenFilmID);

                int sayi = Convert.ToInt32(komutKontrol.ExecuteScalar());

                if (sayi > 0)
                {
                    MessageBox.Show("Bu film zaten izleme listenizde mevcut!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // 4. Listede yoksa ekle
                    SqlCommand komutEkle = new SqlCommand("INSERT INTO Tbl_IzlemeListesi (KullaniciID, FilmID) VALUES (@k1, @f1)", baglanti);
                    komutEkle.Parameters.AddWithValue("@k1", _userId);
                    komutEkle.Parameters.AddWithValue("@f1", secilenFilmID);
                    komutEkle.ExecuteNonQuery();

                    MessageBox.Show("Film başarıyla izleme listenize eklendi! 🍿", "Harika", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        // Gereksiz designer eventleri
        private void btnAddMovie_Click_1(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) {
        
        } 
        private void pTop_Paint(object sender, PaintEventArgs e) { }

        private void lblUser_Click(object sender, EventArgs e)
        {
            // Profil sayfasını aç
            ProfilForm frm = new ProfilForm(_userId);
            frm.ShowDialog();

            // Profil kapanınca ismi güncelle (Belki kullanıcı adını değiştirdi)
            LoadCurrentUser();
        }

        // "İzleme Listem" formunu açan kod
        private void btnListem_Click(object sender, EventArgs e)
        {
            // Mevcut kullanıcı ID'sini göndererek yeni formu açıyoruz
            Form_IzlemeListesi frm = new Form_IzlemeListesi(_userId);
            frm.ShowDialog();
        }

        private void btnOner_Click(object sender, EventArgs e)
        {
            OneriForm frm = new OneriForm(_userId);
            frm.ShowDialog();
        }

        private void btnRastgele_Click(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                
                // Tabloyu rastgele karıştırır ve en üstteki 1 taneyi alır.
                SqlCommand komut = new SqlCommand("SELECT TOP 1 FilmID FROM Tbl_Filmler ORDER BY NEWID()", baglanti);

                object sonuc = komut.ExecuteScalar();

                if (sonuc != null)
                {
                    int sansliFilmID = Convert.ToInt32(sonuc);

                    // Detay formunu bu rastgele ID ile açıyoruz
                    MovieDetailForm frm = new MovieDetailForm(sansliFilmID, _userId);
                    frm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Havuzda hiç film yok! Önce biraz film ekleyin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Şansınıza küsün, hata oluştu: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void listemiExcelOlarakİndirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ListeyiExcelYap();
        }

        private void çıkışYapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void profilAyarlarımToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Profil sayfasını aç
            ProfilForm frm = new ProfilForm(_userId);
            frm.ShowDialog();

            
            LoadCurrentUser();
        }

        private void yöneticiPaneliToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Artık Dashboard'u açıyoruz
            using (var frm = new AdminDashboardForm())
            {
                frm.ShowDialog();
            }

            // Admin işini bitirince ana listeyi de yenile
            ApplyFilters();
        }

        private void listemeEkleDüzenleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvMovies.SelectedRows.Count > 0)
            {
                int secilenFilmId = Convert.ToInt32(dgvMovies.SelectedRows[0].Cells["FilmID"].Value);
                MovieDetailForm frm = new MovieDetailForm(secilenFilmId, _userId);
                frm.ShowDialog();

                
            }
        }

        
    }
}