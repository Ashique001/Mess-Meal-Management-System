namespace MessMealManagement
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            btnReports = new Button();
            btnMeals = new Button();
            btnMarket = new Button();
            btnDeposite = new Button();
            btnMembers = new Button();
            btnDashboard = new Button();
            panelContent = new Panel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            lblTitle = new Label();
            panelHeader = new Panel();
            panelSidebar.SuspendLayout();
            panelContent.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.CornflowerBlue;
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnMeals);
            panelSidebar.Controls.Add(btnMarket);
            panelSidebar.Controls.Add(btnDeposite);
            panelSidebar.Controls.Add(btnMembers);
            panelSidebar.Controls.Add(btnDashboard);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 104);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(250, 675);
            panelSidebar.TabIndex = 2;
            // 
            // btnReports
            // 
            btnReports.Dock = DockStyle.Top;
            btnReports.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReports.Location = new Point(0, 400);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(250, 80);
            btnReports.TabIndex = 6;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = true;
            btnReports.Click += btnReports_Click;
            // 
            // btnMeals
            // 
            btnMeals.Dock = DockStyle.Top;
            btnMeals.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMeals.Location = new Point(0, 320);
            btnMeals.Name = "btnMeals";
            btnMeals.Size = new Size(250, 80);
            btnMeals.TabIndex = 5;
            btnMeals.Text = "Meals";
            btnMeals.UseVisualStyleBackColor = true;
            btnMeals.Click += btnMeals_Click;
            // 
            // btnMarket
            // 
            btnMarket.Dock = DockStyle.Top;
            btnMarket.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMarket.Location = new Point(0, 240);
            btnMarket.Name = "btnMarket";
            btnMarket.Size = new Size(250, 80);
            btnMarket.TabIndex = 4;
            btnMarket.Text = "Market";
            btnMarket.UseVisualStyleBackColor = true;
            btnMarket.Click += btnMarket_Click;
            // 
            // btnDeposite
            // 
            btnDeposite.Dock = DockStyle.Top;
            btnDeposite.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeposite.Location = new Point(0, 160);
            btnDeposite.Name = "btnDeposite";
            btnDeposite.Size = new Size(250, 80);
            btnDeposite.TabIndex = 3;
            btnDeposite.Text = "Deposits";
            btnDeposite.UseVisualStyleBackColor = true;
            btnDeposite.Click += btnDeposite_Click;
            // 
            // btnMembers
            // 
            btnMembers.Dock = DockStyle.Top;
            btnMembers.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMembers.Location = new Point(0, 80);
            btnMembers.Name = "btnMembers";
            btnMembers.Size = new Size(250, 80);
            btnMembers.TabIndex = 1;
            btnMembers.Text = "Members";
            btnMembers.UseVisualStyleBackColor = true;
            btnMembers.Click += btnMembers_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.Dock = DockStyle.Top;
            btnDashboard.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.Location = new Point(0, 0);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(250, 80);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.Khaki;
            panelContent.BackgroundImage = Properties.Resources.wallpaperflare_com_wallpaper__3_;
            panelContent.Controls.Add(label3);
            panelContent.Controls.Add(label2);
            panelContent.Controls.Add(label1);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(250, 104);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(929, 675);
            panelContent.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Comic Sans MS", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(200, 214);
            label3.Name = "label3";
            label3.Size = new Size(479, 55);
            label3.TabIndex = 2;
            label3.Text = "Mess Meal Management";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Comic Sans MS", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(380, 136);
            label2.Name = "label2";
            label2.Size = new Size(84, 55);
            label2.TabIndex = 1;
            label2.Text = "TO";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Comic Sans MS", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(317, 51);
            label1.Name = "label1";
            label1.Size = new Size(230, 56);
            label1.TabIndex = 0;
            label1.Text = "WELCOME";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Cooper Black", 19.8000011F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(450, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(504, 39);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MESS MEAL MANAGEMENT";
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(192, 192, 255);
            panelHeader.BackgroundImage = Properties.Resources.wallpaperflare_com_wallpaper__4_;
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1179, 104);
            panelHeader.TabIndex = 1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1179, 779);
            Controls.Add(panelContent);
            Controls.Add(panelSidebar);
            Controls.Add(panelHeader);
            Name = "MainForm";
            Text = "MainForm";
            panelSidebar.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panelSidebar;
        private Panel panelContent;
        private Button btnMeals;
        private Button btnMarket;
        private Button btnDeposite;
        private Button btnMembers;
        private Button btnDashboard;
        private Button btnReports;
        private Label label2;
        private Label label1;
        private Label label3;
        private Label lblTitle;
        private Panel panelHeader;
    }
}