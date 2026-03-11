using System;
using System.Windows.Forms;

namespace WinLogin
{
    public partial class frmCustomerDataEntry : Form
    {
        public frmCustomerDataEntry()
        {
            InitializeComponent();
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            string Gender = "", Hobby = "", Status = "";

            if (radioMale.Checked) Gender = "Male";
            else Gender = "Female";

            if (chkReading.Checked && chkPainting.Checked) Hobby = "Reading, Painting";
            else if (chkReading.Checked) Hobby = "Reading";
            else if (chkPainting.Checked) Hobby = "Painting";
            else Hobby = "None";

            if (radioMarried.Checked) Status = "Married";
            else Status = "Unmarried";

            frmCustomerPreview objPreview = new frmCustomerPreview();
            objPreview.SetValues(txtName.Text, cmbCountry.Text, Gender, Hobby, Status);
            objPreview.Show();
        }
    }
}
