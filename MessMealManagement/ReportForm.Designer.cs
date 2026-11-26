namespace MessMealManagement
{
    partial class ReportForm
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
            pnlMealCalculation = new Panel();
            btnCalculate = new Button();
            dtpTo = new DateTimePicker();
            lblTo = new Label();
            dtpFrom = new DateTimePicker();
            lblFrom = new Label();
            lblTitle = new Label();
            pnlSummar = new Panel();
            lblMealRate = new Label();
            lblMealRateTitle = new Label();
            lblTotalMeals = new Label();
            lblTotalMealsTitle = new Label();
            lblTotalMarketCost = new Label();
            lblTotalMarketCostTitle = new Label();
            dgvReport = new DataGridView();
            pnlMealCalculation.SuspendLayout();
            pnlSummar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // pnlMealCalculation
            // 
            pnlMealCalculation.BackColor = Color.Bisque;
            pnlMealCalculation.Controls.Add(btnCalculate);
            pnlMealCalculation.Controls.Add(dtpTo);
            pnlMealCalculation.Controls.Add(lblTo);
            pnlMealCalculation.Controls.Add(dtpFrom);
            pnlMealCalculation.Controls.Add(lblFrom);
            pnlMealCalculation.Controls.Add(lblTitle);
            pnlMealCalculation.Location = new Point(156, 27);
            pnlMealCalculation.Name = "pnlMealCalculation";
            pnlMealCalculation.Size = new Size(585, 181);
            pnlMealCalculation.TabIndex = 0;
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalculate.Location = new Point(235, 126);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(141, 37);
            btnCalculate.TabIndex = 5;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // dtpTo
            // 
            dtpTo.CustomFormat = "dd-MM-yyyy";
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.Location = new Point(432, 58);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(131, 27);
            dtpTo.TabIndex = 4;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTo.Location = new Point(387, 56);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(39, 28);
            lblTo.TabIndex = 3;
            lblTo.Text = "To:";
            // 
            // dtpFrom
            // 
            dtpFrom.CustomFormat = "dd-MM-yyyy";
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.Location = new Point(104, 58);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(153, 27);
            dtpFrom.TabIndex = 2;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFrom.Location = new Point(33, 58);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(65, 28);
            lblFrom.TabIndex = 1;
            lblFrom.Text = "From:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(231, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(145, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MEAL CALCULATION";
            // 
            // pnlSummar
            // 
            pnlSummar.BackColor = Color.AntiqueWhite;
            pnlSummar.Controls.Add(lblMealRate);
            pnlSummar.Controls.Add(lblMealRateTitle);
            pnlSummar.Controls.Add(lblTotalMeals);
            pnlSummar.Controls.Add(lblTotalMealsTitle);
            pnlSummar.Controls.Add(lblTotalMarketCost);
            pnlSummar.Controls.Add(lblTotalMarketCostTitle);
            pnlSummar.Location = new Point(161, 234);
            pnlSummar.Name = "pnlSummar";
            pnlSummar.Size = new Size(580, 133);
            pnlSummar.TabIndex = 1;
            // 
            // lblMealRate
            // 
            lblMealRate.AutoSize = true;
            lblMealRate.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMealRate.Location = new Point(191, 90);
            lblMealRate.Name = "lblMealRate";
            lblMealRate.Size = new Size(60, 25);
            lblMealRate.TabIndex = 5;
            lblMealRate.Text = "৳0.00";
            // 
            // lblMealRateTitle
            // 
            lblMealRateTitle.AutoSize = true;
            lblMealRateTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMealRateTitle.Location = new Point(86, 90);
            lblMealRateTitle.Name = "lblMealRateTitle";
            lblMealRateTitle.Size = new Size(99, 25);
            lblMealRateTitle.TabIndex = 4;
            lblMealRateTitle.Text = "Meal Rate :";
            // 
            // lblTotalMeals
            // 
            lblTotalMeals.AutoSize = true;
            lblTotalMeals.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalMeals.Location = new Point(191, 58);
            lblTotalMeals.Name = "lblTotalMeals";
            lblTotalMeals.Size = new Size(22, 25);
            lblTotalMeals.TabIndex = 3;
            lblTotalMeals.Text = "0";
            // 
            // lblTotalMealsTitle
            // 
            lblTotalMealsTitle.AutoSize = true;
            lblTotalMealsTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalMealsTitle.Location = new Point(76, 58);
            lblTotalMealsTitle.Name = "lblTotalMealsTitle";
            lblTotalMealsTitle.Size = new Size(109, 25);
            lblTotalMealsTitle.TabIndex = 2;
            lblTotalMealsTitle.Text = "Total Meals :";
            // 
            // lblTotalMarketCost
            // 
            lblTotalMarketCost.AutoSize = true;
            lblTotalMarketCost.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalMarketCost.Location = new Point(191, 26);
            lblTotalMarketCost.Name = "lblTotalMarketCost";
            lblTotalMarketCost.Size = new Size(60, 25);
            lblTotalMarketCost.TabIndex = 1;
            lblTotalMarketCost.Text = "৳0.00";
            // 
            // lblTotalMarketCostTitle
            // 
            lblTotalMarketCostTitle.AutoSize = true;
            lblTotalMarketCostTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalMarketCostTitle.Location = new Point(26, 22);
            lblTotalMarketCostTitle.Name = "lblTotalMarketCostTitle";
            lblTotalMarketCostTitle.Size = new Size(159, 25);
            lblTotalMarketCostTitle.TabIndex = 0;
            lblTotalMarketCostTitle.Text = "Total Market Cost :";
            // 
            // dgvReport
            // 
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = SystemColors.GradientInactiveCaption;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Location = new Point(88, 383);
            dgvReport.Name = "dgvReport";
            dgvReport.RowHeadersWidth = 51;
            dgvReport.Size = new Size(749, 233);
            dgvReport.TabIndex = 2;
            // 
            // ReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(911, 628);
            Controls.Add(dgvReport);
            Controls.Add(pnlSummar);
            Controls.Add(pnlMealCalculation);
            Name = "ReportForm";
            Text = "ReportForm";
            pnlMealCalculation.ResumeLayout(false);
            pnlMealCalculation.PerformLayout();
            pnlSummar.ResumeLayout(false);
            pnlSummar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMealCalculation;
        private Label lblTitle;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Button btnCalculate;
        private Panel pnlSummar;
        private Label lblTotalMarketCostTitle;
        private Label lblTotalMarketCost;
        private Label lblTotalMealsTitle;
        private Label lblTotalMeals;
        private Label lblMealRateTitle;
        private Label lblMealRate;
        private DataGridView dgvReport;
    }
}