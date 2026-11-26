namespace MessMealManagement
{
    partial class DepositeForm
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
            lblMember = new Label();
            cmbMember = new ComboBox();
            lblDepositeDate = new Label();
            dtpDepositDate = new DateTimePicker();
            lblAmount = new Label();
            txtAmount = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnClear = new Button();
            dgvDeposits = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDeposits).BeginInit();
            SuspendLayout();
            // 
            // lblMember
            // 
            lblMember.AutoSize = true;
            lblMember.Location = new Point(117, 107);
            lblMember.Name = "lblMember";
            lblMember.Size = new Size(68, 20);
            lblMember.TabIndex = 0;
            lblMember.Text = "Member:";
            // 
            // cmbMember
            // 
            cmbMember.FormattingEnabled = true;
            cmbMember.Location = new Point(206, 107);
            cmbMember.Name = "cmbMember";
            cmbMember.Size = new Size(151, 28);
            cmbMember.TabIndex = 1;
            // 
            // lblDepositeDate
            // 
            lblDepositeDate.AutoSize = true;
            lblDepositeDate.Location = new Point(77, 173);
            lblDepositeDate.Name = "lblDepositeDate";
            lblDepositeDate.Size = new Size(108, 20);
            lblDepositeDate.TabIndex = 2;
            lblDepositeDate.Text = "Deposite Date:";
            // 
            // dtpDepositDate
            // 
            dtpDepositDate.Location = new Point(206, 175);
            dtpDepositDate.Name = "dtpDepositDate";
            dtpDepositDate.Size = new Size(250, 27);
            dtpDepositDate.TabIndex = 3;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAmount.Location = new Point(117, 235);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(82, 23);
            lblAmount.TabIndex = 4;
            lblAmount.Text = "Amount:";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(206, 235);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(125, 27);
            txtAmount.TabIndex = 5;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(50, 294);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 40);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(303, 294);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 40);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(178, 294);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 40);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = " Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(455, 294);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 40);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dgvDeposits
            // 
            dgvDeposits.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDeposits.Location = new Point(50, 392);
            dgvDeposits.Name = "dgvDeposits";
            dgvDeposits.RowHeadersWidth = 51;
            dgvDeposits.Size = new Size(552, 188);
            dgvDeposits.TabIndex = 10;
            dgvDeposits.CellClick += dgvDeposits_CellClick;
            // 
            // DepositeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(911, 628);
            Controls.Add(dgvDeposits);
            Controls.Add(btnClear);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(txtAmount);
            Controls.Add(lblAmount);
            Controls.Add(dtpDepositDate);
            Controls.Add(lblDepositeDate);
            Controls.Add(cmbMember);
            Controls.Add(lblMember);
            Name = "DepositeForm";
            Text = "DepositeForm";
            ((System.ComponentModel.ISupportInitialize)dgvDeposits).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMember;
        private ComboBox cmbMember;
        private Label lblDepositeDate;
        private DateTimePicker dtpDepositDate;
        private Label lblAmount;
        private TextBox txtAmount;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnClear;
        private DataGridView dgvDeposits;
    }
}