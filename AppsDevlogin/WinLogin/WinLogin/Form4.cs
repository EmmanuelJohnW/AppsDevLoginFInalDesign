using System;
using System.Windows.Forms;

namespace WinLogin
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            double cm = double.Parse(txtCm.Text);
            int totalInches = (int)Math.Round(cm / 2.54);

            int yards = totalInches / 36;
            int remaining = totalInches % 36;

            int feet = remaining / 12;
            int inches = remaining % 12;

            string feetLabel = feet == 1 ? "feet (foot)" : "feet";
            lblResult.Text = yards + " yards, " + feet + " " + feetLabel + ", " + inches + " inches";
        }
    }
}
