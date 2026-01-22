using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MovieMate1
{
    public partial class AddMovieForm : Form
    {
        public AddMovieForm()
        {
            InitializeComponent();
            Temalar.Uygula(this);

            // Olayları Bağla
            btnSave.Click += new EventHandler(btnSave_Click);
            btnCancel.Click += new EventHandler(btnCancel_Click);

            // Verileri Yükle
            YonetmenleriYukle();
            TurleriYukle();
        }

        void YonetmenleriYukle()
        {
            try
            {
                DataTable dt = Db.GetTable("SELECT YonetmenID, AdSoyad FROM Tbl_Yonetmenler ORDER BY AdSoyad");
                if (cmbYonetmen != null)
                {
                    cmbYonetmen.DisplayMember = "AdSoyad";
                    cmbYonetmen.ValueMember = "YonetmenID";
                    cmbYonetmen.DataSource = dt;
                    cmbYonetmen.SelectedIndex = -1;
                    cmbYonetmen.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    cmbYonetmen.AutoCompleteSource = AutoCompleteSource.ListItems;
                }
            }
            catch { }
        }

        void TurleriYukle()
        {
            try
            {
                if (clbTurler != null)
                {
                    DataTable dt = Db.GetTable("SELECT TurID, TurAdi FROM Tbl_Turler ORDER BY TurAdi");
                    ((ListBox)clbTurler).DataSource = dt;
                    ((ListBox)clbTurler).DisplayMember = "TurAdi";
                    ((ListBox)clbTurler).ValueMember = "TurID";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Türler yüklenemedi: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string directorName = cmbYonetmen.Text.Trim();

            if (string.IsNullOrWhiteSpace(title)) { MessageBox.Show("Film adı girmelisin."); return; }
            if (string.IsNullOrWhiteSpace(directorName)) { MessageBox.Show("Yönetmen girmelisin."); return; }
            if (!int.TryParse(txtYear.Text, out int yil)) { MessageBox.Show("Yıl sayısal olmalı."); return; }

            try
            {
                // 1. YÖNETMEN İŞLEMLERİ
                int yonetmenId = 0;
                if (cmbYonetmen.SelectedValue != null && cmbYonetmen.SelectedValue is int)
                {
                    yonetmenId = (int)cmbYonetmen.SelectedValue;
                }
                else
                {
                    object varolanId = Db.Scalar("SELECT YonetmenID FROM Tbl_Yonetmenler WHERE AdSoyad=@ad", new SqlParameter("@ad", directorName));
                    if (varolanId != null) yonetmenId = Convert.ToInt32(varolanId);
                    else
                    {
                        object yeniId = Db.Scalar("INSERT INTO Tbl_Yonetmenler (AdSoyad) VALUES (@ad); SELECT SCOPE_IDENTITY();", new SqlParameter("@ad", directorName));
                        yonetmenId = Convert.ToInt32(yeniId);
                    }
                }

                // 2. FİLM KAYDI
                object filmVarMi = Db.Scalar("SELECT COUNT(*) FROM Tbl_Filmler WHERE FilmAdi=@ad AND YEAR(VizyonTarihi)=@yil",
                    new SqlParameter("@ad", title), new SqlParameter("@yil", yil));

                if (Convert.ToInt32(filmVarMi) > 0) { MessageBox.Show("Bu film zaten ekli!"); return; }

                DateTime tarih = new DateTime(yil, 1, 1);

                string filmEkleSql = @"INSERT INTO Tbl_Filmler (FilmAdi, VizyonTarihi, Ozet, YonetmenID, SureDakika, IMDBPuan) 
                                       VALUES (@ad, @tarih, @ozet, @yid, 120, 0);
                                       SELECT SCOPE_IDENTITY();";

                object yeniFilmIdObj = Db.Scalar(filmEkleSql,
                    new SqlParameter("@ad", title),
                    new SqlParameter("@tarih", tarih),
                    new SqlParameter("@ozet", txtSummary.Text),
                    new SqlParameter("@yid", yonetmenId)
                );

                int yeniFilmId = Convert.ToInt32(yeniFilmIdObj);

                // 3. TÜRLERİ KAYDETME
                foreach (object item in clbTurler.CheckedItems)
                {
                    DataRowView row = item as DataRowView;
                    int turId = Convert.ToInt32(row["TurID"]);

                    Db.Execute("INSERT INTO Tbl_FilmTurleri (FilmID, TurID) VALUES (@fid, @tid)",
                        new SqlParameter("@fid", yeniFilmId),
                        new SqlParameter("@tid", turId));
                }

                MessageBox.Show("Film ve Türleri Başarıyla Eklendi! 🎉");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt Hatası: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) => this.Close();

        
        private void label4_Click(object sender, EventArgs e) { }
        private void clbTurler_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void AddMovieForm_Load(object sender, EventArgs e) { }
    }
}