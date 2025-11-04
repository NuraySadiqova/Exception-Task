using System;


public class InvalidDepositException : Exception
{
    public InvalidDepositException(string message) : base(message) { }
}

public class InvalidWithdrawException : Exception
{
    public InvalidWithdrawException(string message) : base(message) { }
}

public class InsufficientFundsException : Exception
{
    public InsufficientFundsException(string message) : base(message) { }
}

public class InvalidOwnerException : Exception
{
    public InvalidOwnerException(string message) : base(message) { }
}

class Program
{
    static void Main()
    {
        try
        {
          
            BankAccount acc = new BankAccount(1, "Nuray Sadiqova", 100);
            acc.ShowBalance();

            acc.Deposit(50);
            acc.ShowBalance();

            acc.Withdraw(30);
            acc.ShowBalance();

         
            try
            {
                acc.Deposit(-10);
            }
            catch (InvalidDepositException ex)
            {
                Console.WriteLine("Xeta: " + ex.Message);
            }

            try
            {
                acc.Withdraw(1000);
            }
            catch (InsufficientFundsException ex)
            {
                Console.WriteLine("Xeta: " + ex.Message);
            }

       
            try
            {
                BankAccount invalidAcc = new BankAccount(2, "");
            }
            catch (InvalidOwnerException ex)
            {
                Console.WriteLine("Xeta: " + ex.Message);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Gözlenilmez xeta: " + ex.Message);
        }
    }
}
