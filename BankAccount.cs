namespace ClassesAndObject
{
    public class BankAccount
    {
        public string Owner;
        public double Balance;
        public string AccountNumber;

        public BankAccount(string owner, double initialBalance = 0.00)
        {
            Owner   = owner;
            Balance = initialBalance;
            AccountNumber = GenerateAccountNumber();
        }

        public void Welcome()
        {
            Console.WriteLine($"Welcome {Owner}, your account number is {AccountNumber} and your opening balance is ₦{Balance}.");
        }

        public void Deposit(double amount)
        {
            Balance += amount;
            Console.WriteLine($"{Owner} deposited ₦{amount}. New balance: ₦{Balance}");
        }

        public void Withdraw(double amount)
        {
            if (amount > Balance)
                Console.WriteLine("Insufficient funds!");
            else
            {
                Balance -= amount;
                Console.WriteLine($"{Owner} withdrew ₦{amount}. New balance: ₦{Balance}");
            }
        }

        public void ShowBalance()
        {
            Console.WriteLine($"{Owner}'s balance: ₦{Balance}");
        }

        private string GenerateAccountNumber()
        {
            var rand = new Random();
            return $"00{rand.Next(1001, 9999).ToString()}{rand.Next(1001, 9999).ToString()}";
        }
    }
}