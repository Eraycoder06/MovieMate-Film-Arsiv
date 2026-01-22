using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MovieMate1
{
    public class RozetYoneticisi
    {
        /* HOCAM DİKKAT: 
    Projeyi kendi bilgisayarınızda çalıştırmak için lütfen aşağıdaki "Data Source" kısmını 
    kendi SQL Server sunucu adınızla değiştiriniz.
    Örnek: Data Source=.;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True
*/

        // Mevcut Bağlantı Adresi:
        SqlConnection baglanti = new SqlConnection(@"Data Source=ERAY\SQLEXPRESS;Initial Catalog=FilmDegerlendirmeDB;Integrated Security=True");
        public void RozetleriKontrolEt(int userId)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed) baglanti.Open();

                // 1. KONTROL: KAÇ FİLME PUAN VERDİ? (Eleştirmen Rozeti - ID: 2)
                SqlCommand cmdPuan = new SqlCommand("SELECT COUNT(*) FROM Tbl_Puanlar WHERE KullaniciID=@u", baglanti);
                cmdPuan.Parameters.AddWithValue("@u", userId);
                int puanSayisi = Convert.ToInt32(cmdPuan.ExecuteScalar());

                if (puanSayisi >= 5) RozetVer(userId, 2); // 5 Yorum = Rozet ID 2

                // 2. KONTROL: İZLEME LİSTESİNDE KAÇ FİLM VAR? (Maratoncu Rozeti - ID: 3)
                // Ayrıca ilk film için (Acemi Sinefil - ID: 1)
                SqlCommand cmdIzleme = new SqlCommand("SELECT COUNT(*) FROM Tbl_IzlemeListesi WHERE KullaniciID=@u", baglanti);
                cmdIzleme.Parameters.AddWithValue("@u", userId);
                int izlemeSayisi = Convert.ToInt32(cmdIzleme.ExecuteScalar());

                if (izlemeSayisi >= 1) RozetVer(userId, 1); // 1 Film = Rozet ID 1
                if (izlemeSayisi >= 10) RozetVer(userId, 3); // 10 Film = Rozet ID 3

                // 3. KONTROL: TÜR KAŞİFİ (3 Farklı Tür)
                // Bu biraz daha karmaşık bir SQL gerektirir
                string sqlTur = @"SELECT COUNT(DISTINCT FT.TurID) 
                                  FROM Tbl_IzlemeListesi L
                                  JOIN Tbl_FilmTurleri FT ON L.FilmID = FT.FilmID
                                  WHERE L.KullaniciID = @u";
                SqlCommand cmdTur = new SqlCommand(sqlTur, baglanti);
                cmdTur.Parameters.AddWithValue("@u", userId);
                int turSayisi = Convert.ToInt32(cmdTur.ExecuteScalar());

                if (turSayisi >= 3) RozetVer(userId, 4); // 3 Tür = Rozet ID 4

            }
            catch (Exception ex)
            {
                // Arka planda çalıştığı için kullanıcıyı hatayla boğmayalım, loglanabilir.
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void RozetVer(int userId, int rozetId)
        {
            // Önce kullanıcının bu rozeti zaten alıp almadığına bak
            SqlCommand kontrol = new SqlCommand("SELECT COUNT(*) FROM Tbl_KullaniciRozetleri WHERE KullaniciID=@u AND RozetID=@r", baglanti);
            kontrol.Parameters.AddWithValue("@u", userId);
            kontrol.Parameters.AddWithValue("@r", rozetId);
            int varMi = Convert.ToInt32(kontrol.ExecuteScalar());

            if (varMi == 0)
            {
                // Rozet yoksa ver
                SqlCommand ver = new SqlCommand("INSERT INTO Tbl_KullaniciRozetleri (KullaniciID, RozetID) VALUES (@u, @r)", baglanti);
                ver.Parameters.AddWithValue("@u", userId);
                ver.Parameters.AddWithValue("@r", rozetId);
                ver.ExecuteNonQuery();

                // Kullanıcıya Müjdeyi Ver! 🎉
                MessageBox.Show("TEBRİKLER! Yeni bir rozet kazandınız! 🏆\nProfilinizden kontrol edin.", "Başarım Kilidi Açıldı", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
        }
    }
}