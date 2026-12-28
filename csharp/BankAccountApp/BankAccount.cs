    namespace BankAccountApp
    {
        public class BankAccount
        {
            public string AccountNumber { get; }
            public string OwnerName { get; }
            public decimal Balance { get; private set; }

            private readonly List<Transaction> _transactions = new();
            public IReadOnlyList<Transaction> Transactions => _transactions;

            public BankAccount(string accountNumber, string ownerName, decimal initialDeposit = 0)
            {
                if (string.IsNullOrWhiteSpace(accountNumber))
                    throw new ArgumentException("Account number is required.", nameof(accountNumber));

                if (string.IsNullOrWhiteSpace(ownerName))
                    throw new ArgumentException("Owner name is required.", nameof(ownerName));

                if (initialDeposit < 0)
                    throw new ArgumentException("Initial deposit cannot be negative.", nameof(initialDeposit));

                AccountNumber = accountNumber;
                OwnerName = ownerName;

                if (initialDeposit > 0)
                {
                    Deposit(initialDeposit, "Initial deposit");
                }
            }

            public void Deposit(decimal amount, string description)
            {
                var transaction = new Transaction(amount, "Deposit", description);
                Balance += amount;
                _transactions.Add(transaction);
            }

            public void Withdraw(decimal amount, string description)
            {
                if (amount <= 0)
                    throw new ArgumentException("Withdrawal amount must be positive.", nameof(amount));

                if (Balance - amount < 0)
                    throw new InvalidOperationException("Insufficient funds for this withdrawal.");

                var transaction = new Transaction(amount, "Withdrawal", description);
                Balance -= amount;
                _transactions.Add(transaction);
            }

            public void TransferTo(BankAccount destination, decimal amount, string description)
            {
                if (destination == null)
                    throw new ArgumentNullException(nameof(destination), "Destination account cannot be null.");

                if (destination == this)
                    throw new InvalidOperationException("Cannot transfer money to the same account.");

                Withdraw(amount, $"Transfer to {destination.OwnerName}: {description}");
                destination.Deposit(amount, $"Transfer from {OwnerName}: {description}");
            }
        }
    }
