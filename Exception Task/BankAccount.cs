using System;

public class BankAccount
{
    public int Id { get; private set; }
    public string Owner { get; private set; }
    public decimal Balance { get; private set; }

    public BankAccount(int id, string owner, decimal initialBalance = 0)
    {
        if (string.IsNullOrWhiteSpace(owner))
            throw new InvalidOwnerException("Hesab sahibinin adı boş ve ya null ola bilmez!");

        Id = id;
        Owner = owner;
        Balance = initialBalance;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new InvalidDepositException("Yatırılan mebleğ müsbet olmalıdır!");

        Balance += amount;
        Console.WriteLine($"Uğurlu emeliyyat: {amount} AZN hesaba elave edildi.");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new InvalidWithdrawException("Çıxarılacaq mebleg müsbet olmalıdır!");

        if (amount > Balance)
            throw new InsufficientFundsException("Balansda kifayet qeder vesait yoxdur!");

        Balance -= amount;
        Console.WriteLine($"Uğurlu emeliyyat: {amount} AZN hesabdan çıxarıldı.");
    }

    public void ShowBalance()
    {
        Console.WriteLine($"Cari balans: {Balance} AZN");
    }
}
