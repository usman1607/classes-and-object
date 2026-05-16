namespace ClassesAndObject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Class and Object");
 
            Student student = new Student();
            student.Name = "Ade";
            student.Age = 45;
            student.Score = 78.5;
            student.Subject = "English";
            var introduce = student.Introduction();
            Console.WriteLine("First Student\n"+introduce);
 
            Student student2 = new Student("Usman", 23, 69.4, "Mathematics");
            var introduce2 = student2.Introduction();
            Console.WriteLine("Second Student\n"+introduce2);

            student2.AddScore(10.0);
            introduce2 = student2.Introduction();
            Console.WriteLine("After Score increament...");
            Console.WriteLine("Second Student\n"+introduce2);

            var account = new BankAccount("Mr Gbadamosi Akin", 10000.00);
            account.Welcome();
            account.Withdraw(100000.00);
            account.Withdraw(4000.00);
            account.ShowBalance();

            Console.WriteLine("===============================================");

            var account2 = new BankAccount("Mrs Helen Ben");
            account2.Welcome();
            account2.Withdraw(400.00);
            account2.Deposit(5000.00);
            account2.ShowBalance();            
        }
    }
 
    
}