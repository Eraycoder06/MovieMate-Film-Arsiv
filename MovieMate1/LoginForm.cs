using System;
using System.Data.SqlClient; 
using System.Windows.Forms;

namespace MovieMate1
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            Temalar.Uygula(this);
            this.AcceptButton = btnLogin; // Enter'a basınca giriş yapar

            
           
            // btnLogin.Click += btnLogin_Click; 
            // btnGoRegister.Click += btnGoRegister_Click;
        }


        /* HOCAM DİKKAT: 
    Projeyi kendi bilgisayarınızda çalıştırmak için lütfen aşağıdaki "Data Source" kısmını 
    kendi SQL Server sunucu adınızla değiştiriniz.
    Örnek: Data Source=.;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True
*/

        // Mevcut Bağlantı Adresi:
        SqlConnection baglanti = new SqlConnection(@"Data Source=ERAY\SQLEXPRESS;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True");
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Boşluk kontrolü
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş olamaz.");
                return;
            }

            

            try
            {
                baglanti.Open();

                // 2. ADIM: Yeni Tablo ve Kolon İsimlerine Göre Sorgu
                // Tablo: Tbl_Kullanicilar 
                // Kolonlar: KullaniciAdi, Sifre
                string sorgu = "SELECT KullaniciID FROM Tbl_Kullanicilar WHERE KullaniciAdi=@u AND Sifre=@p";

                SqlCommand komut = new SqlCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("@u", username);
                komut.Parameters.AddWithValue("@p", password); 

                object result = komut.ExecuteScalar();

                // Sonuç kontrolü
                if (result == null || result == DBNull.Value)
                {
                    MessageBox.Show("Hatalı kullanıcı adı veya şifre.");
                    return;
                }

                int userId = Convert.ToInt32(result);

                // Giriş Başarılı!
                MessageBox.Show("Giriş Başarılı! Hoşgeldin " + username);

                // 3. ADIM: Ana Formu Açma
                

                
                Form1 main = new Form1(userId);
                

                main.Show();
                this.Hide(); // Login ekranını gizle

                
                main.FormClosed += (s, args) => Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı Hatası: " + ex.Message);
            }
            finally
            {
                // Bağlantıyı her durumda kapat
                if (baglanti.State == System.Data.ConnectionState.Open)
                    baglanti.Close();
            }
        }

        private void btnGoRegister_Click(object sender, EventArgs e)
        {
            
            RegisterForm frm = new RegisterForm();
            frm.ShowDialog();
        }
    }
}