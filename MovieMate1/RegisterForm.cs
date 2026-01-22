using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MovieMate1
{
    public partial class RegisterForm : Form
    {
        // BAĞLANTI ADRESİ
        /* HOCAM DİKKAT: 
    Projeyi kendi bilgisayarınızda çalıştırmak için lütfen aşağıdaki "Data Source" kısmını 
    kendi SQL Server sunucu adınızla değiştiriniz.
    Örnek: Data Source=.;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True
*/

        // Mevcut Bağlantı Adresi:
        SqlConnection baglanti = new SqlConnection(@"Data Source=ERAY\SQLEXPRESS;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True");
        public RegisterForm()
        {
            InitializeComponent();
            Temalar.Uygula(this);
            btnKayitOl.Click += new EventHandler(btnKayitOl_Click);
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            // 1. Boş alan kontrolü
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) ||
                string.IsNullOrWhiteSpace(txtSifre.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!");
                return;
            }

            try
            {
                baglanti.Open();

                // 2. Kullanıcı adı daha önce alınmış mı kontrolü?
                SqlCommand kontrolKomutu = new SqlCommand("SELECT COUNT(*) FROM Tbl_Kullanicilar WHERE KullaniciAdi=@p1", baglanti);
                kontrolKomutu.Parameters.AddWithValue("@p1", txtKullaniciAdi.Text.Trim());
                int varMi = Convert.ToInt32(kontrolKomutu.ExecuteScalar());

                if (varMi > 0)
                {
                    MessageBox.Show("Bu kullanıcı adı zaten alınmış. Lütfen başka bir tane seçin.");
                    baglanti.Close();
                    return;
                }

                // 3. Kayıt Ekleme (INSERT)
                string sorgu = "INSERT INTO Tbl_Kullanicilar (KullaniciAdi, Sifre, Email) VALUES (@kadi, @sifre, @mail)";
                SqlCommand komut = new SqlCommand(sorgu, baglanti);

                komut.Parameters.AddWithValue("@kadi", txtKullaniciAdi.Text.Trim());
                komut.Parameters.AddWithValue("@sifre", txtSifre.Text.Trim());
                komut.Parameters.AddWithValue("@mail", txtEmail.Text.Trim());

                komut.ExecuteNonQuery();

                MessageBox.Show("Kayıt Başarılı! Giriş yapabilirsiniz.");
                this.Close(); // Formu kapat
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == System.Data.ConnectionState.Open)
                    baglanti.Close();
            }
        }

        
    }
}