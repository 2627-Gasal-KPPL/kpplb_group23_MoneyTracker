using System;
using System.Globalization;

namespace MoneyTracker
{
    public class Transaction
    {
        public int Id { get; private set; }
        public string Type { get; private set; }
        public double Amount { get; private set; }
        public string Description { get; private set; }
        public DateOnly Date { get; private set; }

        public Transaction(int id, string type, double amount, string description, DateOnly date)
        {
            ValidateId(id);
            var (normalizedType, cleanDescription) = ValidateAndNormalizeFields(type, amount, description);

            Id = id;
            Type = normalizedType;
            Amount = amount;
            Description = cleanDescription;

            // Default to today's date when callers pass an uninitialized DateOnly struct
            Date = date == default ? DateOnly.FromDateTime(DateTime.Today) : date;
        }

         public void Update(string type, double amount, string description)
        {
            Update(type, amount, description, Date);
        }

        public void Update(string type, double amount, string description, DateOnly date)
        {
            var (normalizedType, cleanDescription) = ValidateAndNormalizeFields(type, amount, description);

            Type = normalizedType;
            Amount = amount;
            Description = cleanDescription;
            Date = date == default ? Date : date;
        }

        public override string ToString()
        {
            string formattedAmount = Amount.ToString("N0", CultureInfo.GetCultureInfo("id-ID"));
            return $"{Id} | {Date:yyyy-MM-dd} | {Type} | {Description} | Rp{formattedAmount}";
        }

        private static void ValidateId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));
        }

        private static (string NormalizedType, string CleanDescription) ValidateAndNormalizeFields(
            string type, double amount, string description)
        {
            string normalizedType = ValidateAndNormalizeType(type);
            ValidateAmount(amount);
            string cleanDescription = ValidateAndNormalizeDescription(description);
            return (normalizedType, cleanDescription);
        }

        private static string ValidateAndNormalizeType(string type)
        {
            if (string.IsNullOrWhiteSpace(type))
                throw new ArgumentException("Type is required.", nameof(type));

            // Normalize casing so callers can pass "Income" or "INCOME" without breaking filters
            string normalizedType = type.Trim().ToLowerInvariant();
            if (normalizedType != "income" && normalizedType != "expense")
                throw new ArgumentException("Type must be 'income' or 'expense'.", nameof(type));

            return normalizedType;
        }

        private static void ValidateAmount(double amount)
        {
            // Reject NaN and Infinity explicitly because floating-point edge cases pass "> 0" checks
            if (double.IsNaN(amount) || double.IsInfinity(amount) || amount <= 0)
                throw new ArgumentException("Amount must be greater than 0.", nameof(amount));
        }

        private static string ValidateAndNormalizeDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description is required.", nameof(description));

            return description.Trim();
        }
    }
}
