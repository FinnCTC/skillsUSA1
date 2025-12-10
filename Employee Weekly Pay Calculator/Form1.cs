using System.Diagnostics;

namespace Employee_Weekly_Pay_Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        decimal hours = 0.00m;

        decimal hourlyPay = 0.00m;

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Hourly Pay Rate

        private void rdoOne_CheckedChanged(object sender, EventArgs e)
        {
            hourlyPay = 10.00m;
            Debug.WriteLine(hourlyPay);
        }

        private void rdoTwo_CheckedChanged(object sender, EventArgs e)
        {
            hourlyPay = 12.50m;
            Debug.WriteLine(hourlyPay);
        }

        private void rdoThree_CheckedChanged(object sender, EventArgs e)
        {
            hourlyPay = 15.00m;
            Debug.WriteLine(hourlyPay);
        }

        private void rdoFour_CheckedChanged(object sender, EventArgs e)
        {
            hourlyPay = 17.50m;
            Debug.WriteLine(hourlyPay);
        }

        private void rdoFive_CheckedChanged(object sender, EventArgs e)
        {
            hourlyPay = 20.00m;
            Debug.WriteLine(hourlyPay);
        }

        // Confirm
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                if (isValidData())
                {
                    hours = Convert.ToDecimal(txtHoursWorked.Text);
                    decimal grossPay = hours * hourlyPay;
                    if (hours >= 40)
                    {
                        decimal overtime = hours - 40;
                        grossPay += overtime * (hourlyPay * 1.5m);
                    }
                    decimal insurance = grossPay * 0.05m;
                    decimal taxes = grossPay * 0.10m;
                    decimal netPay = grossPay - (insurance + taxes);

                    txtGrossPay.Text = grossPay.ToString("c");
                    txtInsurance.Text = insurance.ToString("c");
                    txtTaxes.Text = taxes.ToString("c");
                    txtNetPay.Text = netPay.ToString("c");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\n" + ex.GetType().ToString() +
                    "\n" + ex.StackTrace, "Exception");
            }
        }

        public bool isValidData()
        {
            bool success = true;
            string errorMessage = "";


            errorMessage += Validator.IsPresent(txtFirstName.Text, "First Name");
            errorMessage += Validator.IsPresent(txtLastName.Text, "Last Name");

            errorMessage += Validator.IsPresent(txtSocialSecurity.Text, "Social Security Number");
            errorMessage += Validator.IsDecimal(txtSocialSecurity.Text, "Social Security Number");
            errorMessage += Validator.IsCorrectLength(txtSocialSecurity.Text.Length, "Social Security Number", 9);

            errorMessage += Validator.IsPresent(txtHoursWorked.Text, "Hours Worked");
            errorMessage += Validator.IsDecimal(txtHoursWorked.Text, "Hours Worked");

            if (errorMessage != "")
            {
                success = false;
                MessageBox.Show(errorMessage, "Entry Error");
            }
            return success;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtSocialSecurity.Clear();
            txtHoursWorked.Clear();
            txtGrossPay.Clear();
            txtInsurance.Clear();
            txtTaxes.Clear();
            txtNetPay.Clear();
        }
    }
}
