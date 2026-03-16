using System;

class Account
{
    public string accountNumber;
    public string name;
    public string accountType;
    public double balance;

    Random r = new Random();

    public Account(string n, string type, double bal)
    {
        name = n;
        accountType = type;
        balance = bal;
        accountNumber = "IDBI" + r.Next(100000000, 999999999);
    }

    public void deposit(double amt)
    {
        if (amt > 0)
        {
            balance = balance + amt;
            Console.WriteLine("Amount deposited");
        }
        else
        {
            Console.WriteLine("Invalid amount");
        }
    }

    public void withdraw(double amt)
    {
        if (balance - amt < 500)
        {
            Console.WriteLine("Minimum balance of 500 must be maintained");
        }
        else
        {
            balance = balance - amt;
            Console.WriteLine("Amount withdrawn");
        }
    }

    public void showBalance()
    {
        Console.WriteLine("Account Number : " + accountNumber);
        Console.WriteLine("Name : " + name);
        Console.WriteLine("Account Type : " + accountType);
        Console.WriteLine("Balance : " + balance);
    }
}

class Program
{
    static void Main()
    {
        Account acc = null;
        int choice = 0;

        while (choice != 5)
        {
            Console.WriteLine("\n1. Create Account");
            Console.WriteLine("2. View Balance");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Withdraw");
            Console.WriteLine("5. Exit");
            Console.Write("Enter choice: ");

            choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
            {
                Console.Write("Enter name: ");
                string name = Console.ReadLine();

                Console.Write("Enter account type (Savings/Current): ");
                string type = Console.ReadLine();

                Console.Write("Enter opening balance: ");
                double bal = Convert.ToDouble(Console.ReadLine());

                if (bal < 500)
                {
                    Console.WriteLine("Minimum opening balance is 500");
                }
                else
                {
                    acc = new Account(name, type, bal);
                    Console.WriteLine("Account created successfully");
                    Console.WriteLine("Account Number: " + acc.accountNumber);
                }
            }
            else if (choice == 2)
            {
                if (acc != null)
                    acc.showBalance();
                else
                    Console.WriteLine("Create account first");
            }
            else if (choice == 3)
            {
                if (acc != null)
                {
                    Console.Write("Enter deposit amount: ");
                    double amt = Convert.ToDouble(Console.ReadLine());
                    acc.deposit(amt);
                }
                else
                    Console.WriteLine("Create account first");
            }
            else if (choice == 4)
            {
                if (acc != null)
                {
                    Console.Write("Enter withdraw amount: ");
                    double amt = Convert.ToDouble(Console.ReadLine());
                    acc.withdraw(amt);
                }
                else
                    Console.WriteLine("Create account first");
            }
        }

        Console.WriteLine("Program ended");
    }
}