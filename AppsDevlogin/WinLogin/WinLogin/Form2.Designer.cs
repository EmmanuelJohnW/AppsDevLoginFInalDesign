namespace WinLogin
{
    partial class frmMain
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.exercisesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exercise1BAgsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exercise2ConvertToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exercise3CustomerDataEntryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();

            // menuStrip1
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.exercisesToolStripMenuItem,
                this.exitToolStripMenuItem });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(524, 26);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";

            // exercisesToolStripMenuItem
            this.exercisesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.exercise1BAgsToolStripMenuItem,
                this.exercise2ConvertToolStripMenuItem,
                this.exercise3CustomerDataEntryToolStripMenuItem });
            this.exercisesToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.exercisesToolStripMenuItem.Name = "exercisesToolStripMenuItem";
            this.exercisesToolStripMenuItem.Text = "Exercises";

            // exercise1BAgsToolStripMenuItem
            this.exercise1BAgsToolStripMenuItem.Name = "exercise1BAgsToolStripMenuItem";
            this.exercise1BAgsToolStripMenuItem.Text = "Exercise 1: Bags";
            this.exercise1BAgsToolStripMenuItem.Click += new System.EventHandler(this.exercise1BAgsToolStripMenuItem_Click);

            // exercise2ConvertToolStripMenuItem
            this.exercise2ConvertToolStripMenuItem.Name = "exercise2ConvertToolStripMenuItem";
            this.exercise2ConvertToolStripMenuItem.Text = "Exercise 2: Convert";
            this.exercise2ConvertToolStripMenuItem.Click += new System.EventHandler(this.exercise2ConvertToolStripMenuItem_Click);

            // exercise3CustomerDataEntryToolStripMenuItem
            this.exercise3CustomerDataEntryToolStripMenuItem.Name = "exercise3CustomerDataEntryToolStripMenuItem";
            this.exercise3CustomerDataEntryToolStripMenuItem.Text = "Exercise 3: Customer Data Entry";
            this.exercise3CustomerDataEntryToolStripMenuItem.Click += new System.EventHandler(this.exercise3CustomerDataEntryToolStripMenuItem_Click);

            // exitToolStripMenuItem
            this.exitToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);

            // lblWelcome
            this.lblWelcome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.lblWelcome.Text = "Select an exercise from the Exercises menu above.";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // frmMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(524, 380);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Projects";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem exercisesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exercise1BAgsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exercise2ConvertToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exercise3CustomerDataEntryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.Label lblWelcome;
    }
}
