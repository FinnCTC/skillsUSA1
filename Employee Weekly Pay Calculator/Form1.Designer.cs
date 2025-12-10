namespace Employee_Weekly_Pay_Calculator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblFirstName = new Label();
            lblLastName = new Label();
            lblSocialSecurity = new Label();
            lblHourlyPayRate = new Label();
            lblHoursWorked = new Label();
            rdoOne = new RadioButton();
            rdoTwo = new RadioButton();
            rdoThree = new RadioButton();
            rdoFour = new RadioButton();
            rdoFive = new RadioButton();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtSocialSecurity = new TextBox();
            txtHoursWorked = new TextBox();
            btnConfirm = new Button();
            btnClear = new Button();
            btnExit = new Button();
            txtGrossPay = new TextBox();
            txtInsurance = new TextBox();
            txtTaxes = new TextBox();
            txtNetPay = new TextBox();
            lblGrossPay = new Label();
            lblInsurance = new Label();
            lblTaxes = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(12, 31);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(67, 15);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First Name:";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(12, 73);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(66, 15);
            lblLastName.TabIndex = 1;
            lblLastName.Text = "Last Name:";
            // 
            // lblSocialSecurity
            // 
            lblSocialSecurity.AutoSize = true;
            lblSocialSecurity.Location = new Point(12, 113);
            lblSocialSecurity.Name = "lblSocialSecurity";
            lblSocialSecurity.Size = new Size(133, 15);
            lblSocialSecurity.TabIndex = 2;
            lblSocialSecurity.Text = "Social Security Number:";
            // 
            // lblHourlyPayRate
            // 
            lblHourlyPayRate.AutoSize = true;
            lblHourlyPayRate.Location = new Point(12, 161);
            lblHourlyPayRate.Name = "lblHourlyPayRate";
            lblHourlyPayRate.Size = new Size(94, 15);
            lblHourlyPayRate.TabIndex = 3;
            lblHourlyPayRate.Text = "Hourly Pay Rate:";
            // 
            // lblHoursWorked
            // 
            lblHoursWorked.AutoSize = true;
            lblHoursWorked.Location = new Point(12, 208);
            lblHoursWorked.Name = "lblHoursWorked";
            lblHoursWorked.Size = new Size(86, 15);
            lblHoursWorked.TabIndex = 4;
            lblHoursWorked.Text = "Hours Worked:";
            // 
            // rdoOne
            // 
            rdoOne.AutoSize = true;
            rdoOne.Location = new Point(124, 161);
            rdoOne.Name = "rdoOne";
            rdoOne.Size = new Size(31, 19);
            rdoOne.TabIndex = 5;
            rdoOne.TabStop = true;
            rdoOne.Text = "1";
            rdoOne.UseVisualStyleBackColor = true;
            rdoOne.CheckedChanged += rdoOne_CheckedChanged;
            // 
            // rdoTwo
            // 
            rdoTwo.AutoSize = true;
            rdoTwo.Location = new Point(161, 161);
            rdoTwo.Name = "rdoTwo";
            rdoTwo.Size = new Size(31, 19);
            rdoTwo.TabIndex = 6;
            rdoTwo.TabStop = true;
            rdoTwo.Text = "2";
            rdoTwo.UseVisualStyleBackColor = true;
            rdoTwo.CheckedChanged += rdoTwo_CheckedChanged;
            // 
            // rdoThree
            // 
            rdoThree.AutoSize = true;
            rdoThree.Location = new Point(198, 161);
            rdoThree.Name = "rdoThree";
            rdoThree.Size = new Size(31, 19);
            rdoThree.TabIndex = 7;
            rdoThree.TabStop = true;
            rdoThree.Text = "3";
            rdoThree.UseVisualStyleBackColor = true;
            rdoThree.CheckedChanged += rdoThree_CheckedChanged;
            // 
            // rdoFour
            // 
            rdoFour.AutoSize = true;
            rdoFour.Location = new Point(235, 161);
            rdoFour.Name = "rdoFour";
            rdoFour.Size = new Size(31, 19);
            rdoFour.TabIndex = 8;
            rdoFour.TabStop = true;
            rdoFour.Text = "4";
            rdoFour.UseVisualStyleBackColor = true;
            rdoFour.CheckedChanged += rdoFour_CheckedChanged;
            // 
            // rdoFive
            // 
            rdoFive.AutoSize = true;
            rdoFive.Location = new Point(272, 161);
            rdoFive.Name = "rdoFive";
            rdoFive.Size = new Size(31, 19);
            rdoFive.TabIndex = 9;
            rdoFive.TabStop = true;
            rdoFive.Text = "5";
            rdoFive.UseVisualStyleBackColor = true;
            rdoFive.CheckedChanged += rdoFive_CheckedChanged;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(92, 28);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(100, 23);
            txtFirstName.TabIndex = 10;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(92, 70);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(100, 23);
            txtLastName.TabIndex = 11;
            // 
            // txtSocialSecurity
            // 
            txtSocialSecurity.Location = new Point(161, 110);
            txtSocialSecurity.Name = "txtSocialSecurity";
            txtSocialSecurity.Size = new Size(100, 23);
            txtSocialSecurity.TabIndex = 12;
            // 
            // txtHoursWorked
            // 
            txtHoursWorked.Location = new Point(104, 200);
            txtHoursWorked.Name = "txtHoursWorked";
            txtHoursWorked.Size = new Size(100, 23);
            txtHoursWorked.TabIndex = 13;
            // 
            // btnConfirm
            // 
            btnConfirm.Location = new Point(12, 263);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(75, 23);
            btnConfirm.TabIndex = 14;
            btnConfirm.Text = "Submit";
            btnConfirm.UseCompatibleTextRendering = true;
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(104, 263);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 15;
            btnClear.Text = "Clear";
            btnClear.UseCompatibleTextRendering = true;
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(198, 263);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 16;
            btnExit.Text = "Exit";
            btnExit.UseCompatibleTextRendering = true;
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // txtGrossPay
            // 
            txtGrossPay.Location = new Point(442, 28);
            txtGrossPay.Name = "txtGrossPay";
            txtGrossPay.ReadOnly = true;
            txtGrossPay.Size = new Size(100, 23);
            txtGrossPay.TabIndex = 17;
            // 
            // txtInsurance
            // 
            txtInsurance.Location = new Point(442, 73);
            txtInsurance.Name = "txtInsurance";
            txtInsurance.ReadOnly = true;
            txtInsurance.Size = new Size(100, 23);
            txtInsurance.TabIndex = 18;
            // 
            // txtTaxes
            // 
            txtTaxes.Location = new Point(442, 113);
            txtTaxes.Name = "txtTaxes";
            txtTaxes.ReadOnly = true;
            txtTaxes.Size = new Size(100, 23);
            txtTaxes.TabIndex = 19;
            // 
            // txtNetPay
            // 
            txtNetPay.Location = new Point(442, 153);
            txtNetPay.Name = "txtNetPay";
            txtNetPay.ReadOnly = true;
            txtNetPay.Size = new Size(100, 23);
            txtNetPay.TabIndex = 20;
            // 
            // lblGrossPay
            // 
            lblGrossPay.AutoSize = true;
            lblGrossPay.Location = new Point(334, 36);
            lblGrossPay.Name = "lblGrossPay";
            lblGrossPay.Size = new Size(61, 15);
            lblGrossPay.TabIndex = 21;
            lblGrossPay.Text = "Gross Pay:";
            // 
            // lblInsurance
            // 
            lblInsurance.AutoSize = true;
            lblInsurance.Location = new Point(334, 81);
            lblInsurance.Name = "lblInsurance";
            lblInsurance.Size = new Size(61, 15);
            lblInsurance.TabIndex = 22;
            lblInsurance.Text = "Insurance:";
            // 
            // lblTaxes
            // 
            lblTaxes.AutoSize = true;
            lblTaxes.Location = new Point(334, 121);
            lblTaxes.Name = "lblTaxes";
            lblTaxes.Size = new Size(38, 15);
            lblTaxes.TabIndex = 23;
            lblTaxes.Text = "Taxes:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(334, 161);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 24;
            label1.Text = "Net Pay:";
            // 
            // Form1
            // 
            AcceptButton = btnConfirm;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnExit;
            ClientSize = new Size(631, 298);
            Controls.Add(label1);
            Controls.Add(lblTaxes);
            Controls.Add(lblInsurance);
            Controls.Add(lblGrossPay);
            Controls.Add(txtNetPay);
            Controls.Add(txtTaxes);
            Controls.Add(txtInsurance);
            Controls.Add(txtGrossPay);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnConfirm);
            Controls.Add(txtHoursWorked);
            Controls.Add(txtSocialSecurity);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(rdoFive);
            Controls.Add(rdoFour);
            Controls.Add(rdoThree);
            Controls.Add(rdoTwo);
            Controls.Add(rdoOne);
            Controls.Add(lblHoursWorked);
            Controls.Add(lblHourlyPayRate);
            Controls.Add(lblSocialSecurity);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Name = "Form1";
            Text = "Employee Weekly Pay Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFirstName;
        private Label lblLastName;
        private Label lblSocialSecurity;
        private Label lblHourlyPayRate;
        private Label lblHoursWorked;
        private RadioButton rdoOne;
        private RadioButton rdoTwo;
        private RadioButton rdoThree;
        private RadioButton rdoFour;
        private RadioButton rdoFive;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtSocialSecurity;
        private TextBox txtHoursWorked;
        private Button btnConfirm;
        private Button btnClear;
        private Button btnExit;
        private TextBox txtGrossPay;
        private TextBox txtInsurance;
        private TextBox txtTaxes;
        private TextBox txtNetPay;
        private Label lblGrossPay;
        private Label lblInsurance;
        private Label lblTaxes;
        private Label label1;
    }
}
