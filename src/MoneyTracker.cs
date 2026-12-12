using System;
using System.Collections.Generic;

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
    }
}
