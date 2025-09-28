using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kütüphane_Otomasyonu
{
    public partial class LogIn : Form
    {
        readonly SqlConnection con = new SqlConnection("Data Source=Mert3761;Initial Catalog=\"Kütüphane Otomasyonu\";Integrated Security=True;");

        public LogIn()
        {
            InitializeComponent();
            textBox2.PasswordChar = '*';
        }

        private void LogIn_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = textBox1.Text;
            string parola = textBox2.Text;

            if (kullaniciAdi == "" || parola == "")
            {
                MessageBox.Show("Lütfen kullanıcı adı ve parolayı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("Select * From Personel WHERE KullaniciAdi = @KullaniciAdi AND Parola = @Parola", con);
                cmd.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                cmd.Parameters.AddWithValue("@Parola", parola);
                SqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    MessageBox.Show("Giriş başarılı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    HomePage git = new HomePage();
                    git.Show(); this.Hide();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya parola yanlış.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş yapılırken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            CreateAccount git = new CreateAccount();
            git.Show(); this.Hide();
        }
    }
}
