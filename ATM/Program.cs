namespace ATM
{

    class Transaction
    {
        public string TransactionId;
        public string Sender;
        public string Reciver;
        public DateTime Date;
        public double Amount;
        public bool status;
        public string TransactionType;

        public Transaction(string transactionId, string sender, string reciver, DateTime date, double amount, bool status, string transactionType)
        {
            this.TransactionId = transactionId;
            this.Sender = sender;
            this.Reciver = reciver;
            this.Date = date;
            this.Amount = amount;
            this.status = status;
            this.TransactionType = transactionType;
        }

    }

        class Account
        {
            List<Transaction> transactions = new List<Transaction>();
            private string _password;
            private string _Phone;
            private double _Balance;

            public string id { get; set; }
            public string name { get; set; }
            public string password
            {
                get
                {
                    return _password;
                }
                set
                {
                    if (value.Length < 8)
                    {
                        Console.WriteLine("Password must be at least 8 characters long.");
                    }
                    else
                    {
                        _password = value;
                    }
                }
            }

            public string Phone
            {
                get
                {
                    return _Phone;
                }
                set
                {
                    if (value.Length < 11)
                    {
                        Console.WriteLine("Phone number must be at least 11 number.");
                    }
                    else
                    {
                        _Phone = value;
                    }
                }
            }

            public double Balance
            {
                get
                {
                    return _Balance;
                }
                set
                {
                    if (value < 0)
                    {
                        Console.WriteLine("Balance cannot be negative.");
                    }
                    else
                    {
                        _Balance = value;
                    }
                }
            }

            public bool Deposit(double amount)
            {
                if (amount > 0)
                {
                    this._Balance += amount;
                    transactions.Add(new Transaction("000", "null", "null", DateTime.Now, amount, true, "Deposit"));
                    return true;
                }
                else
                {
                    Console.WriteLine("Deposit amount must be greater than zero.");
                    transactions.Add(new Transaction("000", "null", "null", DateTime.Now, amount, false, "Deposit"));
                    return false;
                }
            }
            public bool WithDraw(double amount)
            {
                if (amount > 0 && _Balance >= amount)
                {
                    this._Balance -= amount;
                    transactions.Add(new Transaction("000", "null", "null", DateTime.Now, amount, true, "WithDraw"));
                    return true;
                }
                else
                {
                    Console.WriteLine("WithDraw amount must be greater than zero or you dont have money.");
                    transactions.Add(new Transaction("000", "null", "null", DateTime.Now, amount, false, "WithDraw"));
                    return false;
                }
            }

            public double CheckBalance()
            {
                Console.WriteLine($"Your current balance is: {_Balance}");
                return _Balance;
            }


            public bool Transfer(double amount, Account des)
            {
                if (amount > 0 && this._Balance >= amount)
                {
                    this._Balance -= amount;
                    des._Balance += amount;
                Transaction t = new Transaction("TR-" + DateTime.Now.Ticks.ToString().Substring(10),this.name, des.name, DateTime.Now, amount, true, "Transfer");
                this.transactions.Add(t);
                des.transactions.Add(t);
                return true;
                }
                else
                {
                    Console.WriteLine("Transfer amount must be greater than zero or you dont have money.");
                    transactions.Add(new Transaction("000", this.name, des.name, DateTime.Now, amount, false, "Transfer"));
                    return false;
                }
            }

        public void showTransactions()
        {
            foreach (Transaction transaction in transactions)
            {
                Console.WriteLine($"Transaction ID: {transaction.TransactionId}, Sender: {transaction.Sender}, Receiver: {transaction.Reciver}, Date: {transaction.Date}, Amount: {transaction.Amount}, Status: {transaction.status}, Type: {transaction.TransactionType}");
                Console.WriteLine("=============================================================================================================");
            }
        }

        }

        internal class Program
        {
            static void Main(string[] args)
            {
                Account a1 = new Account();
                a1.id = "123456789";
                a1.name = "Ahmed";
                a1.password = "adgevsijfvhjfjv";
                a1.Phone = "12345678901";
                a1.Balance = 5000.00;
                Account a2 = new Account();
                a2.id = "2468842698";
                a2.name = "tarek";
                a2.password = "ajdfnaodafa";
                a2.Phone = "0115431775687";
                a2.Balance = 2000.00;
                Account a3 = new Account();
                a3.id = "128759877456";
                a3.name = "mohamed";
                a3.password = "password";
                a3.Phone = "0187168744587";
                a3.Balance = 10000.00;
                a1.Deposit(1000);
                a1.WithDraw(500);
                a1.CheckBalance();
                a1.Transfer(2000, a2);
                a1.CheckBalance();
                a2.CheckBalance();
                a2.Deposit(1000);
                a2.WithDraw(500);
                a2.CheckBalance();

            Console.WriteLine("=============================================================================================================");

           a1. showTransactions();
           a2. showTransactions();
        }
        }        
    }

