using System;

namespace MoneyTracker
{
    class Program
    {
        static void Main()
        {
            ConsoleView consoleView = new ConsoleView();
            MoneyTracker moneyTracker = new MoneyTracker();

            consoleView.ShowTitle();

            while (true)
            {
                consoleView.ShowMenu();
                Console.Write("\nChoose Menu (Masukkan Angka): ");
                int choice = consoleView.ReadMenuChoice(1, 7);

                switch (choice)
                {
                    case 1:
                        HandleAddTransaction(consoleView, moneyTracker);
                        break;
                    case 2:
                        HandleViewAllTransactions(consoleView, moneyTracker);
                        break;
                    case 3:
                        HandleViewSummary(consoleView, moneyTracker);
                        break;
                    case 7:
                        consoleView.ShowMessage("Keluar dari aplikasi...");
                        return;
                    default:
                        // Menu options 4-6 are implemented on separate feature branches
                        consoleView.ShowError("Fitur belum tersedia.");
                        break;
                }
            }
        }
        
        private static void HandleAddTransaction(ConsoleView view, MoneyTracker tracker)
        {
            string type = view.ReadTransactionType();
            double amount = view.ReadPositiveAmount();
            string description = view.ReadNonEmptyString();
            DateOnly date = view.ReadDateOrDefault(DateOnly.FromDateTime(DateTime.Today));

            tracker.AddTransaction(type, amount, description, date);
            view.ShowMessage("Transaction added successfully.");
        }

        private static void HandleViewAllTransactions(ConsoleView view, MoneyTracker tracker)
        {
            var transactions = tracker.GetAllTransactions();
            view.ShowTransactions(transactions);
        }

        private static void HandleViewSummary(ConsoleView view, MoneyTracker tracker)
        {
            double totalIncome = tracker.GetTotalIncome();
            double totalExpense = tracker.GetTotalExpense();
            double balance = tracker.GetBalance();
            view.ShowSummary(totalIncome, totalExpense, balance);
        }
    }
}
