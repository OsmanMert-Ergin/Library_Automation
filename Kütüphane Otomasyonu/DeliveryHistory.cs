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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Kütüphane_Otomasyonu
{
    public partial class DeliveryHistory : Form
    {
        readonly SqlConnection con = new SqlConnection("Data Source=Mert3761;Initial Catalog=\"Kütüphane Otomasyonu\";Integrated Security=True;");

        public DeliveryHistory()
        {
            InitializeComponent();
        }

        private void DeliveryHistory_Load(object sender, EventArgs e)
        {
            listView1.Items.Clear(); // ListView'i temizle

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM TeslimatGeçmişi", con);
                SqlDataReader rdr = cmd.ExecuteReader();

                while (rdr.Read())
                {
                    ListViewItem item = new ListViewItem(rdr["TeslimatID"].ToString());
                    item.SubItems.Add(rdr["UyeID"].ToString());
                    item.SubItems.Add(rdr["KitapID"].ToString());
                    item.SubItems.Add(Convert.ToDateTime(rdr["TeslimTarihi"]).ToShortDateString()); // Tarih formatını ayarlayabilirsiniz
                    item.SubItems.Add(rdr["TeslimDurumu"].ToString());
                    listView1.Items.Add(item);
                }
                rdr.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Teslimat geçmişi alınırken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
