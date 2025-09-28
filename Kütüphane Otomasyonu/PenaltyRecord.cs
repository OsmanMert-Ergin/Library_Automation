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
    public partial class PenaltyRecord : Form
    {
        readonly SqlConnection con = new SqlConnection("Data Source=Mert3761;Initial Catalog=\"Kütüphane Otomasyonu\";Integrated Security=True;");

        public PenaltyRecord()
        {
            InitializeComponent();
        }

        private void PenaltyRecord_Load(object sender, EventArgs e)
        {
            listView1.Items.Clear(); // ListView'i temizle

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Ceza_Kayit", con);
                SqlDataReader rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    ListViewItem item = new ListViewItem(rdr["id_no"].ToString());
                    item.SubItems.Add(rdr["Barkod_No"].ToString());
                    item.SubItems.Add(rdr["CezaTutari"].ToString());
                    item.SubItems.Add(Convert.ToDateTime(rdr["CezaTarihi"]).ToShortDateString()); // Tarih formatını ayarlayabilirsiniz
                    listView1.Items.Add(item);
                }
                rdr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ceza kayıtları alınırken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
