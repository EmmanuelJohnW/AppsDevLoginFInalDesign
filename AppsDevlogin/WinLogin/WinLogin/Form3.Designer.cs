namespace WinLogin
{
    partial class Form3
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
            this.lblBagsOrdered = new System.Windows.Forms.Label();
            this.txtBags = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.grpBoxes = new System.Windows.Forms.GroupBox();
            this.lblLargeTitle = new System.Windows.Forms.Label();
            this.lblLarge = new System.Windows.Forms.Label();
            this.lblMediumTitle = new System.Windows.Forms.Label();
            this.lblMedium = new System.Windows.Forms.Label();
            this.lblSmallTitle = new System.Windows.Forms.Label();
            this.lblSmall = new System.Windows.Forms.Label();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.grpBoxes.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(440, 65);

            // lblTitle
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Text = "Exercise 1 — Bags";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblBagsOrdered
            this.lblBagsOrdered.AutoSize = true;
            this.lblBagsOrdered.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBagsOrdered.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblBagsOrdered.Location = new System.Drawing.Point(35, 90);
            this.lblBagsOrdered.Text = "Number of Bags Ordered:";

            // txtBags
            this.txtBags.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBags.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBags.Location = new System.Drawing.Point(240, 87);
            this.txtBags.Name = "txtBags";
            this.txtBags.Size = new System.Drawing.Size(130, 25);

            // btnCalculate
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalculate.Location = new System.Drawing.Point(240, 122);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(130, 33);
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);

            // grpBoxes
            this.grpBoxes.Controls.Add(this.lblLargeTitle);
            this.grpBoxes.Controls.Add(this.lblLarge);
            this.grpBoxes.Controls.Add(this.lblMediumTitle);
            this.grpBoxes.Controls.Add(this.lblMedium);
            this.grpBoxes.Controls.Add(this.lblSmallTitle);
            this.grpBoxes.Controls.Add(this.lblSmall);
            this.grpBoxes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpBoxes.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.grpBoxes.Location = new System.Drawing.Point(30, 175);
            this.grpBoxes.Name = "grpBoxes";
            this.grpBoxes.Size = new System.Drawing.Size(380, 105);
            this.grpBoxes.Text = "Boxes Used";

            // lblLargeTitle
            this.lblLargeTitle.AutoSize = true;
            this.lblLargeTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLargeTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblLargeTitle.Location = new System.Drawing.Point(20, 28);
            this.lblLargeTitle.Text = "Large -";

            // lblLarge
            this.lblLarge.AutoSize = true;
            this.lblLarge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLarge.ForeColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.lblLarge.Location = new System.Drawing.Point(130, 28);
            this.lblLarge.Name = "lblLarge";
            this.lblLarge.Text = "-";

            // lblMediumTitle
            this.lblMediumTitle.AutoSize = true;
            this.lblMediumTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMediumTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblMediumTitle.Location = new System.Drawing.Point(20, 55);
            this.lblMediumTitle.Text = "Medium -";

            // lblMedium
            this.lblMedium.AutoSize = true;
            this.lblMedium.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMedium.ForeColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.lblMedium.Location = new System.Drawing.Point(130, 55);
            this.lblMedium.Name = "lblMedium";
            this.lblMedium.Text = "-";

            // lblSmallTitle
            this.lblSmallTitle.AutoSize = true;
            this.lblSmallTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSmallTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblSmallTitle.Location = new System.Drawing.Point(20, 82);
            this.lblSmallTitle.Text = "Small -";

            // lblSmall
            this.lblSmall.AutoSize = true;
            this.lblSmall.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSmall.ForeColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.lblSmall.Location = new System.Drawing.Point(130, 82);
            this.lblSmall.Name = "lblSmall";
            this.lblSmall.Text = "-";

            // lblTotalCost
            this.lblTotalCost.AutoSize = true;
            this.lblTotalCost.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalCost.ForeColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.lblTotalCost.Location = new System.Drawing.Point(30, 300);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Text = "";

            // Form3
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(440, 345);
            this.Controls.Add(this.lblBagsOrdered);
            this.Controls.Add(this.txtBags);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.grpBoxes);
            this.Controls.Add(this.lblTotalCost);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Exercise 1 - Bags";
            this.pnlHeader.ResumeLayout(false);
            this.grpBoxes.ResumeLayout(false);
            this.grpBoxes.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblBagsOrdered;
        private System.Windows.Forms.TextBox txtBags;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.GroupBox grpBoxes;
        private System.Windows.Forms.Label lblLargeTitle;
        private System.Windows.Forms.Label lblLarge;
        private System.Windows.Forms.Label lblMediumTitle;
        private System.Windows.Forms.Label lblMedium;
        private System.Windows.Forms.Label lblSmallTitle;
        private System.Windows.Forms.Label lblSmall;
        private System.Windows.Forms.Label lblTotalCost;
    }
}
