
namespace Employee_Weekly_Pay_Calculator
{
    public static class Validator
    {
        public static string IsPresent(string value, string name)
        {
            string msg = "";
            if (value == "")
            {
                msg = name + " is a required field.\n";
            }
            return msg;
        }

        public static string IsDecimal(string value, string name)
        {
            string msg = "";
            if (!Decimal.TryParse(value, out _))
            {
                msg = name + " must be a valid decimal number.\n";
            }
            return msg;
        }

        public static string IsCorrectLength(int value, string name, int length)
        {
            string msg = "";
            if (value != length)
            {
                msg = name + " must be " + length + " characters in length.\n";
            }
            return msg;
        }
    }
}
