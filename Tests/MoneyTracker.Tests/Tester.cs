using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MoneyTracker;

namespace MoneyTracker.Tests
{
    public class Tester
    {
        private static int _passed = 0;
        private static int _failed = 0;

        public static int Main()
        {
            Console.WriteLine("=== MoneyTracker Automated Test Suite (FR-01 to FR-09) ===\n");

            RunTest("T01", "FR-01", "Add valid income transaction", () =>
            {
                var tracker = new global::MoneyTracker.MoneyTracker(null);
                tracker.AddTransaction("income", 500000, "Gaji Bulanan", new DateOnly(2026, 12, 10));

                AssertEqual(1, tracker.Count, "Count");
                var tx = tracker.GetAllTransactions()[0];
                AssertEqual(1, tx.Id, "Id");
                AssertEqual("income", tx.Type, "Type");
                AssertEqual(500000, tx.Amount, "Amount");
                AssertEqual("Gaji Bulanan", tx.Description, "Description");
                AssertEqual(new DateOnly(2026, 12, 10), tx.Date, "Date");
            });

            RunTest("T02", "FR-01", "Add transaction defaults date to Today when omitted or default", () =>
            {
                var tracker = new global::MoneyTracker.MoneyTracker(null);
                tracker.AddTransaction("income", 100000, "Bonus");
                tracker.AddTransaction("expense", 15000, "Kopi", default);

                var all = tracker.GetAllTransactions();
                DateOnly today = DateOnly.FromDateTime(DateTime.Today);
                AssertEqual(today, all[0].Date, "Default Today 1");
                AssertEqual(today, all[1].Date, "Default Today 2");
            });

            RunTest("T03", "FR-01", "Reject empty or whitespace description", () =>
            {
                var tracker = new global::MoneyTracker.MoneyTracker(null);
                AssertThrows<ArgumentException>(() => tracker.AddTransaction("income", 10000, ""));
                AssertThrows<ArgumentException>(() => tracker.AddTransaction("income", 10000, "   "));
                AssertEqual(0, tracker.Count, "Count remains 0");
            });

            RunTest("T04", "FR-01", "Reject invalid transaction type & preserve next ID sequence", () =>
            {
                var tracker = new global::MoneyTracker.MoneyTracker(null);
                AssertThrows<ArgumentException>(() => tracker.AddTransaction("transfer", 50000, "Invalid Type"));
                AssertThrows<ArgumentException>(() => tracker.AddTransaction("", 50000, "Empty Type"));

                tracker.AddTransaction("income", 75000, "Valid After Error");
                AssertEqual(1, tracker.GetAllTransactions()[0].Id, "First valid ID must still be 1");
            });

            RunTest("T05", "FR-01", "Accept very large transaction amount without overflow", () =>
            {
                var tracker = new global::MoneyTracker.MoneyTracker(null);
                double largeAmount = 999_999_999_999;
                tracker.AddTransaction("income", largeAmount, "Dana Proyek Besar");

                AssertEqual(largeAmount, tracker.GetAllTransactions()[0].Amount, "Large Amount");
                AssertTrue(tracker.GetAllTransactions()[0].ToString().Contains("Rp999.999.999.999"), "Formatted Rupiah");
            });

            RunTest("T06", "FR-02", "Add valid expense transaction & normalize type casing/spaces", () =>
            {
                var tracker = new global::MoneyTracker.MoneyTracker(null);
                tracker.AddTransaction("  EXPENSE  ", 25000, "  Makan Siang  ", new DateOnly(2026, 12, 11));

                var tx = tracker.GetAllTransactions()[0];
                AssertEqual("expense", tx.Type, "Normalized Type");
                AssertEqual("Makan Siang", tx.Description, "Trimmed Description");
            });

            RunTest("T07", "FR-02", "Reject zero, negative, NaN, and Infinity amounts", () =>
            {
                var tracker = new global::MoneyTracker.MoneyTracker(null);
                AssertThrows<ArgumentException>(() => tracker.AddTransaction("expense", 0, "Zero"));
                AssertThrows<ArgumentException>(() => tracker.AddTransaction("expense", -50000, "Negative"));
                AssertThrows<ArgumentException>(() => tracker.AddTransaction("expense", double.NaN, "NaN"));
                AssertThrows<ArgumentException>(() => tracker.AddTransaction("expense", double.PositiveInfinity, "Inf"));
                AssertEqual(0, tracker.Count, "Count remains 0");
            });

            RunTest("T08", "FR-02", "Allow expense exceeding balance while resulting in negative balance", () =>
            {
                var tracker = new global::MoneyTracker.MoneyTracker(null);
                tracker.AddTransaction("income", 100000, "Uang Saku");
                tracker.AddTransaction("expense", 250000, "Beli Komponen");

                AssertEqual(2, tracker.Count, "Transaction still recorded");
                AssertEqual(-150000, tracker.GetBalance(), "Negative balance reflected");
            });

            RunTest("T09", "FR-03", "Calculate total income, total expense, and net balance (AC-01)", () =>
            {
                var tracker = new global::MoneyTracker.MoneyTracker(null);
                AssertEqual(0, tracker.GetTotalIncome(), "Initial income");
                AssertEqual(0, tracker.GetTotalExpense(), "Initial expense");
                AssertEqual(0, tracker.GetBalance(), "Initial balance");

                tracker.AddTransaction("income", 500000, "Uang Saku");
                tracker.AddTransaction("expense", 150000, "Makan & Transport");
                AssertEqual(500000, tracker.GetTotalIncome(), "Total Income");
                AssertEqual(150000, tracker.GetTotalExpense(), "Total Expense");
                AssertEqual(350000, tracker.GetBalance(), "Net Balance AC-01");
            });

            RunTest("T10", "FR-04", "View all recorded transactions in order and formatted table row", () =>
            {
                var tracker = new global::MoneyTracker.MoneyTracker(null);
                AssertEqual(0, tracker.GetAllTransactions().Count, "Empty list initially");

                tracker.AddTransaction("income", 200000, "Uang Saku", new DateOnly(2026, 12, 1));
                tracker.AddTransaction("expense", 30000, "Bensin", new DateOnly(2026, 12, 2));

                var list = tracker.GetAllTransactions();
                AssertEqual(2, list.Count, "Total count");
                AssertEqual(1, list[0].Id, "Order 1");
                AssertEqual(2, list[1].Id, "Order 2");
                AssertTrue(list[0].ToString().Contains("1 | 2026-12-01 | income | Uang Saku | Rp200.000"), "ToString format");
            });

            RunTest("T11", "FR-05", "Filter transactions by type (income / expense)", () =>
            {
                var tracker = new global::MoneyTracker.MoneyTracker(null);
                tracker.AddTransaction("income", 400000, "Gaji");
                tracker.AddTransaction("expense", 50000, "Makan");
                tracker.AddTransaction("expense", 25000, "Parkir");

                var incomes = tracker.FilterByType("income");
                var expenses = tracker.FilterByType("EXPENSE");
                AssertEqual(1, incomes.Count, "Income count");
                AssertEqual(2, expenses.Count, "Expense count");
            });

            RunTest("T12", "FR-05", "Filter transactions by year and month across full month range", () =>
            {
                var tracker = new global::MoneyTracker.MoneyTracker(null);
                tracker.AddTransaction("income", 100000, "Awal Bulan", new DateOnly(2026, 12, 1));
                tracker.AddTransaction("expense", 50000, "Akhir Bulan", new DateOnly(2026, 12, 31));
                tracker.AddTransaction("expense", 40000, "Bulan Sebelumnya", new DateOnly(2026, 11, 15));

                var decList = tracker.FilterByMonth(2026, 12);
                var janList = tracker.FilterByMonth(2026, 1);
                AssertEqual(2, decList.Count, "December transactions count");
                AssertEqual(0, janList.Count, "Empty month count");

                AssertThrows<ArgumentException>(() => tracker.FilterByMonth(2026, 13));
                AssertThrows<ArgumentException>(() => tracker.FilterByMonth(2026, 0));
            });

            RunTest("T13", "FR-06", "Edit existing transaction by valid ID updates fields and preserves ID", () =>
            {
                var tracker = new global::MoneyTracker.MoneyTracker(null);
                tracker.AddTransaction("expense", 20000, "Snack", new DateOnly(2026, 12, 5));
                tracker.UpdateTransaction(1, "income", 150000, "Refund Tiket", new DateOnly(2026, 12, 6));

                var updated = tracker.GetById(1)!;
                AssertEqual(1, updated.Id, "Preserved ID");
                AssertEqual("income", updated.Type, "Updated Type");
                AssertEqual(150000, updated.Amount, "Updated Amount");
                AssertEqual("Refund Tiket", updated.Description, "Updated Description");
                AssertEqual(new DateOnly(2026, 12, 6), updated.Date, "Updated Date");
            });

            RunTest("T14", "FR-06", "Edit transaction rejects non-existent ID, invalid ID, or invalid fields", () =>
            {
                var tracker = new global::MoneyTracker.MoneyTracker(null);
                tracker.AddTransaction("income", 100000, "Modal");

                AssertThrows<KeyNotFoundException>(() => tracker.UpdateTransaction(99, "expense", 10000, "Missing"));
                AssertThrows<ArgumentException>(() => tracker.UpdateTransaction(0, "expense", 10000, "Zero ID"));
                AssertThrows<ArgumentException>(() => tracker.UpdateTransaction(1, "expense", -100, "Negative Amount"));

                AssertEqual(100000, tracker.GetById(1)!.Amount, "Original amount intact after failed update");
            });

            RunTest("T15", "FR-07", "Delete existing transaction by ID & keep monotonic ID for new entries", () =>
            {
                var tracker = new global::MoneyTracker.MoneyTracker(null);
                tracker.AddTransaction("income", 100000, "Item 1");
                tracker.AddTransaction("expense", 20000, "Item 2");
                tracker.DeleteTransaction(1);

                AssertEqual(1, tracker.Count, "Remaining count");
                AssertTrue(tracker.GetById(1) == null, "Deleted ID is null");

                tracker.AddTransaction("expense", 10000, "Item 3");
                AssertEqual(3, tracker.GetAllTransactions().Last().Id, "Next ID continues at 3");

                AssertThrows<KeyNotFoundException>(() => tracker.DeleteTransaction(99));
                AssertThrows<ArgumentException>(() => tracker.DeleteTransaction(-1));
            });

            RunTest("T16", "FR-08", "Persist transactions to JSON file and reload in new instance (AC-03)", () =>
            {
                string tempFile = Path.Combine(Path.GetTempPath(), $"moneytracker_test_{Guid.NewGuid():N}.json");
                try
                {
                    var tracker1 = new global::MoneyTracker.MoneyTracker(tempFile);
                    tracker1.AddTransaction("income", 500000, "Tabungan", new DateOnly(2026, 12, 12));
                    tracker1.AddTransaction("expense", 75000, "Buku", new DateOnly(2026, 12, 13));

                    var tracker2 = new global::MoneyTracker.MoneyTracker(tempFile);
                    AssertTrue(string.IsNullOrEmpty(tracker2.StorageWarning), "No storage warning");
                    AssertEqual(2, tracker2.Count, "Reloaded count");
                    AssertEqual(425000, tracker2.GetBalance(), "Reloaded balance");

                    tracker2.AddTransaction("income", 25000, "Cashback");
                    AssertEqual(3, tracker2.GetAllTransactions().Last().Id, "Reloaded nextId");
                }
                finally
                {
                    if (File.Exists(tempFile)) File.Delete(tempFile);
                }
            });

            RunTest("T17", "FR-08", "Recover gracefully with warning when JSON storage file is corrupted", () =>
            {
                string tempFile = Path.Combine(Path.GetTempPath(), $"moneytracker_corrupt_{Guid.NewGuid():N}.json");
                try
                {
                    File.WriteAllText(tempFile, "{ invalid json content !!!");
                    var tracker = new global::MoneyTracker.MoneyTracker(tempFile);

                    AssertEqual(0, tracker.Count, "Fallback empty count");
                    AssertTrue(!string.IsNullOrWhiteSpace(tracker.StorageWarning), "StorageWarning populated");
                }
                finally
                {
                    if (File.Exists(tempFile)) File.Delete(tempFile);
                }
            });

            RunTest("T18", "FR-09", "CLI View validation handles invalid menu choices, dates, and months (AC-02)", () =>
            {
                string simulatedInput = string.Join(Environment.NewLine, new[]
                {
                    "abc", "0", "9", "4",
                    "invalid-type", "2",
                    "-50", "0", "45000",
                    "   ", "Makan Malam",
                    "13-12-2026", "2026-12-13",
                    "2026-13", "2026/12", "2026-12"
                }) + Environment.NewLine;

                var originalIn = Console.In;
                var originalOut = Console.Out;
                try
                {
                    Console.SetIn(new StringReader(simulatedInput));
                    Console.SetOut(TextWriter.Null);

                    var view = new ConsoleView();
                    DateOnly today = DateOnly.FromDateTime(DateTime.Today);
                    AssertEqual(4, view.ReadMenuChoice(1, 7), "ReadMenuChoice recovery");
                    AssertEqual("expense", view.ReadTransactionType(), "ReadTransactionType recovery");
                    AssertEqual(45000, view.ReadPositiveAmount(), "ReadPositiveAmount recovery");
                    AssertEqual("Makan Malam", view.ReadNonEmptyString(), "ReadNonEmptyString recovery");
                    AssertEqual(new DateOnly(2026, 12, 13), view.ReadDateOrDefault(today), "ReadDateOrDefault recovery");
                    AssertEqual((2026, 12), view.ReadYearMonth(), "ReadYearMonth recovery");
                }
                finally
                {
                    Console.SetIn(originalIn);
                    Console.SetOut(originalOut);
                }
            });

            Console.WriteLine($"\nSummary: {_passed + _failed} test cases | {_passed} pass, {_failed} fail.");
            return _failed == 0 ? 0 : 1;
        }

        private static void RunTest(string id, string req, string description, Action testAction)
        {
            try
            {
                testAction();
                _passed++;
                Console.WriteLine($"[PASS] {id} ({req}) - {description}");
            }
            catch (Exception ex)
            {
                _failed++;
                Console.WriteLine($"[FAIL] {id} ({req}) - {description} -> {ex.Message}");
            }
        }

        private static void AssertEqual<T>(T expected, T actual, string label)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new Exception($"{label}: expected '{expected}', got '{actual}'.");
        }

        private static void AssertTrue(bool condition, string label)
        {
            if (!condition)
                throw new Exception($"{label}: expected true, got false.");
        }

        private static void AssertThrows<TException>(Action action) where TException : Exception
        {
            try
            {
                action();
            }
            catch (TException)
            {
                return;
            }
            catch (Exception ex)
            {
                throw new Exception($"Expected {typeof(TException).Name}, but got {ex.GetType().Name}: {ex.Message}");
            }

            throw new Exception($"Expected {typeof(TException).Name}, but no exception was thrown.");
        }
    }
}