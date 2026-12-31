namespace TechnologyEmpire.Core
{
    public static class FinanceLedger
    {
        public const string Capital = "capital";
        public const string Income = "income";
        public const string Expense = "expense";

        public static void Recalculate(GameState state)
        {
            EnsureLists(state);
            int cash = 0;
            int revenue = 0;
            int expenses = 0;
            for (int i = 0; i < state.Ledger.Count; i++)
            {
                LedgerEntry entry = state.Ledger[i];
                cash += entry.Amount;
                if (entry.Kind == Income)
                {
                    revenue += entry.Amount;
                }
                else if (entry.Kind == Expense)
                {
                    expenses += -entry.Amount;
                }
            }

            state.Cash = cash;
            state.Revenue = revenue;
            state.Expenses = expenses;
        }

        public static bool TryRecordIncome(GameState state, string description, int amount, out string error)
        {
            if (!TryValidatePost(state, description, amount, out error))
            {
                return false;
            }

            AddEntry(state, description, amount, Income);
            error = null;
            return true;
        }

        public static bool TryRecordExpense(GameState state, string description, int amount, out string error)
        {
            if (!TryValidatePost(state, description, amount, out error))
            {
                return false;
            }

            Recalculate(state);
            if (state.Cash < amount)
            {
                error = "Not enough cash. This payment would make the balance negative.";
                return false;
            }

            AddEntry(state, description, -amount, Expense);
            error = null;
            return true;
        }

        public static int OpeningCapital(GameState state)
        {
            EnsureLists(state);
            int total = 0;
            for (int i = 0; i < state.Ledger.Count; i++)
            {
                if (state.Ledger[i].Kind == Capital)
                {
                    total += state.Ledger[i].Amount;
                }
            }

            return total;
        }

        public static void EnsureLists(GameState state)
        {
            if (state.Ledger == null)
            {
                state.Ledger = new System.Collections.Generic.List<LedgerEntry>();
            }

            if (state.Activity == null)
            {
                state.Activity = new System.Collections.Generic.List<string>();
            }

            if (state.Employees == null)
            {
                state.Employees = new System.Collections.Generic.List<EmployeeRecord>();
            }

            if (state.Stores == null)
            {
                state.Stores = new System.Collections.Generic.List<StoreRecord>();
            }
        }

        private static bool TryValidatePost(GameState state, string description, int amount, out string error)
        {
            if (state == null)
            {
                error = "No company is active.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                error = "A transaction needs a description.";
                return false;
            }

            if (amount <= 0)
            {
                error = "A transaction amount must be greater than zero.";
                return false;
            }

            error = null;
            return true;
        }

        private static void AddEntry(GameState state, string description, int signedAmount, string kind)
        {
            EnsureLists(state);
            state.Ledger.Add(new LedgerEntry
            {
                DateLabel = state.DateLabel,
                Description = description.Trim(),
                Amount = signedAmount,
                Kind = kind
            });
            state.Activity.Add(state.DateLabel + "  ·  " + description.Trim() + "  ·  " + (signedAmount < 0 ? "-" : "+") + "$" + System.Math.Abs(signedAmount).ToString("N0"));
            Recalculate(state);
        }
    }
}
