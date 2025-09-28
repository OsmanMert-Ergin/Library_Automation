using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kütüphane_Otomasyonu
{
    public partial class CreateAccount : Form
    {
        readonly SqlConnection con = new SqlConnection("Data Source=Mert3761;Initial Catalog=\"Kütüphane Otomasyonu\";Integrated Security=True;");
        public CreateAccount()
        {
            InitializeComponent();
            textBox4.PasswordChar = '*';
        }

        private void Register_Click(object sender, EventArgs e)
        {
            string ad = textBox1.Text;
            string soyad = textBox2.Text;
            string kullaniciAdi = textBox3.Text;
            string parola = textBox4.Text;

            if (ad=="" || soyad=="" || kullaniciAdi=="" || parola=="")
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Personel (Ad, Soyad, KullaniciAdi, Parola) VALUES (@Ad, @Soyad, @KullaniciAdi, @Parola)", con);
                cmd.Parameters.AddWithValue("@Ad", ad);
                cmd.Parameters.AddWithValue("@Soyad", soyad);
                cmd.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                cmd.Parameters.AddWithValue("@Parola", parola);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Hesap başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LogIn git = new LogIn();
                git.Show(); this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hesap oluşturulurken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
