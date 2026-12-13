using System;
using System.Collections.Generic;
using System.Globalization;

namespace MoneyTracker
{
    public class ConsoleView
    {
        public string MenuTitle { get; } = """
         _______  _______  _        _______          _________ _______  _______  _______  _        _______  _______ 
    (       )(  ___  )( (    /|(  ____ \|\     /|\__   __/(  ____ )(  ___  )(  ____ \| \    /\(  ____ \(  ____ )
    | () () || (   ) ||  \  ( || (    \/( \   / )   ) (   | (    )|| (   ) || (    \/|  \  / /| (    \/| (    )|
    | || || || |   | ||   \ | || (__     \ (_) /    | |   | (____)|| (___) || |      |  (_/ / | (__    | (____)|
    | |(_)| || |   | || (\ \) ||  __)     \   /     | |   |     __)|  ___  || |      |   _ (  |  __)   |     __)
    | |   | || |   | || | \   || (         ) (      | |   | (\ (   | (   ) || |      |  ( \ \ | (      | (\ (   
    | )   ( || (___) || )  \  || (____/\   | |      | |   | ) \ \__| )   ( || (____/\|  /  \ \| (____/\| ) \ \__
    |/     \|(_______)|/    )_)(_______/   \_/      )_(   |/   \__/|/     \|(_______/|_/    \/(_______/|/   \__/
                                                                                                            
    """;

        public void ShowTitle()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(MenuTitle);

            // Always reset console colors so subsequent prompts do not inherit banner styling
            Console.ResetColor();
        }

        public void ShowMenu()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine("===========Menu=============");
            Console.WriteLine("1. Add Catatan");
            Console.WriteLine("2. View Transactions");
            Console.WriteLine("3. View Summary");
            Console.WriteLine("4. Filter Transaction");
            Console.WriteLine("5. Edit Transactions");
            Console.WriteLine("6. Delete Transaction");
            Console.WriteLine("7. Exit");
            Console.ResetColor();
        }

        public void ShowTransactions(IReadOnlyCollection<Transaction> transactions, string emptyMessage = "No transactions recorded yet.")
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n=== Transaction History ===");
            if (transactions.Count == 0)
            {
                Console.WriteLine(emptyMessage);
                Console.ResetColor();
                return;
            }

            Console.WriteLine("ID | Date       | Type    | Description          | Amount");
            Console.WriteLine("---------------------------------------------------------------");
            foreach (var transaction in transactions)
            {
                Console.WriteLine(transaction.ToString());
            }
            Console.ResetColor();
        }

        public void ShowSummary(double totalIncome, double totalExpense, double balance)
        {
            var idCulture = CultureInfo.GetCultureInfo("id-ID");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n=== Financial Summary ===");
            Console.WriteLine($"Total Income  : Rp{totalIncome.ToString("N0", idCulture)}");
            Console.WriteLine($"Total Expense : Rp{totalExpense.ToString("N0", idCulture)}");
            Console.WriteLine($"Balance       : Rp{balance.ToString("N0", idCulture)}");
            Console.ResetColor();
        }

        public void ShowMessage(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {message}");
            Console.ResetColor();
        }

        public int ReadMenuChoice(int min, int max)
        {
            while (true)
            {
                string? input = Console.ReadLine();
                if (int.TryParse(input?.Trim(), out int choice) && choice >= min && choice <= max)
                {
                    return choice;
                }

                ShowError($"Please enter a number between {min} and {max}.");
                Console.Write("Choose menu: ");
            }
        }

        public double ReadPositiveAmount(string prompt = "Amount (Rp): ")
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (double.TryParse(input?.Trim(), out double amount) && !double.IsNaN(amount) && !double.IsInfinity(amount) && amount > 0)
                {
                    return amount;
                }

                ShowError("Amount must be a valid number greater than 0.");
            }
        }

        public string ReadTransactionType(string prompt = "Type (1 = income, 2 = expense): ")
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim().ToLowerInvariant();
                if (input == "1" || input == "income")
                    return "income";
                if (input == "2" || input == "expense")
                    return "expense";

                ShowError("Please choose 1 (income) or 2 (expense).");
            }
        }

        public string ReadNonEmptyString(string prompt = "Description / Category: ")
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                ShowError("Description is required.");
            }
        }

        public DateOnly ReadDateOrDefault(DateOnly defaultDate, string prompt = "Date (yyyy-MM-dd, Enter for today): ")
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                // Pressing Enter without typing falls back to today's date (or the existing date when editing)
                if (string.IsNullOrWhiteSpace(input))
                {
                    return defaultDate;
                }

                if (DateOnly.TryParseExact(input.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly parsedDate))
                {
                    return parsedDate;
                }

                ShowError("Invalid date format. Please use yyyy-MM-dd (e.g. 2026-12-06).");
            }
        }

        public (int Year, int Month) ReadYearMonth(string prompt = "Month (yyyy-MM, e.g. 2026-12): ")
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (DateOnly.TryParseExact(input + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly parsed))
                {
                    return (parsed.Year, parsed.Month);
                }
            
            ShowError("Invalid month format. Please use yyyy-MM (e.g. 2026-12).");
            }
        }
    }
}
