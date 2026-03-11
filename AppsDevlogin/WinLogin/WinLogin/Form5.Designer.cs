namespace WinLogin
{
    partial class frmCustomerDataEntry
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCountry = new System.Windows.Forms.Label();
            this.cmbCountry = new System.Windows.Forms.ComboBox();
            this.grpGender = new System.Windows.Forms.GroupBox();
            this.radioMale = new System.Windows.Forms.RadioButton();
            this.radioFemale = new System.Windows.Forms.RadioButton();
            this.lblHobbies = new System.Windows.Forms.Label();
            this.chkReading = new System.Windows.Forms.CheckBox();
            this.chkPainting = new System.Windows.Forms.CheckBox();
            this.grpStatus = new System.Windows.Forms.GroupBox();
            this.radioMarried = new System.Windows.Forms.RadioButton();
            this.radioUnmarried = new System.Windows.Forms.RadioButton();
            this.btnPreview = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpGender.SuspendLayout();
            this.grpStatus.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(430, 65);

            // lblTitle
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Text = "Customer Data Entry Screen";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblName
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblName.Location = new System.Drawing.Point(30, 90);
            this.lblName.Text = "Customer Name";

            // txtName
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtName.Location = new System.Drawing.Point(170, 87);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(210, 25);

            // lblCountry
            this.lblCountry.AutoSize = true;
            this.lblCountry.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCountry.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblCountry.Location = new System.Drawing.Point(30, 130);
            this.lblCountry.Text = "Country";

            // cmbCountry
            this.cmbCountry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCountry.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCountry.Items.AddRange(new object[] { "Bangladesh", "Philippines", "USA", "Japan", "India", "Other" });
            this.cmbCountry.Location = new System.Drawing.Point(170, 127);
            this.cmbCountry.Name = "cmbCountry";
            this.cmbCountry.Size = new System.Drawing.Size(210, 25);
            this.cmbCountry.SelectedIndex = 0;

            // grpGender
            this.grpGender.Controls.Add(this.radioMale);
            this.grpGender.Controls.Add(this.radioFemale);
            this.grpGender.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpGender.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.grpGender.Location = new System.Drawing.Point(25, 165);
            this.grpGender.Name = "grpGender";
            this.grpGender.Size = new System.Drawing.Size(380, 52);
            this.grpGender.Text = "Gender";

            // radioMale
            this.radioMale.AutoSize = true;
            this.radioMale.Checked = true;
            this.radioMale.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.radioMale.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.radioMale.Location = new System.Drawing.Point(20, 22);
            this.radioMale.Name = "radioMale";
            this.radioMale.Text = "Male";

            // radioFemale
            this.radioFemale.AutoSize = true;
            this.radioFemale.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.radioFemale.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.radioFemale.Location = new System.Drawing.Point(130, 22);
            this.radioFemale.Name = "radioFemale";
            this.radioFemale.Text = "Female";

            // lblHobbies
            this.lblHobbies.AutoSize = true;
            this.lblHobbies.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHobbies.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblHobbies.Location = new System.Drawing.Point(30, 233);
            this.lblHobbies.Text = "Hobbies";

            // chkReading
            this.chkReading.AutoSize = true;
            this.chkReading.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkReading.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.chkReading.Location = new System.Drawing.Point(170, 231);
            this.chkReading.Name = "chkReading";
            this.chkReading.Text = "Reading";

            // chkPainting
            this.chkPainting.AutoSize = true;
            this.chkPainting.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkPainting.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.chkPainting.Location = new System.Drawing.Point(270, 231);
            this.chkPainting.Name = "chkPainting";
            this.chkPainting.Text = "Painting";

            // grpStatus
            this.grpStatus.Controls.Add(this.radioMarried);
            this.grpStatus.Controls.Add(this.radioUnmarried);
            this.grpStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpStatus.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.grpStatus.Location = new System.Drawing.Point(25, 258);
            this.grpStatus.Name = "grpStatus";
            this.grpStatus.Size = new System.Drawing.Size(380, 52);
            this.grpStatus.Text = "Status";

            // radioMarried
            this.radioMarried.AutoSize = true;
            this.radioMarried.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.radioMarried.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.radioMarried.Location = new System.Drawing.Point(20, 22);
            this.radioMarried.Name = "radioMarried";
            this.radioMarried.Text = "Married";

            // radioUnmarried
            this.radioUnmarried.AutoSize = true;
            this.radioUnmarried.Checked = true;
            this.radioUnmarried.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.radioUnmarried.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.radioUnmarried.Location = new System.Drawing.Point(130, 22);
            this.radioUnmarried.Name = "radioUnmarried";
            this.radioUnmarried.Text = "Unmarried";

            // btnPreview
            this.btnPreview.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreview.FlatAppearance.BorderSize = 0;
            this.btnPreview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPreview.ForeColor = System.Drawing.Color.White;
            this.btnPreview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreview.Location = new System.Drawing.Point(155, 330);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(120, 35);
            this.btnPreview.Text = "Preview";
            this.btnPreview.UseVisualStyleBackColor = false;
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);

            // frmCustomerDataEntry
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(430, 385);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblCountry);
            this.Controls.Add(this.cmbCountry);
            this.Controls.Add(this.grpGender);
            this.Controls.Add(this.lblHobbies);
            this.Controls.Add(this.chkReading);
            this.Controls.Add(this.chkPainting);
            this.Controls.Add(this.grpStatus);
            this.Controls.Add(this.btnPreview);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmCustomerDataEntry";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Customer Data Entry Screen";
            this.pnlHeader.ResumeLayout(false);
            this.grpGender.ResumeLayout(false);
            this.grpGender.PerformLayout();
            this.grpStatus.ResumeLayout(false);
            this.grpStatus.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.ComboBox cmbCountry;
        private System.Windows.Forms.GroupBox grpGender;
        private System.Windows.Forms.RadioButton radioMale;
        private System.Windows.Forms.RadioButton radioFemale;
        private System.Windows.Forms.Label lblHobbies;
        private System.Windows.Forms.CheckBox chkReading;
        private System.Windows.Forms.CheckBox chkPainting;
        private System.Windows.Forms.GroupBox grpStatus;
        private System.Windows.Forms.RadioButton radioMarried;
        private System.Windows.Forms.RadioButton radioUnmarried;
        private System.Windows.Forms.Button btnPreview;
    }
}
