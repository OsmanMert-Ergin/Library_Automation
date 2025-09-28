using System;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Windows.Forms;

namespace Kütüphane_Otomasyonu
{
    public partial class EscrowList : Form
    {
        readonly SqlConnection con = new SqlConnection("Data Source=Mert3761;Initial Catalog=\"Kütüphane Otomasyonu\";Integrated Security=True;");
        DataSet Daset = new DataSet();
        public EscrowList()
        {
            InitializeComponent();
        }

        private void EscrowList_Load(object sender, EventArgs e)
        {
            ListEscrow();
            comboBox1.SelectedIndex = 0;
        }

        private void ListEscrow()
        {
            Daset.Clear();
            con.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select * From Emanet_Kitap order by UyeAdi", con);
            adtr.Fill(Daset, "Emanet_Kitap");
            dataGridView1.DataSource = Daset.Tables["Emanet_Kitap"];
            con.Close();
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Daset.Tables.Contains("Emanet_Kitap"))
            {
                Daset.Tables["Emanet_Kitap"].Clear();
                Daset.Tables.Remove("Emanet_Kitap");
            }

            if (comboBox1.SelectedIndex == 0)
            {
                ListEscrow();
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                ListOverdueBooks();
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                ListNonOverdueBooks();
            }
        }

        private void ListOverdueBooks()
        {
            con.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select * From Emanet_Kitap Where Teslim_Tarihi < @Today", con);
            adtr.SelectCommand.Parameters.AddWithValue("@Today", DateTime.Now.Date);
            adtr.Fill(Daset, "Emanet_Kitap");

            DataTable overdueBooks = Daset.Tables["Emanet_Kitap"];
            dataGridView1.DataSource = overdueBooks;

            // Her geciken kitap için e-posta gönder
            foreach (DataRow row in overdueBooks.Rows)
            {
                string email = row["Email"].ToString();
                string uyeAdi = row["UyeAdi"].ToString();
                string kitapAdi = row["Kitap_Adi"].ToString();
                SendLateNoticeEmail(email, uyeAdi, kitapAdi);
            }

            con.Close();
        }

        private void ListNonOverdueBooks()
        {
            con.Open();
            SqlDataAdapter adtr = new SqlDataAdapter("Select * From Emanet_Kitap Where Teslim_Tarihi >= @Today", con);
            adtr.SelectCommand.Parameters.AddWithValue("@Today", DateTime.Now.Date);
            adtr.Fill(Daset, "Emanet_Kitap");
            dataGridView1.DataSource = Daset.Tables["Emanet_Kitap"];
            con.Close();
        }

        private void SendLateNoticeEmail(string email, string uyeAdi, string kitapAdi)
        {
            try
            {
                MailMessage mail = new MailMessage();
                SmtpClient SmtpServer = new SmtpClient("smtp.office365.com");

                mail.From = new MailAddress("mertcsharp@outlook.com"); // Gönderen e-posta adresi
                mail.To.Add(email); // Alıcı e-posta adresi
                mail.Subject = "Gecikmiş Kitap Teslimatı";
                mail.Body = $"Merhaba {uyeAdi},\n\n '{kitapAdi}' Kitabı zamanında teslim etmediğiniz için lütfen en kısa sürede iade ediniz.\n\nTeşekkürler.";

                SmtpServer.Port = 587;
                SmtpServer.Credentials = new System.Net.NetworkCredential("mertcsharp@outlook.com", "882677TT"); // Gönderen e-posta adresi ve şifresi
                SmtpServer.EnableSsl = true;

                SmtpServer.Send(mail);
                MessageBox.Show("Geç teslimat bildirimi e-posta olarak gönderildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"E-posta gönderme hatası: {ex.Message}");
            }
        }
    }
}
