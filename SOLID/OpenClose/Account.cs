public class Account
{
    public string AccountNumber { get; set; }
    public decimal Balance { get; set; }

    public Account(string accountNumber, decimal balance)
    {
        AccountNumber = accountNumber;
        Balance = balance;
    }

    public void Deposit(decimal amount)
    {
        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= Balance)
        {
            Balance -= amount;
        }
        else
        {
            throw new InvalidOperationException("Insufficient funds.");
        }
    }
// This violates the Open/Close principle because the the CalculateInterest gets modified whenever a new account type is added. To adhere to the principle, we should create an interface IInterestCalculator and implement it for each account type, allowing us to add new account types without modifying the existing code.
    // public int CalculateInterest(string accountType)
    // {
    //     // Logic to calculate interest based on balance and other factors
    //     // This is just a placeholder implementation
    //     if (accountType == "Savings")
    //     {
    //         return (int)(Balance * 0.05); // 5% interest for savings accounts
    //     }
    //     else if (accountType == "Current")
    //     {
    //         return (int)(Balance * 0.02); // 2% interest for current accounts
    //     }
    //     else
    //     {
    //         throw new ArgumentException("Invalid account type.");
    //     }
    // }
}

public interface IInterestCalculator{
    int CalculateInterest(Account account);
}

public class SavingsAccountInterestCalculator: IInterestCalculator
{
    public int CalculateInterest(Account account)
    {
        // Logic to calculate interest for savings accounts
        return (int)(account.Balance * 0.05); // 5% interest for savings accounts
    }
}

public class CurrentAccountInterestCalculator: IInterestCalculator
{
    public int CalculateInterest(Account account)
    {
        // Logic to calculate interest for current accounts
        return (int)(account.Balance * 0.02); // 2% interest for current accounts
    }
}