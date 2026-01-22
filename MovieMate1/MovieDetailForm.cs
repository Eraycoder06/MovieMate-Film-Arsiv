using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MovieMate1
{
    public partial class MovieDetailForm : Form
    {
        // Bağlantı Adresi
        /* HOCAM DİKKAT: 
    Projeyi kendi bilgisayarınızda çalıştırmak için lütfen aşağıdaki "Data Source" kısmını 
    kendi SQL Server sunucu adınızla değiştiriniz.
    Örnek: Data Source=.;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True
*/

        // Mevcut Bağlantı Adresi:
        SqlConnection baglanti = new SqlConnection(@"Data Source=ERAY\SQLEXPRESS;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True");
        private int _filmId;
        private int _kullaniciId; 

        public MovieDetailForm(int filmId, int kullaniciId)
        {
            InitializeComponent();
            _filmId = filmId;
            _kullaniciId = kullaniciId; // Değişkeni burada dolduruyoruz

            // 1. OTOMATİK TASARIM (Karanlık Mod)
            
            try { Temalar.Uygula(this); } catch { }

            // 2. Puan Kutusunu Doldur
            if (cmbPuan != null)
            {
                cmbPuan.Items.Clear();
                for (int i = 10; i >= 1; i--) cmbPuan.Items.Add(i);
                cmbPuan.SelectedIndex = 0;
            }

            // Buton Olayları
            if (btnPuanVer != null) btnPuanVer.Click += BtnPuanVer_Click;
            if (btnDurumKaydet != null) btnDurumKaydet.Click += btnDurumKaydet_Click; // Bunu da bağladık

            // Verileri Yükle
            FilmiGetir();
            OyunculariGetir();
            DurumBilgisiniGetir();
        }

        // --- 1. DURUM BİLGİSİNİ GETİR ---
        void DurumBilgisiniGetir()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                SqlCommand komut = new SqlCommand("SELECT Durum, IzlenmeTarihi, KullaniciNotu FROM Tbl_IzlemeListesi WHERE FilmID=@f AND KullaniciID=@k", baglanti);
                komut.Parameters.AddWithValue("@f", _filmId);
                komut.Parameters.AddWithValue("@k", _kullaniciId); // DÜZELTME: _userId yerine _kullaniciId yazdım

                SqlDataReader dr = komut.ExecuteReader();
                if (dr.Read())
                {
                    if (dr["Durum"] != DBNull.Value && cmbDurum != null)
                        cmbDurum.Text = dr["Durum"].ToString();

                    if (dr["IzlenmeTarihi"] != DBNull.Value && dtpTarih != null)
                        dtpTarih.Value = Convert.ToDateTime(dr["IzlenmeTarihi"]);

                    if (dr["KullaniciNotu"] != DBNull.Value && txtKullaniciNotu != null)
                        txtKullaniciNotu.Text = dr["KullaniciNotu"].ToString();

                    if (btnDurumKaydet != null) btnDurumKaydet.Text = "Durumu Güncelle";
                }
                else
                {
                    if (cmbDurum != null && cmbDurum.Items.Count > 1) cmbDurum.SelectedIndex = 1;
                    if (btnDurumKaydet != null) btnDurumKaydet.Text = "Listeye Ekle ve Kaydet";
                }
                dr.Close();
            }
            catch { }
            finally { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

        // --- 2. DURUMU KAYDET BUTONU ---
        private void btnDurumKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                // Kayıt var mı?
                SqlCommand kontrol = new SqlCommand("SELECT Count(*) FROM Tbl_IzlemeListesi WHERE FilmID=@f AND KullaniciID=@k", baglanti);
                kontrol.Parameters.AddWithValue("@f", _filmId);
                kontrol.Parameters.AddWithValue("@k", _kullaniciId); // DÜZELTME: _userId yerine _kullaniciId
                int kayitSayisi = Convert.ToInt32(kontrol.ExecuteScalar());

                SqlCommand islem;
                if (kayitSayisi > 0)
                {
                    // Güncelle
                    islem = new SqlCommand("UPDATE Tbl_IzlemeListesi SET Durum=@d, IzlenmeTarihi=@t, KullaniciNotu=@n WHERE FilmID=@f AND KullaniciID=@k", baglanti);
                }
                else
                {
                    // Ekle
                    islem = new SqlCommand("INSERT INTO Tbl_IzlemeListesi (FilmID, KullaniciID, Durum, IzlenmeTarihi, KullaniciNotu) VALUES (@f, @k, @d, @t, @n)", baglanti);
                }

                islem.Parameters.AddWithValue("@f", _filmId);
                islem.Parameters.AddWithValue("@k", _kullaniciId); // DÜZELTME: _userId yerine _kullaniciId

                // Null kontrolü yapalım ki hata vermesin
                islem.Parameters.AddWithValue("@d", cmbDurum != null ? cmbDurum.Text : "İzlenecek");
                islem.Parameters.AddWithValue("@t", dtpTarih != null ? dtpTarih.Value : DateTime.Now);
                islem.Parameters.AddWithValue("@n", txtKullaniciNotu != null ? txtKullaniciNotu.Text : "");

                islem.ExecuteNonQuery();
                MessageBox.Show("İzleme durumunuz kaydedildi! 📝", "Başarılı");
                RozetYoneticisi yonetici = new RozetYoneticisi();
                yonetici.RozetleriKontrolEt(_kullaniciId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

        // --- 3. FİLM BİLGİLERİ ---
        private void FilmiGetir()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();
                string sql = @"SELECT F.FilmAdi, YEAR(F.VizyonTarihi) [Yil], F.Ozet, Y.AdSoyad [Yonetmen] 
                               FROM Tbl_Filmler F 
                               JOIN Tbl_Yonetmenler Y ON F.YonetmenID = Y.YonetmenID 
                               WHERE F.FilmID=@id";

                SqlCommand cmd = new SqlCommand(sql, baglanti);
                cmd.Parameters.AddWithValue("@id", _filmId);

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    if (this.Controls.Find("lblFilmAdi", true).Length > 0) this.Controls.Find("lblFilmAdi", true)[0].Text = dr["FilmAdi"].ToString();
                    if (this.Controls.Find("lblYil", true).Length > 0) this.Controls.Find("lblYil", true)[0].Text = dr["Yil"].ToString();
                    if (this.Controls.Find("lblYonetmen", true).Length > 0) this.Controls.Find("lblYonetmen", true)[0].Text = dr["Yonetmen"].ToString();
                    if (this.Controls.Find("txtOzet", true).Length > 0) this.Controls.Find("txtOzet", true)[0].Text = dr["Ozet"].ToString();
                }
                dr.Close();
            }
            catch { }
            finally { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

        // --- 4. OYUNCULAR ---
        private void OyunculariGetir()
        {
            if (lstOyuncular == null) return;
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();
                string sql = @"SELECT O.AdSoyad 
                               FROM Tbl_Oyuncular O
                               JOIN Tbl_FilmOyuncular FO ON O.OyuncuID = FO.OyuncuID
                               WHERE FO.FilmID = @fid";

                SqlCommand cmd = new SqlCommand(sql, baglanti);
                cmd.Parameters.AddWithValue("@fid", _filmId);

                SqlDataReader dr = cmd.ExecuteReader();
                lstOyuncular.Items.Clear();
                while (dr.Read())
                {
                    lstOyuncular.Items.Add(dr["AdSoyad"].ToString());
                }

                if (lstOyuncular.Items.Count == 0) lstOyuncular.Items.Add("Oyuncu bilgisi girilmemiş.");
                dr.Close();
            }
            catch { }
            finally { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

        // --- 5. PUAN VERME ---
        private void BtnPuanVer_Click(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                SqlCommand kontrol = new SqlCommand("SELECT COUNT(*) FROM Tbl_Puanlar WHERE FilmID=@fid AND KullaniciID=@kid", baglanti);
                kontrol.Parameters.AddWithValue("@fid", _filmId);
                kontrol.Parameters.AddWithValue("@kid", _kullaniciId);

                int varMi = Convert.ToInt32(kontrol.ExecuteScalar());

                if (varMi > 0)
                {
                    MessageBox.Show("Bu filme zaten puan verdiniz!");
                }
                else
                {
                    string sql = "INSERT INTO Tbl_Puanlar (FilmID, KullaniciID, Puan, Yorum, DegerlendirmeTarihi) VALUES (@fid, @kid, @puan, @yorum, GETDATE())";
                    SqlCommand ekle = new SqlCommand(sql, baglanti);
                    ekle.Parameters.AddWithValue("@fid", _filmId);
                    ekle.Parameters.AddWithValue("@kid", _kullaniciId);
                    ekle.Parameters.AddWithValue("@puan", cmbPuan.Text);
                    ekle.Parameters.AddWithValue("@yorum", txtYorum.Text);

                    ekle.ExecuteNonQuery();
                    MessageBox.Show("Puanınız ve Yorumunuz Kaydedildi!");
                    RozetYoneticisi yonetici = new RozetYoneticisi();
                    yonetici.RozetleriKontrolEt(_kullaniciId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

        // Tasarımcı Hatalarını Önleyen Boş Metotlar
        private void lstOyuncular_SelectedIndexChanged(object sender, EventArgs e) { }
        private void lblYil_Click(object sender, EventArgs e) { }
        private void lblYonetmen_Click(object sender, EventArgs e) { }
        private void MovieDetailForm_Load(object sender, EventArgs e) { }
    }
}