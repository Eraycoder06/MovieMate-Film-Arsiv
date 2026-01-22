using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;

namespace MovieMate1
{
    public partial class ProfilForm : Form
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

        public ProfilForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            TasarimiGuzellestir();
            BilgileriGetir();
            RozetleriGetir();
        }

        void RozetleriGetir()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                // Kullanıcının kazandığı rozetleri çekiyoruz
                string sql = @"
            SELECT R.RozetAdi, R.Aciklama, R.Simge 
            FROM Tbl_KullaniciRozetleri KR
            JOIN Tbl_Rozetler R ON KR.RozetID = R.RozetID
            WHERE KR.KullaniciID = @id";

                SqlCommand komut = new SqlCommand(sql, baglanti);
                komut.Parameters.AddWithValue("@id", _userId);

                SqlDataReader dr = komut.ExecuteReader();

                // Önce temizle (Eski varsa silinsin)
                panelRozetler.Controls.Clear();

                while (dr.Read())
                {
                    // Her rozet için dinamik bir kutu oluşturuyoruz
                    GroupBox grp = new GroupBox();
                    grp.Size = new Size(120, 100);
                    grp.Text = ""; 
                    grp.BackColor = Color.FromArgb(40, 40, 40); // Koyu gri kutu

                    // Emoji Simgesi
                    Label lblSimge = new Label();
                    lblSimge.Text = dr["Simge"].ToString();
                    lblSimge.Font = new Font("Segoe UI Emoji", 24, FontStyle.Regular);
                    lblSimge.AutoSize = false;
                    lblSimge.Size = new Size(120, 50);
                    lblSimge.TextAlign = ContentAlignment.MiddleCenter;
                    lblSimge.Location = new Point(0, 10);
                    lblSimge.ForeColor = Color.White;

                    // Rozet Adı
                    Label lblAd = new Label();
                    lblAd.Text = dr["RozetAdi"].ToString();
                    lblAd.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                    lblAd.AutoSize = false;
                    lblAd.Size = new Size(120, 30);
                    lblAd.TextAlign = ContentAlignment.MiddleCenter;
                    lblAd.Location = new Point(0, 60);
                    lblAd.ForeColor = Color.Gold; // Altın sarısı yazı

                    // Tooltip (Mouse üstüne gelince açıklama çıksın)
                    ToolTip aciklama = new ToolTip();
                    aciklama.SetToolTip(grp, dr["Aciklama"].ToString());
                    aciklama.SetToolTip(lblSimge, dr["Aciklama"].ToString());

                    // Elemanları ekle
                    grp.Controls.Add(lblSimge);
                    grp.Controls.Add(lblAd);
                    panelRozetler.Controls.Add(grp);
                }
                dr.Close();
            }
            catch { }
            finally { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

        // --- 1. MEVCUT BİLGİLERİ KUTULARA DOLDUR ---
        void BilgileriGetir()
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();
                SqlCommand komut = new SqlCommand("SELECT KullaniciAdi FROM Tbl_Kullanicilar WHERE KullaniciID=@id", baglanti);
                komut.Parameters.AddWithValue("@id", _userId);
                SqlDataReader dr = komut.ExecuteReader();
                if (dr.Read())
                {
                    txtKullaniciAdi.Text = dr["KullaniciAdi"].ToString();
                }
                dr.Close();
            }
            catch { }
            finally { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

        // --- 2. GÜNCELLEME İŞLEMİ ---
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (txtEskiSifre.Text == "")
            {
                MessageBox.Show("Güvenlik nedeniyle mevcut şifrenizi girmelisiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                // A) Önce eski şifre doğru mu kontrol et
                SqlCommand komutKontrol = new SqlCommand("SELECT Count(*) FROM Tbl_Kullanicilar WHERE KullaniciID=@id AND Sifre=@sifre", baglanti);
                komutKontrol.Parameters.AddWithValue("@id", _userId);
                komutKontrol.Parameters.AddWithValue("@sifre", txtEskiSifre.Text);

                int dogruMu = Convert.ToInt32(komutKontrol.ExecuteScalar());

                if (dogruMu == 0)
                {
                    MessageBox.Show("Mevcut şifreniz hatalı! İşlem yapılamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // B) Şifre doğruysa güncelle
                // Eğer yeni şifre kutusu boşsa sadece adı güncelle, doluysa şifreyi de güncelle
                string sqlGuncelle = "";
                if (txtYeniSifre.Text == "")
                {
                    sqlGuncelle = "UPDATE Tbl_Kullanicilar SET KullaniciAdi=@ad WHERE KullaniciID=@id";
                }
                else
                {
                    sqlGuncelle = "UPDATE Tbl_Kullanicilar SET KullaniciAdi=@ad, Sifre=@yeniSifre WHERE KullaniciID=@id";
                }

                SqlCommand komutUpdate = new SqlCommand(sqlGuncelle, baglanti);
                komutUpdate.Parameters.AddWithValue("@ad", txtKullaniciAdi.Text);
                komutUpdate.Parameters.AddWithValue("@id", _userId);
                if (txtYeniSifre.Text != "")
                    komutUpdate.Parameters.AddWithValue("@yeniSifre", txtYeniSifre.Text);

                komutUpdate.ExecuteNonQuery();
                MessageBox.Show("Bilgileriniz başarıyla güncellendi! ✅", "Başarılı");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally { if (baglanti.State == ConnectionState.Open) baglanti.Close(); }
        }

        // --- TASARIM ---
        void TasarimiGuzellestir()
        {
            this.BackColor = Color.FromArgb(20, 20, 20);
            this.Text = "Profil Ayarları";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(400, 350);

            // Label ve TextBox tasarımları
            foreach (Control c in this.Controls)
            {
                if (c is Label) c.ForeColor = Color.LightGray;
                if (c is TextBox) { c.BackColor = Color.FromArgb(50, 50, 50); c.ForeColor = Color.White; }
                if (c is Button)
                {
                    c.BackColor = Color.FromArgb(229, 9, 20);
                    c.ForeColor = Color.White;
                    ((Button)c).FlatStyle = FlatStyle.Flat;
                }
            }
        }
    }
}