using System;
using System.Windows.Forms;

namespace WinLogin
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void exercise1BAgsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 bags = new Form3();
            bags.ShowDialog();
        }

        private void exercise2ConvertToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 convert = new Form4();
            convert.ShowDialog();
        }

        private void exercise3CustomerDataEntryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCustomerDataEntry customerEntry = new frmCustomerDataEntry();
            customerEntry.ShowDialog();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Environment.Exit(1);
        }
    }
}
