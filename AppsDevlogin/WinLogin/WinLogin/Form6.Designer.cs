namespace WinLogin
{
    partial class frmCustomerPreview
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
            this.lblNameTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblCountryTitle = new System.Windows.Forms.Label();
            this.lblCountry = new System.Windows.Forms.Label();
            this.lblGenderTitle = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblHobbyTitle = new System.Windows.Forms.Label();
            this.lblHobby = new System.Windows.Forms.Label();
            this.lblStatusTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(370, 65);

            // lblTitle
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Text = "Preview Customer";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Row 1 — Customer Name
            this.lblNameTitle.AutoSize = true;
            this.lblNameTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNameTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblNameTitle.Location = new System.Drawing.Point(30, 88);
            this.lblNameTitle.Text = "Customer Name";

            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblName.Location = new System.Drawing.Point(185, 88);
            this.lblName.Name = "lblName";
            this.lblName.Text = "";

            // Row 2 — Country Name
            this.lblCountryTitle.AutoSize = true;
            this.lblCountryTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCountryTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblCountryTitle.Location = new System.Drawing.Point(30, 123);
            this.lblCountryTitle.Text = "Country Name";

            this.lblCountry.AutoSize = true;
            this.lblCountry.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCountry.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblCountry.Location = new System.Drawing.Point(185, 123);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Text = "";

            // Row 3 — Sex
            this.lblGenderTitle.AutoSize = true;
            this.lblGenderTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGenderTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblGenderTitle.Location = new System.Drawing.Point(30, 158);
            this.lblGenderTitle.Text = "Sex";

            this.lblGender.AutoSize = true;
            this.lblGender.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGender.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblGender.Location = new System.Drawing.Point(185, 158);
            this.lblGender.Name = "lblGender";
            this.lblGender.Text = "";

            // Row 4 — Hobbies
            this.lblHobbyTitle.AutoSize = true;
            this.lblHobbyTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHobbyTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblHobbyTitle.Location = new System.Drawing.Point(30, 193);
            this.lblHobbyTitle.Text = "Hobbies";

            this.lblHobby.AutoSize = true;
            this.lblHobby.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblHobby.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblHobby.Location = new System.Drawing.Point(185, 193);
            this.lblHobby.Name = "lblHobby";
            this.lblHobby.Text = "";

            // Row 5 — Status
            this.lblStatusTitle.AutoSize = true;
            this.lblStatusTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatusTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblStatusTitle.Location = new System.Drawing.Point(30, 228);
            this.lblStatusTitle.Text = "Status";

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblStatus.Location = new System.Drawing.Point(185, 228);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "";

            // frmCustomerPreview
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(370, 275);
            this.Controls.Add(this.lblNameTitle);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblCountryTitle);
            this.Controls.Add(this.lblCountry);
            this.Controls.Add(this.lblGenderTitle);
            this.Controls.Add(this.lblGender);
            this.Controls.Add(this.lblHobbyTitle);
            this.Controls.Add(this.lblHobby);
            this.Controls.Add(this.lblStatusTitle);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmCustomerPreview";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Preview Customer";
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblNameTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblCountryTitle;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.Label lblGenderTitle;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblHobbyTitle;
        private System.Windows.Forms.Label lblHobby;
        private System.Windows.Forms.Label lblStatusTitle;
        private System.Windows.Forms.Label lblStatus;
    }
}
