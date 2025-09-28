using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kütüphane_Otomasyonu
{
    public partial class HomePage : Form
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private void Uyekle_Click(object sender, EventArgs e)
        {
            AddMember git = new AddMember();
            git.Show(); this.Hide();
        }

        private void UyeListele_Click(object sender, EventArgs e)
        {
            memberList git = new memberList();
            git.Show(); this.Hide();
        }

        private void KitapEkle_Click(object sender, EventArgs e)
        {
            AddBook git= new AddBook();
            git.Show(); this.Hide();
        }

        private void KitapListele_Click(object sender, EventArgs e)
        {
            BookList git= new BookList();
            git.Show(); this.Hide();
        }

        private void EmanetVer_Click(object sender, EventArgs e)
        {
            GiveEscrow git = new GiveEscrow();
            git.Show(); this.Hide();
        }

        private void EmanetListele_Click(object sender, EventArgs e)
        {
            EscrowList git = new EscrowList();
            git.ShowDialog();
        }

        private void EscrowReturns_Click(object sender, EventArgs e)
        {
            EscrowReturns git = new EscrowReturns();
            git.Show(); this.Hide();
        }

        private void cezaKayıtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PenaltyRecord git = new PenaltyRecord();
            git.Show();
        }

        private void teslimatGeçmişiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeliveryHistory git = new DeliveryHistory();
            git.Show();
        }
    }
}
