# Design: MoneyTracker
## Commands
| Command | What it does | Example |
|---------|--------------|---------|
| `1` | Add a new transaction | `1` (then enter `2`, `50000`, `Makan Malam`, `2026-12-06`) |
| `2` | View all recorded transactions | `2` |
| `3` | View total income, expense, and balance | `3` |
| `4` | Filter transactions by type or month | `4` (then enter `1` and `2`, or `2` and `2026-12`) |
| `5` | Edit an existing transaction by ID | `5` (then enter `1` and updated fields) |
| `6` | Delete an existing transaction by ID | `6` (then enter `1`) |
| `7` | Save and close the app | `7` |

## Data Storage
Transactions are saved in `transactions.json`:
```json
[
  {"Id": 1, "Type": "income", "Amount": 200000, "Description": "Gaji", "Date": "2026-12-06"},
  {"Id": 2, "Type": "expense", "Amount": 250000, "Description": "Makan", "Date": "2026-12-06"}
]

```

## Code Structure

| Function | Job | Req |
| --- | --- | --- |
| `AddTransaction()` | Create and add a new transaction to the list | FR-01, FR-02 |
| `GetAllTransactions()` | Return all recorded transactions | FR-04 |
| `FilterByType()` | Filter transactions by `income` or `expense` | FR-05 |
| `FilterByMonth()` | Filter transactions by specific year and month | FR-05 |
| `GetTotalIncome()` | Calculate total income from all transactions | FR-03 |
| `GetTotalExpense()` | Calculate total expense from all transactions | FR-03 |
| `GetBalance()` | Calculate net balance (`income - expense`) | FR-03 |
| `GetById()` | Find a transaction by its ID | FR-06, FR-07 |
| `UpdateTransaction()` | Update an existing transaction's type, amount, description, and date | FR-06 |
| `DeleteTransaction()` | Remove a transaction from the list by ID | FR-07 |
| `LoadFromFile()` | Read `transactions.json` on startup or create it if missing | FR-08 |
| `SaveToFile()` | Write updated transactions to `transactions.json` | FR-08 |
| `ShoowTitle()` | Display the ASCII title banner | FR-09 |
| `ShowMenu()` | Display the numbered menu (`1`–`7`) | FR-09 |
| `ShowTransactions()` | Display the transaction history table | FR-04, FR-05 |
| `ShowSummary()` | Display total income, total expense, and balance | FR-03 |
| `ReadMenuChoice()` | Read and validate numeric menu input | FR-09 |
| `ReadTransactionType()` | Read and validate transaction type (`income`/`expense`) | FR-01, FR-02, FR-05, FR-06 |
| `ReadPositiveAmount()` | Read and validate positive transaction amount | FR-01, FR-02, FR-06 |
| `ReadNonEmptyString()` | Read and validate non-empty description text | FR-01, FR-02, FR-06 |
| `ReadDateOrDefault()` | Read and validate transaction date (`yyyy-MM-dd`) or use default | FR-01, FR-02, FR-06 |
| `ReadYearMonth()` | Read and validate month filter input (`yyyy-MM`) | FR-05 |
| `ReadPositiveId()` | Read and validate positive transaction ID | FR-06, FR-07 |
