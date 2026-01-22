using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MovieMate1
{
    public partial class AdminForm : Form
    {
        // BAĞLANTI ADRESİ
        /* HOCAM DİKKAT: 
    Projeyi kendi bilgisayarınızda çalıştırmak için lütfen aşağıdaki "Data Source" kısmını 
    kendi SQL Server sunucu adınızla değiştiriniz.
    Örnek: Data Source=.;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True
*/

        // Mevcut Bağlantı Adresi:
        SqlConnection baglanti = new SqlConnection(@"Data Source=ERAY\SQLEXPRESS;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True");
        private int? _selectedMovieId = null;

        public AdminForm()
        {
            InitializeComponent();
            Temalar.Uygula(this);

            // --- 1. BUTONLARI GARANTİ BAĞLAMA ---
            btnAdd.Click += new EventHandler(btnAdd_Click);
            btnUpdate.Click += new EventHandler(btnUpdate_Click);
            btnDelete.Click += new EventHandler(btnDelete_Click);
            btnClear.Click += new EventHandler(btnClear_Click);

            
            if (btnGenreAdd != null) btnGenreAdd.Click += new EventHandler(btnGenreAdd_Click);
            if (btnGenreDelete != null) btnGenreDelete.Click += new EventHandler(btnGenreDelete_Click);

            // FİLME TÜR EKLEME BUTONU (btnAssignGenre)
            if (btnAssignGenre != null) btnAssignGenre.Click += new EventHandler(btnAssignGenre_Click);

            // FİLMDEN TÜR SİLME BUTONU (btnRemoveGenre)
            if (btnRemoveGenre != null) btnRemoveGenre.Click += new EventHandler(btnRemoveGenre_Click);

            if (dgvAdminMovies != null) dgvAdminMovies.SelectionChanged += new EventHandler(dgvAdminMovies_SelectionChanged);

            // --- 2. VERİLERİ YÜKLEME (Constructor içinde yapıyoruz ki kesin çalışsın) ---
            YonetmenleriYukle();
            TurleriYukle();     // Sağdaki "Tüm Türler" kutusunu doldurur
            FilmleriListele();  // Alttaki büyük listeyi doldurur
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            
        }

        // --- VERİ YÜKLEME METOTLARI ---
        void YonetmenleriYukle()
        {
            try
            {
                if (cmbYonetmen == null) return;
                SqlDataAdapter da = new SqlDataAdapter("SELECT YonetmenID, AdSoyad FROM Tbl_Yonetmenler ORDER BY AdSoyad", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbYonetmen.DisplayMember = "AdSoyad";
                cmbYonetmen.ValueMember = "YonetmenID";
                cmbYonetmen.DataSource = dt;
                cmbYonetmen.SelectedIndex = -1;
            }
            catch { }
        }

        

        void FilmleriListele()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                // Sorguyu aynen koruyoruz
                string sorgu = "SELECT F.FilmID, F.FilmAdi AS [Film], YEAR(F.VizyonTarihi) AS [Yıl], Y.AdSoyad AS [Yönetmen], F.Ozet, F.YonetmenID FROM Tbl_Filmler F INNER JOIN Tbl_Yonetmenler Y ON F.YonetmenID = Y.YonetmenID ORDER BY F.FilmID DESC";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dgvAdminMovies != null)
                {
                    dgvAdminMovies.DataSource = dt;

                    // ID sütunlarını gizle
                    if (dgvAdminMovies.Columns["FilmID"] != null) dgvAdminMovies.Columns["FilmID"].Visible = false;
                    if (dgvAdminMovies.Columns["YonetmenID"] != null) dgvAdminMovies.Columns["YonetmenID"].Visible = false;

                   
                    // Sütunları ekrana tam sığdır (Fill)
                    dgvAdminMovies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // Satır yüksekliklerini de içeriğe göre ayarla (Özet uzunsa okunsun)
                    dgvAdminMovies.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste Hatası: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        void TurleriYukle()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT TurID, TurAdi FROM Tbl_Turler ORDER BY TurAdi", baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Sol liste (Türleri Yönet)
                if (lstGenres != null) { lstGenres.DisplayMember = "TurAdi"; lstGenres.ValueMember = "TurID"; lstGenres.DataSource = dt; }

                // Sağ ComboBox (Filme Tür Ekle) - Kopyasını kullanıyoruz çakışmasın diye
                if (cmbGenres != null) { cmbGenres.DisplayMember = "TurAdi"; cmbGenres.ValueMember = "TurID"; cmbGenres.DataSource = dt.Copy(); }
            }
            catch { }
        }

        void FilmTurleriniYukle()
        {
            if (_selectedMovieId == null || lstMovieGenres == null) { if (lstMovieGenres != null) lstMovieGenres.DataSource = null; return; }
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT T.TurID, T.TurAdi FROM Tbl_FilmTurleri FT JOIN Tbl_Turler T ON FT.TurID = T.TurID WHERE FT.FilmID = @mid", baglanti);
                da.SelectCommand.Parameters.AddWithValue("@mid", _selectedMovieId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                lstMovieGenres.DisplayMember = "TurAdi"; lstMovieGenres.ValueMember = "TurID"; lstMovieGenres.DataSource = dt;
            }
            catch { }
        }

        private void dgvAdminMovies_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAdminMovies.CurrentRow == null || dgvAdminMovies.CurrentRow.Index == -1) { ClearForm(); return; }
            try
            {
                var row = dgvAdminMovies.CurrentRow;
                if (row.Cells["FilmID"].Value != DBNull.Value) _selectedMovieId = Convert.ToInt32(row.Cells["FilmID"].Value);

                txtTitle.Text = row.Cells["Film"].Value.ToString();
                txtYear.Text = row.Cells["Yıl"].Value.ToString();
                txtSummary.Text = row.Cells["Ozet"].Value.ToString();

                if (cmbYonetmen != null && row.Cells["YonetmenID"].Value != DBNull.Value)
                    cmbYonetmen.SelectedValue = row.Cells["YonetmenID"].Value;

                FilmTurleriniYukle();
            }
            catch { }
        }

        // --- TEMEL BUTONLAR ---
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbYonetmen == null || cmbYonetmen.SelectedValue == null) { MessageBox.Show("Yönetmen seçiniz."); return; }
            IslemYap("INSERT INTO Tbl_Filmler (FilmAdi, VizyonTarihi, Ozet, YonetmenID, SureDakika, IMDBPuan) VALUES (@ad, @tarih, @ozet, @yid, 120, 0)", "Eklendi");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            IslemYap("UPDATE Tbl_Filmler SET FilmAdi=@ad, VizyonTarihi=@tarih, Ozet=@ozet, YonetmenID=@yid WHERE FilmID=@id", "Güncellendi");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedMovieId == null) return;
            try
            {
                baglanti.Open();
                // Önce ilişkili kayıtları sil (Constraint hatası olmasın diye)
                new SqlCommand("DELETE FROM Tbl_FilmTurleri WHERE FilmID=" + _selectedMovieId, baglanti).ExecuteNonQuery();
                new SqlCommand("DELETE FROM Tbl_Puanlar WHERE FilmID=" + _selectedMovieId, baglanti).ExecuteNonQuery();
                new SqlCommand("DELETE FROM Tbl_FilmOyuncular WHERE FilmID=" + _selectedMovieId, baglanti).ExecuteNonQuery();

                // Sonra filmi sil
                new SqlCommand("DELETE FROM Tbl_Filmler WHERE FilmID=" + _selectedMovieId, baglanti).ExecuteNonQuery();

                baglanti.Close();
                MessageBox.Show("Silindi.");
                FilmleriListele(); ClearForm();
            }
            catch (Exception ex) { if (baglanti.State == ConnectionState.Open) baglanti.Close(); MessageBox.Show(ex.Message); }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();

        // --- TÜR (GENRE) İŞLEMLERİ ---

        // 1. Yeni Tür Ekle (Örn: Korku)
        private void btnGenreAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGenreName.Text)) return;
            try
            {
                baglanti.Open();
                new SqlCommand("INSERT INTO Tbl_Turler (TurAdi) VALUES ('" + txtGenreName.Text.Trim() + "')", baglanti).ExecuteNonQuery();
                baglanti.Close();
                txtGenreName.Text = "";
                TurleriYukle(); // Listeleri güncelle
            }
            catch { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

        // 2. Türü Sistemden Sil
        private void btnGenreDelete_Click(object sender, EventArgs e)
        {
            if (lstGenres.SelectedValue == null) return;
            try
            {
                baglanti.Open();
                // Önce bu türü filmlerden kaldır
                new SqlCommand("DELETE FROM Tbl_FilmTurleri WHERE TurID=" + lstGenres.SelectedValue, baglanti).ExecuteNonQuery();
                // Sonra türü sil
                new SqlCommand("DELETE FROM Tbl_Turler WHERE TurID=" + lstGenres.SelectedValue, baglanti).ExecuteNonQuery();
                baglanti.Close();
                TurleriYukle();
            }
            catch { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

        // 3. FİLME TÜR ATA (Örn: Avengers -> Bilim Kurgu)
        private void btnAssignGenre_Click(object sender, EventArgs e)
        {
            if (_selectedMovieId == null || cmbGenres.SelectedValue == null)
            {
                MessageBox.Show("Film ve Tür seçmelisin.");
                return;
            }
            try
            {
                baglanti.Open();
                // Çift kayıt kontrolü
                object kontrol = new SqlCommand($"SELECT COUNT(*) FROM Tbl_FilmTurleri WHERE FilmID={_selectedMovieId} AND TurID={cmbGenres.SelectedValue}", baglanti).ExecuteScalar();
                if (Convert.ToInt32(kontrol) == 0)
                {
                    new SqlCommand($"INSERT INTO Tbl_FilmTurleri (FilmID, TurID) VALUES ({_selectedMovieId}, {cmbGenres.SelectedValue})", baglanti).ExecuteNonQuery();
                    MessageBox.Show("Eklendi.");
                }
                baglanti.Close();
                FilmTurleriniYukle(); // Filmin tür listesini güncelle
            }
            catch { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

        // 4. FİLMDEN TÜR KALDIR
        private void btnRemoveGenre_Click(object sender, EventArgs e)
        {
            if (_selectedMovieId == null || lstMovieGenres.SelectedValue == null) return;
            try
            {
                baglanti.Open();
                new SqlCommand($"DELETE FROM Tbl_FilmTurleri WHERE FilmID={_selectedMovieId} AND TurID={lstMovieGenres.SelectedValue}", baglanti).ExecuteNonQuery();
                baglanti.Close();
                FilmTurleriniYukle();
            }
            catch { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

        private void IslemYap(string sorgu, string mesaj)
        {
            try
            {
                baglanti.Open();
                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@ad", txtTitle.Text);
                string yil = string.IsNullOrWhiteSpace(txtYear.Text) ? "2000" : txtYear.Text;
                komut.Parameters.AddWithValue("@tarih", DateTime.Parse(yil + "-01-01"));
                komut.Parameters.AddWithValue("@ozet", txtSummary.Text);
                komut.Parameters.AddWithValue("@yid", cmbYonetmen.SelectedValue);
                if (_selectedMovieId != null) komut.Parameters.AddWithValue("@id", _selectedMovieId);

                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show(mesaj);
                FilmleriListele(); ClearForm();
            }
            catch (Exception ex) { if (baglanti.State == ConnectionState.Open) baglanti.Close(); MessageBox.Show(ex.Message); }
        }

        private void ClearForm()
        {
            _selectedMovieId = null;
            txtTitle.Text = ""; txtYear.Text = ""; txtSummary.Text = "";
            if (cmbYonetmen != null) cmbYonetmen.SelectedIndex = -1;
            if (lstMovieGenres != null) lstMovieGenres.DataSource = null;
        }
    }
}