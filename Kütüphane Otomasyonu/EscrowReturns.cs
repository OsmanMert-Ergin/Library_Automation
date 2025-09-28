using System;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Windows.Forms;

namespace Kütüphane_Otomasyonu
{
    public partial class EscrowReturns : Form
    {
        readonly SqlConnection con = new SqlConnection("Data Source=Mert3761;Initial Catalog=\"Kütüphane Otomasyonu\";Integrated Security=True;");
        DataSet Daset = new DataSet();
        DataTable Table = new DataTable();
        DataView DataView = new DataView();

        public EscrowReturns()
        {
            InitializeComponent();
        }

        private void ListEscrow()
        {
            con.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select * From Emanet_Kitap", con);
            adtr.Fill(Daset, "Emanet_Kitap");
            dataGridView1.DataSource = Daset.Tables["Emanet_Kitap"];
            con.Close();
        }

        private void TakeDelivery_Click(object sender, EventArgs e)
        {
            con.Open();

            try
            {
                // Geç teslim cezasını hesaplamak için gerekli verileri alalım
                DateTime dueDate = Convert.ToDateTime(dataGridView1.CurrentRow.Cells["Teslim_Tarihi"].Value);
                DateTime returnDate = DateTime.Now;
                decimal dailyFee;
                if (!decimal.TryParse(txtCezaTutari.Text, out dailyFee))
                {
                    MessageBox.Show("Lütfen geçerli bir ceza tutarı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    con.Close();
                    return;
                }

                // Ceza hesapla
                decimal lateFee = CalculateLateFee(dueDate, returnDate, dailyFee);

                // Kullanıcıya ceza bilgisi göster
                if (lateFee > 0)
                {
                    MessageBox.Show($"Kitap geç teslim edildi. Toplam ceza: {lateFee:C2}", "Geç Teslimat", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    // Ceza bilgisini e-posta olarak gönder
                    SendLateFeeEmail(dataGridView1.CurrentRow.Cells["Email"].Value.ToString(), lateFee);

                    SqlCommand cezaKomut = new SqlCommand("INSERT INTO Ceza_Kayit (id_no, Barkod_No, CezaTutari, CezaTarihi) VALUES (@id_no, @Barkod_No, @CezaTutari, @CezaTarihi)", con);
                    cezaKomut.Parameters.AddWithValue("@id_no", dataGridView1.CurrentRow.Cells["id_no"].Value.ToString());
                    cezaKomut.Parameters.AddWithValue("@Barkod_No", dataGridView1.CurrentRow.Cells["Barkod_No"].Value.ToString());
                    cezaKomut.Parameters.AddWithValue("@CezaTutari", lateFee);
                    cezaKomut.Parameters.AddWithValue("@CezaTarihi", DateTime.Now);
                    cezaKomut.ExecuteNonQuery();

                    // Teslimat geçmişini kaydet
                    SqlCommand teslimatKomut = new SqlCommand("INSERT INTO TeslimatGeçmişi (UyeID, KitapID, TeslimTarihi, TeslimDurumu) VALUES (@UyeID, @KitapID, @TeslimTarihi, @TeslimDurumu)", con);
                    teslimatKomut.Parameters.AddWithValue("@UyeID", dataGridView1.CurrentRow.Cells["id_no"].Value.ToString()); // UyeID yerine id_no kullandım
                    teslimatKomut.Parameters.AddWithValue("@KitapID", dataGridView1.CurrentRow.Cells["Barkod_No"].Value.ToString()); // KitapID yerine Barkod_No kullandım
                    teslimatKomut.Parameters.AddWithValue("@TeslimTarihi", DateTime.Now);
                    teslimatKomut.Parameters.AddWithValue("@TeslimDurumu", "Geç Teslim");
                    teslimatKomut.ExecuteNonQuery();

                    // Teslimat geçmişine kaydedilen teslimatların sayısını kontrol et
                    SqlCommand kontrolKomut = new SqlCommand("SELECT COUNT(*) FROM TeslimatGeçmişi WHERE UyeID=@UyeID AND TeslimDurumu='Geç Teslim'", con);
                    kontrolKomut.Parameters.AddWithValue("@UyeID", dataGridView1.CurrentRow.Cells["id_no"].Value.ToString());
                    int gecTeslimSayisi = Convert.ToInt32(kontrolKomut.ExecuteScalar());

                    // Eğer üyenin 3 defa geç teslim ettiği varsa, kaydını sil
                    if (gecTeslimSayisi >= 3)
                    {
                        SqlCommand uyeSilKomut = new SqlCommand("DELETE FROM Uyeler WHERE id_no=@UyeID", con); // UyeID yerine id_no kullandım
                        uyeSilKomut.Parameters.AddWithValue("@UyeID", dataGridView1.CurrentRow.Cells["id_no"].Value.ToString());
                        uyeSilKomut.ExecuteNonQuery();
                    }
                }

                // Emanet kaydını sil
                SqlCommand komut = new SqlCommand("Delete from Emanet_Kitap where id_no=@id_no and Barkod_No=@Barkod_No", con);
                komut.Parameters.AddWithValue("@id_no", dataGridView1.CurrentRow.Cells["id_no"].Value.ToString());
                komut.Parameters.AddWithValue("@Barkod_No", dataGridView1.CurrentRow.Cells["Barkod_No"].Value.ToString());
                komut.ExecuteNonQuery();

                // Kitap stok sayısını güncelle
                SqlCommand komut2 = new SqlCommand("Update Kitaplar Set Stok_Sayisi=Stok_Sayisi+1 Where Barkod_No=@Barkod_No", con);
                komut2.Parameters.AddWithValue("@Barkod_No", dataGridView1.CurrentRow.Cells["Barkod_No"].Value.ToString());
                komut2.ExecuteNonQuery();

                // DataGridView'i güncelle
                Table.Clear();
                SqlDataAdapter adapter = new SqlDataAdapter("select * from Emanet_Kitap order by UyeAdi", con);
                adapter.Fill(Table);
                dataGridView1.DataSource = Table;

                MessageBox.Show("Kitap iadesi başarılı bir şekilde gerçekleşti.");
                con.Close();
                Table.Clear();
                adapter.Fill(Table);
                dataGridView1.DataSource = Table;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                con.Close();
            }
        }

        private void SendLateFeeEmail(string email, decimal lateFee)
        {
            try
            {
                MailMessage mail = new MailMessage();
                SmtpClient SmtpServer = new SmtpClient();
                SmtpServer.Credentials = new System.Net.NetworkCredential("mertcsharp@outlook.com", "882677TT");
                SmtpServer.Port = 587;
                SmtpServer.Host = "smtp.office365.com";
                SmtpServer.EnableSsl = true;
                mail.From = new MailAddress("mertcsharp@outlook.com"); // Gönderen e-posta adresi
                mail.To.Add(email); // Alıcı e-posta adresi
                mail.Subject = "Ceza Bilgisi";
                mail.Body = $"Merhaba {dataGridView1.CurrentRow.Cells["UyeAdi"].Value.ToString()},\n\nKitabı '{dataGridView1.CurrentRow.Cells["Kitap_Adi"].Value.ToString()}' geç teslim ettiğiniz için ceza ödemeniz gerekmektedir. Toplam ceza miktarı: {lateFee:C2}\n\nTeşekkürler.";
                SmtpServer.Send(mail);
                MessageBox.Show("Ceza bilgisi e-posta olarak gönderildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"E-posta gönderme hatası: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            HomePage git = new HomePage();
            git.Show();
            this.Close();
        }

        private void EscrowReturns_Load(object sender, EventArgs e)
        {
            con.Open();
            Table.Clear();
            SqlDataAdapter adtr = new SqlDataAdapter("select * from Emanet_Kitap order by UyeAdi", con);
            adtr.Fill(Table);
            dataGridView1.DataSource = Table;
            dataGridView1.Columns["id_no"].HeaderText = "TC Kimlik No";
            dataGridView1.Columns["UyeAdi"].HeaderText = "İsim";
            dataGridView1.Columns["UyeSoyadi"].HeaderText = "Soyisim";
            dataGridView1.Columns["UyeTel"].HeaderText = "Telefon";
            dataGridView1.Columns["UyeAdres"].HeaderText = "Adres";
            dataGridView1.Columns["Barkod_No"].HeaderText = "Barkod No";
            dataGridView1.Columns["Kitap_Adi"].HeaderText = "Kitap Adı";
            dataGridView1.Columns["Yazari"].HeaderText = "Yazarı";
            dataGridView1.Columns["Yayinevi"].HeaderText = "Yayınevi";
            dataGridView1.Columns["Sayfa_Sayisi"].HeaderText = "Sayfa Sayısı";
            dataGridView1.Columns["Stok_Sayisi"].HeaderText = "Stok Sayısı";
            dataGridView1.Columns["Raf_No"].HeaderText = "Raf No";
            dataGridView1.Columns["Verilme_Tarihi"].HeaderText = "Verilme Tarihi";
            dataGridView1.Columns["Teslim_Tarihi"].HeaderText = "Teslim Tarihi";
            con.Close();
            ListEscrow();
        }

        private void TcKimlikAra_TextChanged(object sender, EventArgs e)
        {
            DataView = Table.DefaultView;
            DataView.RowFilter = "id_no LIKE '%" + txtTcKimlikAra.Text + "%'";
            dataGridView1.DataSource = DataView;
        }

        private void BarkodAra_TextChanged(object sender, EventArgs e)
        {
            DataView = Table.DefaultView;
            DataView.RowFilter = "Barkod_No LIKE '%" + txtBarkodAra.Text + "%'";
            dataGridView1.DataSource = DataView;
        }

        private decimal CalculateLateFee(DateTime dueDate, DateTime returnDate, decimal dailyFee)
        {
            int lateDays = (returnDate - dueDate).Days;
            if (lateDays > 0)
            {
                return lateDays * dailyFee;
            }
            return 0;
        }
    }
}
