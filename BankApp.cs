//using System;

//namespace Day2OOPS
//{
//    // Abstract base class
//    abstract class BankAccount
//    {
//        public int AccountNo { get; set; }
//        public string HolderName { get; set; }
//        public string Mobile { get; set; }
//        public string PAN { get; set; }

//        public BankAccount()
//        {
//            AccountNo = 0;
//            HolderName = string.Empty;
//            Mobile = string.Empty;
//            PAN = string.Empty;
//        }

//        public BankAccount(int accno, string name, string mobile, string pan)
//        {
//            AccountNo = accno;
//            HolderName = name;
//            Mobile = mobile;
//            PAN = pan;
//        }

//        // Virtual method to display common account info
//        public virtual void Display()
//        {
//            Console.WriteLine($"Account No: {AccountNo}");
//            Console.WriteLine($"Holder Name: {HolderName}");
//            Console.WriteLine($"Mobile: {Mobile}");
//            Console.WriteLine($"PAN: {PAN}");
//        }
//    }

//    // Derived SavingsAccount class
//    class SavingsAccount : BankAccount
//    {
//        public int Balance { get; set; }

//        // Static interest rate shared by all savings accounts
//        public static double InterestRate = 6.5;

//        public SavingsAccount() : base()
//        {
//            Balance = 0;
//        }

//        public SavingsAccount(int accno, string name, string mobile, string pan, int balance)
//            : base(accno, name, mobile, pan)
//        {
//            Balance = balance;
//        }

//        // Display method overridden to include savings-specific details
//        public override void Display()
//        {
//            base.Display();
//            Console.WriteLine($"Balance: {Balance}");
//            Console.WriteLine($"Interest Rate: {InterestRate}%");
//            Console.WriteLine("--------------------------------");
//        }
//    }

//    // Main application
//    internal class BankApp
//    {
//        static void Main(string[] args)
//        {
//            // Array of savings accounts
//            SavingsAccount[] savingsAccounts = new SavingsAccount[4];

//            // Creating savings accounts
//            savingsAccounts[0] = new SavingsAccount(1001, "Alice", "9988776655", "PAN001", 5000);
//            savingsAccounts[1] = new SavingsAccount(1002, "Bob", "9876543210", "PAN002", 3000);
//            savingsAccounts[2] = new SavingsAccount(1003, "Charlie", "9123456780", "PAN003", 7000);
//            savingsAccounts[3] = new SavingsAccount(1004, "Diana", "9012345678", "PAN004", 10000);

//            // Display all accounts
//            Console.WriteLine("Savings Account Details:\n");

//            foreach (SavingsAccount account in savingsAccounts)
//            {
//                account.Display();
//            }

//            Console.ReadLine(); // Keep console window open
//        }
//    }
//}


namespace Day2OOPS

{

    abstract class BankApp

    {

        public int AccountNumber { get; set; }

        public string AccountHolder { get; set; }

        public string ContactNumber { get; set; }

        public string PAN { get; set; }

        protected BankApp()

        {

            AccountNumber = -1;

            AccountHolder = "Unknown Holder";

            ContactNumber = "Not Provided";

            PAN = "Not Available";

        }

        protected BankApp(int accNumber, string holder, string contact, string pan)

        {

            AccountNumber = accNumber;

            AccountHolder = holder;

            ContactNumber = contact;

            PAN = pan;

        }

        public override string ToString()

        {

            return $"Acc No: {AccountNumber}, Holder: {AccountHolder}, Contact: {ContactNumber}, PAN: {PAN}";

        }

        public abstract double CalculateInterest();

        public virtual void DisplayAccountCategory()

        {

            Console.WriteLine("General Bank Account");

        }

    }

    class SavingsAccount : BankApp

    {

        public double Balance { get; set; }

        public static double InterestRate = 6.5;

        public SavingsAccount(int accNumber, string holder, string contact, string pan, double initialBalance)

          : base(accNumber, holder, contact, pan)

        {

            Balance = initialBalance;

        }

        public override double CalculateInterest()

        {

            Console.WriteLine("Calculating interest for Savings Account...");

            return Balance * InterestRate / 100;

        }

        public override string ToString()

        {

            return base.ToString() + $", Balance: {Balance}";

        }

        public override void DisplayAccountCategory()

        {

            Console.WriteLine("Savings Account");

        }

    }

    class FixedDepositAccount : BankApp

    {

        public double DepositAmount { get; set; }

        public int DurationMonths { get; set; }

        public static double InterestRate = 7.5;

        public FixedDepositAccount(int accNumber, string holder, string contact, string pan, double deposit, int months)

          : base(accNumber, holder, contact, pan)

        {

            DepositAmount = deposit;

            DurationMonths = months;

        }

        public override double CalculateInterest()

        {

            return DepositAmount * InterestRate / 100;

        }

        public override string ToString()

        {

            return base.ToString() + $", Deposit: {DepositAmount}, Term: {DurationMonths} months";

        }

        public override void DisplayAccountCategory()

        {

            Console.WriteLine("Fixed Deposit Account");

        }

    }

    class Program

    {

        static void Main(string[] args)

        {

            BankApp[] clientAccounts = new BankApp[5];

            clientAccounts[0] = new SavingsAccount(1001, "Alice", "9876543210", "PAN1111", 15000);

            clientAccounts[1] = new SavingsAccount(1002, "Bob", "9876543211", "PAN2222", 20000);

            clientAccounts[2] = new SavingsAccount(1003, "Charlie", "9876543212", "PAN3333", 25000);

            clientAccounts[3] = new FixedDepositAccount(2001, "David", "9876543213", "PAN4444", 50000, 12);

            clientAccounts[4] = new FixedDepositAccount(2002, "Evelin", "9876543214", "PAN5555", 75000, 24);

            foreach (var account in clientAccounts)

            {

                Console.WriteLine(account);

                account.DisplayAccountCategory();

                Console.WriteLine($"Interest Amount: {account.CalculateInterest():F2}\n");

            }

        }

    }

}





































