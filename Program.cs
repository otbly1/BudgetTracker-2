using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Transaction
{
    public string Description { get; set; }
    public decimal Amount { get; set; } // positive = income, negative = expense
    public string Category { get; set; }
    public DateTime Date { get; set; }
}

class Program
{
    static List<Transaction> transactions = new List<Transaction>();
    static string fileName = "transactions.json";

    static void Main()
    {
        LoadData();

        bool run = true;
        while (run)
        {
            Console.WriteLine("\nBudget Tracker");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. View");
            Console.WriteLine("3. Monthly Summary");
            Console.WriteLine("4. Save");
            Console.WriteLine("5. Exit");
            Console.Write("Choose: ");
            string ch = Console.ReadLine();

            if (ch == "1") AddTransaction();
            else if (ch == "2") ViewTransactions();
            else if (ch == "3") MonthlySummary();
            else if (ch == "4") SaveData();
            else if (ch == "5")
            {
                SaveData();
                run = false;
            }
            else Console.WriteLine("Wrong choice");
        }
    }

    static void AddTransaction()
    {
        Console.Write("Description: ");
        string desc = Console.ReadLine();

        Console.Write("Amount (+income / -expense): ");
        decimal amount;
        while (!decimal.TryParse(Console.ReadLine(), out amount))
        {
            Console.Write("Invalid, enter number: ");
        }

        Console.Write("Category: ");
        string cat = Console.ReadLine();

        Console.Write("Date (yyyy-MM-dd or empty for today): ");
        string dateStr = Console.ReadLine();
        DateTime date;
        if (string.IsNullOrWhiteSpace(dateStr))
            date = DateTime.Today;
        else
        {
            while (!DateTime.TryParse(dateStr, out date))
            {
                Console.Write("Invalid date, try again: ");
                dateStr = Console.ReadLine();
            }
        }

        Transaction t = new Transaction(); //a new object (instance) of the Transaction class.
        t.Description = desc;//Accesses the Description property of the object t.
        t.Amount = amount;
        t.Category = cat;
        t.Date = date;

        transactions.Add(t);//.Add(t) inserts the new transaction t into the list. List<Transaction>.
        Console.WriteLine("Added!");
    }

    static void ViewTransactions()
    {
        Console.WriteLine("\n1. All");
        Console.WriteLine("2. By Category");
        Console.WriteLine("3. By Single Date");
        Console.WriteLine("4. By Date Range");
        Console.Write("Choose: ");
        string opt = Console.ReadLine();

        List<Transaction> list = new List<Transaction>(transactions);

        if (opt == "2")
        {
            Console.Write("Enter category: ");
            string c = Console.ReadLine();
            list = list.FindAll(t => t.Category != null && t.Category.Equals(c, StringComparison.OrdinalIgnoreCase));
        }
        else if (opt == "3")
        {
            Console.Write("Date (yyyy-MM-dd): ");
            DateTime d;
            while (!DateTime.TryParse(Console.ReadLine(), out d))
                Console.Write("Invalid date, try again: ");
            list = list.FindAll(t => t.Date.Date == d.Date);
        }
        else if (opt == "4")
        {
            Console.Write("From date: ");
            DateTime from;
            while (!DateTime.TryParse(Console.ReadLine(), out from))
                Console.Write("Invalid, try again: ");

            Console.Write("To date: ");
            DateTime to;
            while (!DateTime.TryParse(Console.ReadLine(), out to))
                Console.Write("Invalid, try again: ");

            if (to < from)
            {
                var tmp = from; from = to; to = tmp;
            }
            list = list.FindAll(t => t.Date.Date >= from.Date && t.Date.Date <= to.Date);
        }

        if (list.Count == 0)
        {
            Console.WriteLine("No transactions found.");
        }
        else
        {
            int i = 1;
            foreach (var t in list)
            {
                Console.WriteLine($"{i}. {t.Date:yyyy-MM-dd} | {t.Category} | {t.Description} | {t.Amount:C}");//Prints the details of the current transaction t in a nicely formatted way.
                i++;
            }
        }
    }

    static void MonthlySummary()
    {
        Console.Write("Year: ");
        int year;
        while (!int.TryParse(Console.ReadLine(), out year))
            Console.Write("Invalid year, try again: ");

        Console.Write("Month (1-12): ");
        int month;
        while (!int.TryParse(Console.ReadLine(), out month) || month < 1 || month > 12)
            Console.Write("Invalid month, try again: ");

        var monthly = transactions.FindAll(t => t.Date.Year == year && t.Date.Month == month);

        decimal income = 0;
        decimal expense = 0;
        foreach (var t in monthly)
        {
            if (t.Amount > 0) income += t.Amount;
            else expense += t.Amount;
        }

        Console.WriteLine($"Income: {income:C}");//:C means currency format
        Console.WriteLine($"Expenses: {Math.Abs(expense):C}");//Math.Abs(expense) → converts it to an absolute value (so -500 becomes 500).
        Console.WriteLine($"Net: {income + expense:C}");

        foreach (var t in monthly)
        {
            Console.WriteLine($"{t.Date:yyyy-MM-dd} | {t.Category} | {t.Description} | {t.Amount:C}");
        }
    }

    static void SaveData()
    {
        try
        {
            string json = JsonSerializer.Serialize(transactions);
            File.WriteAllText(fileName, json);
            Console.WriteLine("Saved!");
        }
        catch
        {
            Console.WriteLine("Save failed");
        }
    }

    static void LoadData()
    {
        try
        {
            if (File.Exists(fileName))
            {
                string json = File.ReadAllText(fileName);
                transactions = JsonSerializer.Deserialize<List<Transaction>>(json);
            }
        }
        catch
        {
            Console.WriteLine("Load failed");
        }
    }
}
