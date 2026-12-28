using BankAccountApp;

BankAccount ChequeAccount = new BankAccount("CHK-1001", "Emmanuel", "2500.00m");

BankAccount savingsAccount = new BankAccount("SAV-2001", "Emmanuel Savings", 500.00m);

ChequeAccount.Deposit(1500.00m, "Freelance web project");
ChequeAccount.Withdraw(450.50m, "Groceries");
ChequeAccount.TransferTo(savingsAccount, 1000.00m, "Monthly savings goal");

try
{
    Console.WriteLine("Attempting to withdraw R10,000...");
    chequeAccount.Withdraw(10000.00m, "Luxury car");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Blocked: {ex.Message}\n");
}

PrintStatement(chequeAccount);
PrintStatement(savingsAccount);

static void PrintStatement(BankAccount account)
{
    Console.WriteLine("=========================================");
    Console.WriteLine($"Account: {account.AccountNumber} | Owner: {account.OwnerName}");
    Console.WriteLine($"Current Balance: R{account.Balance:N2}");
    Console.WriteLine("-----------------------------------------");

    foreach (Transaction tx in account.Transactions)
    {
        Console.WriteLine($"[{tx.Date:yyyy-MM-dd HH:mm}] {tx.Type,-10} | R{tx.Amount,8:N2} | {tx.Description}");
    }

    Console.WriteLine("=========================================\n");
}


