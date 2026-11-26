namespace MessMealManagement
{
    partial class MealsForm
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
            lblTitle = new Label();
            lblDate = new Label();
            dtpMealDate = new DateTimePicker();
            dgvMeals = new DataGridView();
            lblTotalMeals = new Label();
            btnSaveMeals = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMeals).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(318, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(224, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "DAILY MEAL ENTRY";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDate.Location = new Point(85, 127);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(62, 28);
            lblDate.TabIndex = 1;
            lblDate.Text = "Date:";
            // 
            // dtpMealDate
            // 
            dtpMealDate.Location = new Point(153, 127);
            dtpMealDate.Name = "dtpMealDate";
            dtpMealDate.Size = new Size(250, 27);
            dtpMealDate.TabIndex = 2;
            dtpMealDate.ValueChanged += dtpMealDate_ValueChanged;
            // 
            // dgvMeals
            // 
            dgvMeals.AllowUserToAddRows = false;
            dgvMeals.AllowUserToDeleteRows = false;
            dgvMeals.AllowUserToResizeColumns = false;
            dgvMeals.AllowUserToResizeRows = false;
            dgvMeals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMeals.BackgroundColor = SystemColors.HighlightText;
            dgvMeals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMeals.Location = new Point(85, 212);
            dgvMeals.Name = "dgvMeals";
            dgvMeals.RowHeadersWidth = 51;
            dgvMeals.Size = new Size(578, 254);
            dgvMeals.TabIndex = 3;
            dgvMeals.CellValueChanged += dgvMeals_CellValueChanged_1;
            // 
            // lblTotalMeals
            // 
            lblTotalMeals.AutoSize = true;
            lblTotalMeals.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalMeals.Location = new Point(85, 509);
            lblTotalMeals.Name = "lblTotalMeals";
            lblTotalMeals.Size = new Size(144, 28);
            lblTotalMeals.TabIndex = 4;
            lblTotalMeals.Text = "Total Meals: 0";
            // 
            // btnSaveMeals
            // 
            btnSaveMeals.BackColor = Color.FromArgb(128, 255, 128);
            btnSaveMeals.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveMeals.Location = new Point(544, 509);
            btnSaveMeals.Name = "btnSaveMeals";
            btnSaveMeals.Size = new Size(119, 41);
            btnSaveMeals.TabIndex = 5;
            btnSaveMeals.Text = "Save Meals";
            btnSaveMeals.UseVisualStyleBackColor = false;
            btnSaveMeals.Click += btnSaveMeals_Click;
            // 
            // MealsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(911, 628);
            Controls.Add(btnSaveMeals);
            Controls.Add(lblTotalMeals);
            Controls.Add(dgvMeals);
            Controls.Add(dtpMealDate);
            Controls.Add(lblDate);
            Controls.Add(lblTitle);
            Name = "MealsForm";
            Text = "MealsForm";
            Load += MealsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMeals).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblDate;
        private DateTimePicker dtpMealDate;
        private DataGridView dgvMeals;
        private Label lblTotalMeals;
        private Button btnSaveMeals;
    }
}