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
    public partial class GiveEscrow : Form
    {
        readonly SqlConnection con = new SqlConnection("Data Source=Mert3761;Initial Catalog=\"Kütüphane Otomasyonu\";Integrated Security=True;");
        DataSet Daset = new DataSet();
        DataTable TableUyeler = new DataTable();
        DataTable TableKitaplar = new DataTable();
        DataView DataView = new DataView();
        public GiveEscrow()
        {
            InitializeComponent();
        }

        private void Entrust_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                // Kitap emanet verildiğinde stok sayısını azalt
                SqlCommand stokAzaltKomut = new SqlCommand("UPDATE Kitaplar SET Stok_Sayisi = Stok_Sayisi - 1 WHERE Barkod_No = @Barkod_No", con);
                stokAzaltKomut.Parameters.AddWithValue("@Barkod_No", dataGridView2.CurrentRow.Cells["Barkod_No"].Value.ToString());
                stokAzaltKomut.ExecuteNonQuery();

                SqlCommand komut = new SqlCommand("INSERT INTO Emanet_Kitap(id_no,UyeAdi,UyeSoyadi,UyeTel,Email,UyeAdres,Barkod_No,Kitap_Adi,Yazari,Yayinevi,Sayfa_Sayisi,Stok_Sayisi,Raf_No,Verilme_Tarihi,Teslim_Tarihi)" +
                    " VALUES(@id_no,@UyeAdi,@UyeSoyadi,@UyeTel,@Email,@UyeAdres,@Barkod_No,@Kitap_Adi,@Yazari,@Yayinevi,@Sayfa_Sayisi,@Stok_Sayisi,@Raf_No,@Verilme_Tarihi,@Teslim_Tarihi)", con);

                // dataGridView1 ve dataGridView2 kontrollerindeki seçili satırlardan değerleri alır.
                komut.Parameters.AddWithValue("@id_no", dataGridView1.CurrentRow.Cells["id_no"].Value.ToString());
                komut.Parameters.AddWithValue("@UyeAdi", dataGridView1.CurrentRow.Cells["UyeAdi"].Value.ToString());
                komut.Parameters.AddWithValue("@UyeSoyadi", dataGridView1.CurrentRow.Cells["UyeSoyadi"].Value.ToString());
                komut.Parameters.AddWithValue("@UyeTel", dataGridView1.CurrentRow.Cells["UyeTel"].Value.ToString());
                komut.Parameters.AddWithValue("@Email", dataGridView1.CurrentRow.Cells["Email"].Value.ToString());
                komut.Parameters.AddWithValue("@UyeAdres", dataGridView1.CurrentRow.Cells["UyeAdres"].Value.ToString());
                komut.Parameters.AddWithValue("@Barkod_No", dataGridView2.CurrentRow.Cells["Barkod_No"].Value.ToString());
                komut.Parameters.AddWithValue("@Kitap_Adi", dataGridView2.CurrentRow.Cells["Kitap_Adi"].Value.ToString());
                komut.Parameters.AddWithValue("@Yazari", dataGridView2.CurrentRow.Cells["Yazari"].Value.ToString());
                komut.Parameters.AddWithValue("@Yayinevi", dataGridView2.CurrentRow.Cells["Yayinevi"].Value.ToString());
                komut.Parameters.AddWithValue("@Sayfa_Sayisi", dataGridView2.CurrentRow.Cells["Sayfa_Sayisi"].Value.ToString());
                komut.Parameters.AddWithValue("@Stok_Sayisi", dataGridView2.CurrentRow.Cells["Stok_Sayisi"].Value.ToString());
                komut.Parameters.AddWithValue("@Raf_No", dataGridView2.CurrentRow.Cells["Raf_No"].Value.ToString());
                komut.Parameters.AddWithValue("@Verilme_Tarihi", dateTimePicker1.Value.ToString());
                komut.Parameters.AddWithValue("@Teslim_Tarihi", dateTimePicker2.Value.ToString());
                komut.ExecuteNonQuery();

                MessageBox.Show("Kitap emanet işlemi başarılı bir şekilde gerçekleşti.");
                con.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Bilgileri kontrol edin!", "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            HomePage git = new HomePage();
            git.Show();
            this.Close();
        }

        private void GiveEscrow_Load(object sender, EventArgs e)
        {
            con.Open();
            TableUyeler.Clear();
            SqlDataAdapter adrUyeler = new SqlDataAdapter("Select * From Uyeler order by UyeAdi", con);
            adrUyeler.Fill(TableUyeler);
            dataGridView1.DataSource = TableUyeler;
            dataGridView1.Columns["id_no"].HeaderText = "TC Kimlik No";
            dataGridView1.Columns["UyeAdi"].HeaderText = "İsim";
            dataGridView1.Columns["UyeSoyadi"].HeaderText = "Soyisim";
            dataGridView1.Columns["UyeTel"].HeaderText = "Telefon";
            dataGridView1.Columns["UyeAdres"].HeaderText = "Adres";
            TableKitaplar.Clear();
            SqlDataAdapter adrKitaplar = new SqlDataAdapter("Select * From Kitaplar order by Kitap_Adi", con);
            adrKitaplar.Fill(TableKitaplar);
            dataGridView2.DataSource = TableKitaplar;
            dataGridView2.Columns["Barkod_No"].HeaderText = "Barkod No";
            dataGridView2.Columns["Kitap_Adi"].HeaderText = "Kitap Adı";
            dataGridView2.Columns["Yazari"].HeaderText = "Yazarı";
            dataGridView2.Columns["Yayinevi"].HeaderText = "Yayınevi";
            dataGridView2.Columns["Sayfa_Sayisi"].HeaderText = "Sayfa Sayısı";
            dataGridView2.Columns["Stok_Sayisi"].HeaderText = "Stok Sayısı";
            dataGridView2.Columns["Raf_No"].HeaderText = "Raf No";
            con.Close();
        }

        private void TcAra_TextChanged(object sender, EventArgs e)
        {
            DataView = TableUyeler.DefaultView;
            DataView.RowFilter = "id_no LIKE '%" + txtTcAra.Text + "%'";
            dataGridView1.DataSource = DataView;
        }

        private void BarkodAra_TextChanged(object sender, EventArgs e)
        {
            DataView = TableKitaplar.DefaultView;
            DataView.RowFilter = "Barkod_No LIKE '%" + txtBarkodAra.Text + "%'";
            dataGridView2.DataSource = DataView;
        }
    }
}
