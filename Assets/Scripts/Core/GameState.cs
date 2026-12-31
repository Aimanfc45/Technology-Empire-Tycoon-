using System;
using System.Collections.Generic;

namespace TechnologyEmpire.Core
{
    [Serializable]
    public sealed class GameState
    {
        public string FounderName;
        public string CompanyName;
        public string BrandName;
        public string IndustryId;
        public string IndustryName;
        public int Year;
        public int Month;
        public int Day;
        public int Cash;
        public int Reputation;
        public int Revenue;
        public int Expenses;
        public List<LedgerEntry> Ledger = new List<LedgerEntry>();
        public List<string> Activity = new List<string>();
        public List<EmployeeRecord> Employees = new List<EmployeeRecord>();
        public List<StoreRecord> Stores = new List<StoreRecord>();

        public int Profit
        {
            get { return Revenue - Expenses; }
        }

        public static GameState CreateNew(string founderName, string companyName, string brandName, IndustryDefinition industry)
        {
            var state = new GameState
            {
                FounderName = founderName,
                CompanyName = companyName,
                BrandName = brandName,
                IndustryId = industry.Id,
                IndustryName = industry.Name,
                Year = GameConstants.StartingYear,
                Month = GameConstants.StartingMonth,
                Day = GameConstants.StartingDay,
                Cash = GameConstants.StartingCash,
                Reputation = 10,
                Revenue = 0,
                Expenses = 0
            };

            state.Ledger.Add(new LedgerEntry
            {
                DateLabel = state.DateLabel,
                Description = "Founding capital",
                Amount = GameConstants.StartingCash,
                Kind = "capital"
            });
            state.Activity.Add(state.DateLabel + "  ·  " + companyName + " was founded by " + founderName + ".");
            state.Activity.Add(state.DateLabel + "  ·  Founding capital of $" + GameConstants.StartingCash.ToString("N0") + " was deposited.");
            state.Activity.Add(state.DateLabel + "  ·  No sales, stores, or payroll have been recorded yet.");
            FinanceLedger.Recalculate(state);
            return state;
        }

        public string DateLabel
        {
            get { return Day.ToString("00") + "/" + Month.ToString("00") + "/" + Year; }
        }
    }
}
