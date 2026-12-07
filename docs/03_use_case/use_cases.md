# Use Cases: MoneyTracker CLI

![Use Case Diagram](use_case_diagram.png)  

## UC1: Add Transaction
- **Actor:** User
- **Requirement:** FR-01, FR-02
- **Main steps:**
  1. User selects menu `1` (`Add Catatan`).
  2. App asks for transaction type (`1 = income`, `2 = expense`), amount, description/category, and transaction date (defaulting to today's date if left blank or input manually).
  3. User enters valid values.
  4. If type is `expense` and amount exceeds current balance, app displays a warning message.
  5. App creates a new `Transaction` with an auto-incremented `Id`, stores it in `MoneyTracker`, saves changes to the local storage file (`transactions.json` or `transactions.csv`), and displays a confirmation message.
- **Wrong input / Alternative flow:**
  - Invalid type (not `1`/`2` or `income`/`expense` / empty): app displays a validation error message and asks again without crashing.
  - Non-numeric, zero, or negative amount: app displays `"Amount must be greater than 0"` and asks again.
  - Empty or whitespace-only description: app displays `"Description is required"` and asks again.
  - Invalid date format (when entered manually): app displays a date format error message and asks again.

## UC2: View Summary
- **Actor:** User
- **Requirement:** FR-03
- **Main steps:**
  1. User selects menu `3` (`View Summary`).
  2. App calculates total income, total expense, and net balance (`Total Pemasukan - Total Pengeluaran`) from stored transactions.
  3. App displays the financial summary in Rupiah (IDR).
- **Wrong input / Alternative flow:**
  - Empty transaction list: app displays `Total Income: Rp0`, `Total Expense: Rp0`, and `Balance: Rp0`.

## UC3: View Transactions
- **Actor:** User
- **Requirement:** FR-04
- **Main steps:**
  1. User selects menu `2` (`View transactions`).
  2. App retrieves all recorded transactions from `MoneyTracker`.
  3. App displays each transaction in a CLI table (`Id/No | Date | Type | Description | Amount`).
- **Wrong input / Alternative flow:**
  - No transactions recorded yet: app displays `"No transactions recorded yet."` without crashing.

## UC4: Filter Transactions
- **Actor:** User
- **Requirement:** FR-05
- **Main steps:**
  1. User selects the filter option from the menu.
  2. User selects a filter criterion (by transaction type: `income` / `expense`, or by specific month).
  3. App displays matching transactions in a CLI table.
- **Wrong input / Alternative flow:**
  - Invalid filter choice or month format: app displays a validation error message and asks again.
  - No matching transactions found: app informs the user that no transactions match the filter.

## UC5: Edit Transaction
- **Actor:** User
- **Requirement:** FR-06
- **Main steps:**
  1. User selects menu `4` (`Edit Transactions`).
  2. User enters the target transaction `Id`.
  3. App finds the matching transaction and asks for updated type (`income`/`expense`), amount, description, and date.
  4. User enters valid updated values; if type is `expense` and updated amount exceeds current balance, app displays a warning message, updates the transaction, saves changes to the local storage file, and shows a confirmation message.
- **Wrong input / Alternative flow:**
  - Non-numeric or `<= 0` ID: app displays `"Id must be greater than 0."` / invalid number prompt and asks again.
  - ID not found: app displays `"Transaction with Id <id> was not found."` without altering data.
  - Invalid type, `<= 0` amount, empty description, or invalid date: app displays a validation error and does not save invalid changes.

## UC6: Delete Transaction
- **Actor:** User
- **Requirement:** FR-07
- **Main steps:**
  1. User selects menu `5` (`Delete Transaction`).
  2. User enters the target transaction `Id`.
  3. App finds and removes the transaction from `MoneyTracker`, updates summary calculations, saves changes to the local storage file, and displays a confirmation message.
- **Wrong input / Alternative flow:**
  - Non-numeric or `<= 0` ID: app displays `"Id must be greater than 0."` / invalid number prompt and asks again.
  - ID not found: app displays `"Transaction with Id <id> was not found."` without altering existing data.

## UC7: Load and Save Local Data
- **Actor:** System
- **Requirement:** FR-08
- **Main steps:**
  1. When the app starts, it loads transaction data from the local storage file (`transactions.json` or `transactions.csv`). If the file does not exist yet, it creates one automatically.
  2. Whenever transactions are added, edited, or deleted, the app persists the updated data to the local storage file.
- **Wrong input / Alternative flow:**
  - Corrupted or unreadable storage file: app displays a clear warning message and initializes a safe empty/default state without crashing.

## UC8: Navigate Menu and Exit
- **Actor:** User
- **Requirement:** FR-09
- **Main steps:**
  1. App displays the numbered main menu repeatedly.
  2. User chooses a menu option until selecting `Exit`.
  3. When user selects `Exit`, app closes cleanly.
- **Wrong input / Alternative flow:**
  - Empty, non-numeric, or out-of-range menu choice: app rejects the input with a clear error message and shows the menu again without crashing.