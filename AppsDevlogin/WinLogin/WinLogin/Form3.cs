using System;
using System.Windows.Forms;

namespace WinLogin
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            int totalBags = int.Parse(txtBags.Text);
            int remaining = totalBags;

            int large = remaining / 20;
            remaining = remaining % 20;

            int medium = remaining / 10;
            remaining = remaining % 10;

            int small = remaining / 5;
            remaining = remaining % 5;

            // leftover bags that don't fill a 5-bag box still need a small box
            if (remaining > 0) small++;

            double totalCost = totalBags * 5.50 + large * 3.00 + medium * 2.50 + small * 2.00;

            lblLarge.Text = large.ToString();
            lblMedium.Text = medium.ToString();
            lblSmall.Text = small.ToString();
            lblTotalCost.Text = "Your total cost is: $" + totalCost.ToString("0.00");
        }
    }
}
