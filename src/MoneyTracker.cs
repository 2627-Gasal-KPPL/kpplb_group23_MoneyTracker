using System;
using System.Collections.Generic;
using System.Linq;

namespace MoneyTracker
{
    public class MoneyTracker
    {
        private readonly List<Transaction> _transactions = new();
        private int _nextId = 1;

        public int Count => _transactions.Count;

        public void AddTransaction(string type, double amount, string description)
        {
            AddTransaction(type, amount, description, DateOnly.FromDateTime(DateTime.Today));
        }

        public void AddTransaction(string type, double amount, string description, DateOnly date)
        {
            var transaction = new Transaction(_nextId, type, amount, description, date);
            _transactions.Add(transaction);

            // Increment only after Transaction construction succeeds so failed validations never skip IDs
            _nextId++;
        }

        public IReadOnlyList<Transaction> GetAllTransactions()
        {
            return _transactions.AsReadOnly();
        }

        public double GetTotalIncome()
        {
            return SumByType("income");
        }

        public double GetTotalExpense()
        {
            return SumByType("expense");
        }

        public double GetBalance()
        {
            return GetTotalIncome() - GetTotalExpense();
        }

        public IReadOnlyList<Transaction> FilterByType(string type)
        {
            string normalized = ValidateAndNormalizeType(type);
            return _transactions
                .Where(t => string.Equals(t.Type, normalized, StringComparison.OrdinalIgnoreCase))
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyList<Transaction> FilterByMonth(int year, int month)
        {
            ValidateYearMonth(year, month);
            return _transactions
                .Where(t => t.Date.Year == year && t.Date.Month == month)
                .ToList()
                .AsReadOnly();
        }

        public Transaction? GetById(int id)
        {
            ValidateId(id);
            return _transactions.FirstOrDefault(t => t.Id == id);
        }

        public void UpdateTransaction(int id, string type, double amount, string description)
        {
            var transaction = GetRequiredTransaction(id);
            transaction.Update(type, amount, description);
            SaveToFile();
        }

        public void UpdateTransaction(int id, string type, double amount, string description, DateOnly date)
        {
            var transaction = GetRequiredTransaction(id);
            transaction.Update(type, amount, description, date);
            SaveToFile();
        }

         public void DeleteTransaction(int id)
        {
            var transaction = GetRequiredTransaction(id);
            _transactions.Remove(transaction);
            SaveToFile();
        }

        private double SumByType(string type)
        {
            return _transactions
                .Where(t => string.Equals(t.Type, type, StringComparison.OrdinalIgnoreCase))
                .Sum(t => t.Amount);
        }

        private static string ValidateAndNormalizeType(string type)
        {
            if (string.IsNullOrWhiteSpace(type))
                throw new ArgumentException("Type is required.", nameof(type));

            return type.Trim().ToLowerInvariant();
        }

        private static void ValidateYearMonth(int year, int month)
        {
            if (year < 1 || month < 1 || month > 12)
                throw new ArgumentException("Invalid year or month.");
        }
    }
}
