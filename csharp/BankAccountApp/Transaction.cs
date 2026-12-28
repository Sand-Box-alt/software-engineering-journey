namespace BankAccountApp
{
    public class Transaction
    {
        public Guid Id{get;}
        public decimal Amount { get; }
        public string Description { get; }
        public string Type { get; }
        public DateTime Date { get; }

        public Transaction(decimal amount, string type, string description)
        {
            Id = Guid.NewGuid();

            if( amount <= 0)
            {
                throw new ArgumentException(" Transaction must be a positive value.");
            }
            else
            {
                Amount = amount;
            }

            Type = type;
            Description = description;
            Date = DateTime.UtcNow;
        }

    }
}