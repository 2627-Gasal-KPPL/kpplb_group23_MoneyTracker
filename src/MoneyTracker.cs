using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace MoneyTracker
{
    public class MoneyTracker
    {
        private readonly List<Transaction> _transactions = new();
        private readonly string? _storageFilePath;
        private int _nextId = 1;

        public int Count => _transactions.Count;
        public string? StorageWarning { get; private set; }

        // Passing null or whitespace disables disk persistence (useful for isolated unit tests)
        public MoneyTracker(string? storageFilePath = "transactions.json")
        {
            _storageFilePath = storageFilePath;
            if (!string.IsNullOrWhiteSpace(_storageFilePath))
            {
                LoadFromFile();
            }
        }

        public void AddTransaction(string type, double amount, string description)
        {
            AddTransaction(type, amount, description, DateOnly.FromDateTime(DateTime.Today));
        }

        public void AddTransaction(string type, double amount, string description, DateOnly date)
        {
            var transaction = new Transaction(_nextId, type, amount, description, date);
            _transactions.Add(transaction);
            _nextId++;
            SaveToFile();
        }

        // Return a read-only wrapper so callers cannot mutate the internal transaction list directly
        public IReadOnlyList<Transaction> GetAllTransactions()
        {
            return _transactions.AsReadOnly();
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

        private void LoadFromFile()
        {
            if (string.IsNullOrWhiteSpace(_storageFilePath))
                return;

            try
            {
                // Initialize an empty storage file on first run so subsequent reads find it
                if (!File.Exists(_storageFilePath))
                {
                    SaveToFile();
                    return;
                }

                string json = File.ReadAllText(_storageFilePath);
                if (string.IsNullOrWhiteSpace(json))
                    return;

                var loaded = JsonSerializer.Deserialize<List<Transaction>>(json);
                if (loaded != null)
                {
                    _transactions.Clear();
                    _transactions.AddRange(loaded);

                    // Continue IDs past the highest saved ID so deleted records never cause ID collisions
                    _nextId = _transactions.Count > 0 ? _transactions.Max(t => t.Id) + 1 : 1;
                }
            }
            catch (Exception ex)
            {
                // Recover gracefully from corrupted JSON instead of crashing the app on startup
                _transactions.Clear();
                _nextId = 1;
                StorageWarning = $"Warning: Could not read '{_storageFilePath}' ({ex.Message}). Starting with empty data.";
            }
        }

        private void SaveToFile()
        {
            if (string.IsNullOrWhiteSpace(_storageFilePath))
                return;

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_transactions, options);
            File.WriteAllText(_storageFilePath, json);
        }

        private Transaction GetRequiredTransaction(int id)
        {
            var transaction = GetById(id);
            if (transaction == null)
                throw new KeyNotFoundException($"Transaction with Id {id} was not found.");

            return transaction;
        }

        private double SumByType(string type)
        {
            return _transactions
                .Where(t => string.Equals(t.Type, type, StringComparison.OrdinalIgnoreCase))
                .Sum(t => t.Amount);
        }

        private static void ValidateId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));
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