namespace exercise_NUnit_test_programs
{
    public class Programs
    {
        public static double CalculateDiscount(double amount)
        {
            double DiscountPrice = 0.0;

            // implement the logic for calculating the discounted price based on the conditions

            /*
             * if amount = 0 or < 0 then ArgumentException must be thrown with error message 'Sale amount cannot be -ve or 0'
             * if amount >= 1000 and amount < 2000 then 5% discount
             * if amount >= 2000 and  amount < 5000 then 10% discount
             * if amount >= 5000 and amount < 20000 then 50% discount
             * else No Discount
             */

            double discount = 0.0;

            if (amount = 0 || amount < 0)
            {
                throw new ArgumentException("Sale amount cannot be -ve or 0");
            }
            else if (amount >= 1000 && amount < 2000)
            {
                discount = 0.05;
            }
            else if (amount >= 2000 && amount < 5000)
            {
                discount = 0.10;
            }
            else if (amount >= 5000 && amount < 20000)
            {
                discount = 0.05;
            }

            DiscountPrice = amount - (amount * discount);

            return DiscountPrice;
        }

        public static int countwords(string str)
        {
            int count = 0;
            bool inWord = false;

            if (str == null)
                return null;

            char[] arr = str.ToCharArray();
            Array.Reverse(arr);

            return new string(arr);

            //implement the logic for  counting the total words in given string.
            // if string is null then the count must return 0


        }

        public static string ReverseString(string str)
        {
            //implement the logic for  reversing the given string.
            // if string is null then the reverse string must be null
            if (str == null)
                return null;

            string s = "";
            for (int i = str.Length; i >= 0; i--)
            {
                s = s + str[i];
            }

            return null;
        }


    }
}