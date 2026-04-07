class Transaction
{
    string AccountNumber;
    string Type;
    int Amount;
    DateTime Timestamp;

    public Transaction(string accountNumber, string type, int amount, DateTime timestamp)
    {
        AccountNumber = accountNumber;
        Type = type;
        Amount = amount;
        Timestamp = timestamp;
    }

    public void PrintTransaction()
    {
        Console.WriteLine($"Account: {AccountNumber} | Type: {Type} | Amount: {Amount} | Time: {Timestamp}");
    }
}
class Bank
{
    private readonly object _lock = new();
    private string AccountNumber;
    private int Balance;

    private List<Transaction> transactions = new List<Transaction>();

    public void Deposit(int amount)
    {
        lock (_lock)
        {
            Balance += amount;
            Console.WriteLine("Deposit Balance: " + Balance);
            Transaction t = new Transaction(AccountNumber, "Deposit", amount, DateTime.Now);
            transactions.Add(t);
            t.PrintTransaction();
        }
    }

    public void Withdraw(int amount)
    {
        lock (_lock)
        {
            try
            {
                if (amount > Balance)
                {
                    throw new InvalidOperationException("Insufficient balance for withdrawal");
                }
                else
                {
                    Balance -= amount;
                    Transaction t = new Transaction(AccountNumber, "Withdraw", amount, DateTime.Now);
                    transactions.Add(t);
                    t.PrintTransaction();
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Withdraw Balance: " + Balance);
            }

        }
    }

    public int GetBalance()
    {
        lock (_lock)  
        {
            Console.WriteLine("GetBalance Balance: " + Balance);
            return Balance;
        }
    }

    public Bank(int amount, string accountNumber)
    {
        AccountNumber = accountNumber;
        Balance = amount;
    }

    public static void Main(String[] args)
    {
        Bank myacc = new Bank(600, "ABA24");

        Thread myThread = new Thread(new ThreadStart(() => myacc.Deposit(900)));
        Thread myThread2 = new Thread(new ThreadStart(() => myacc.Withdraw(1000)));
        Thread myThread3 = new Thread(new ThreadStart(() => myacc.GetBalance()));

        myThread.Start();
        myThread2.Start();
        myThread3.Start();
        myThread.Join();
        myThread2.Join();
        myThread3.Join();

        Console.WriteLine($"Final Balance: {myacc.GetBalance()}");

    }
}