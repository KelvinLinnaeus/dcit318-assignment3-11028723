using System;
using System.Collections.Generic;

namespace FinanceQ1
{
  public readonly record struct Transaction(int Id, DateTime Date, decimal Amount, string Category);

  public interface ITransactionProcessor
  {
    void Process(Transaction transaction);
  }

  public sealed class BankTransferProcessor : ITransactionProcessor
  {
    public void Process(Transaction transaction) =>
        Console.WriteLine($"[BankTransfer] Processing {transaction.Category} of {transaction.Amount:C} dated {transaction.Date:d}.");
  }

  public sealed class MobileMoneyProcessor : ITransactionProcessor
  {
    public void Process(Transaction transaction) =>
        Console.WriteLine($"[MobileMoney] Processing {transaction.Category} of {transaction.Amount:C} dated {transaction.Date:d}.");
  }

  public sealed class CryptoWalletProcessor : ITransactionProcessor
  {
    public void Process(Transaction transaction) =>
        Console.WriteLine($"[CryptoWallet] Processing {transaction.Category} of {transaction.Amount:C} dated {transaction.Date:d}.");
  }

  public class Account
  {
    public string AccountNumber { get; }
    public decimal Balance { get; protected set; }
    public Account(string accountNumber, decimal initialBalance)
    {
      AccountNumber = accountNumber;
      Balance = initialBalance;
    }
    public virtual void ApplyTransaction(Transaction transaction)
    {
      Balance -= transaction.Amount;
      Console.WriteLine($"[Account] Deducted {transaction.Amount:C} for {transaction.Category}. New balance: {Balance:C}");
    }
  }

  public sealed class SavingsAccount : Account
  {
    public SavingsAccount(string accountNumber, decimal initialBalance) : base(accountNumber, initialBalance) { }
    public override void ApplyTransaction(Transaction transaction)
    {
      if (transaction.Amount > Balance)
      {
        Console.WriteLine("Insufficient funds");
        return;
      }
      Balance -= transaction.Amount;
      Console.WriteLine($"[SavingsAccount] {transaction.Category} of {transaction.Amount:C} applied. Updated balance: {Balance:C}");
    }
  }

  public class FinanceApp
  {
    private readonly List<Transaction> _transactions = new();
    public void Run()
    {
      var savings = new SavingsAccount("SA-001", 1000m);
      Console.WriteLine($"Created SavingsAccount {savings.AccountNumber} with initial balance {savings.Balance:C}\n");
      var t1 = new Transaction(1, DateTime.Today, 120.50m, "Groceries");
      var t2 = new Transaction(2, DateTime.Today, 300m, "Utilities");
      var t3 = new Transaction(3, DateTime.Today, 750m, "Entertainment");
      ITransactionProcessor p1 = new MobileMoneyProcessor();
      ITransactionProcessor p2 = new BankTransferProcessor();
      ITransactionProcessor p3 = new CryptoWalletProcessor();
      p1.Process(t1);
      p2.Process(t2);
      p3.Process(t3);
      Console.WriteLine();
      savings.ApplyTransaction(t1);
      savings.ApplyTransaction(t2);
      savings.ApplyTransaction(t3);
      Console.WriteLine();
      _transactions.AddRange(new[] { t1, t2, t3 });
      Console.WriteLine("=== Transaction Log ===");
      foreach (var t in _transactions)
        Console.WriteLine($"#{t.Id}: {t.Category} - {t.Amount:C} on {t.Date:d}");
      Console.WriteLine($"\nFinal Balance: {savings.Balance:C}");
    }
  }

  public static class Program
  {
    public static void Main()
    {
      new FinanceApp().Run();
    }
  }
}
