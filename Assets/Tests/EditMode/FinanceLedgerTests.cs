using System.IO;
using NUnit.Framework;
using TechnologyEmpire.Core;
using UnityEngine;

namespace TechnologyEmpire.Tests
{
    public sealed class FinanceLedgerTests
    {
        [Test]
        public void Founding_RecordsCapitalWithoutRevenue()
        {
            GameState state = CreateCompany();
            Assert.AreEqual(25000, state.Cash);
            Assert.AreEqual(25000, FinanceLedger.OpeningCapital(state));
            Assert.AreEqual(0, state.Revenue);
            Assert.AreEqual(0, state.Expenses);
            Assert.AreEqual(0, state.Profit);
            Assert.AreEqual(1, state.Ledger.Count);
        }

        [Test]
        public void IncomeAndExpense_UpdateRevenueExpensesAndProfit()
        {
            GameState state = CreateCompany();
            Assert.IsTrue(FinanceLedger.TryRecordIncome(state, "Catalog sale", 500, out string incomeError), incomeError);
            Assert.IsTrue(FinanceLedger.TryRecordExpense(state, "Supplies", 200, out string expenseError), expenseError);
            Assert.AreEqual(25300, state.Cash);
            Assert.AreEqual(500, state.Revenue);
            Assert.AreEqual(200, state.Expenses);
            Assert.AreEqual(300, state.Profit);
            Assert.AreEqual(3, state.Ledger.Count);
            Assert.AreEqual("01/01/1892", state.Ledger[1].DateLabel);
            Assert.AreEqual("Catalog sale", state.Ledger[1].Description);
        }

        [Test]
        public void Expense_RejectsPaymentThatWouldMakeCashNegative()
        {
            GameState state = CreateCompany();
            Assert.IsFalse(FinanceLedger.TryRecordExpense(state, "Too large", 25001, out string error));
            StringAssert.Contains("negative", error);
            Assert.AreEqual(25000, state.Cash);
            Assert.AreEqual(0, state.Expenses);
            Assert.AreEqual(1, state.Ledger.Count);
        }

        [Test]
        public void HireAndStore_RecordPayrollAndOperatingCost()
        {
            var sessionObject = new GameObject("FinanceTestSession");
            GameSession session = sessionObject.AddComponent<GameSession>();
            try
            {
                var draft = NewDraft();
                Assert.IsTrue(session.TryFoundCompany(draft, out string foundError), foundError);
                Assert.IsTrue(session.TryHireEmployee("Siti Aminah", "salesperson", out string hireError), hireError);
                Assert.IsTrue(session.TryOpenStore("Market Hall", out string storeError), storeError);
                Assert.AreEqual(25000 - 80 - 4000, session.Current.Cash);
                Assert.AreEqual(4080, session.Current.Expenses);
                Assert.AreEqual(-4080, session.Current.Profit);
                Assert.AreEqual(1, session.Current.Employees.Count);
                Assert.AreEqual(1, session.Current.Stores.Count);
                Assert.AreEqual("Payroll: Siti Aminah, Salesperson", session.Current.Ledger[1].Description);
                Assert.AreEqual("Store operating cost: Market Hall", session.Current.Ledger[2].Description);
            }
            finally
            {
                Object.DestroyImmediate(sessionObject);
            }
        }

        [Test]
        public void SaveAndLoad_KeepsFinancialRecords()
        {
            GameState state = CreateCompany();
            Assert.IsTrue(FinanceLedger.TryRecordIncome(state, "Catalog sale", 750, out _), "income");
            Assert.IsTrue(FinanceLedger.TryRecordExpense(state, "Payroll: Test Clerk, Order Clerk", 70, out _), "expense");
            state.Employees.Add(new EmployeeRecord { Name = "Test Clerk", RoleId = "clerk", RoleName = "Order Clerk", Wage = 70 });

            string path = CompanySaveService.SlotPath(1);
            bool existed = File.Exists(path);
            string backup = existed ? File.ReadAllText(path) : null;
            try
            {
                Assert.IsTrue(CompanySaveService.TrySaveSlot(1, state, out string saveError), saveError);
                Assert.IsTrue(CompanySaveService.TryLoadSlot(1, out GameState loaded, out string loadError), loadError);
                Assert.AreEqual(25680, loaded.Cash);
                Assert.AreEqual(750, loaded.Revenue);
                Assert.AreEqual(70, loaded.Expenses);
                Assert.AreEqual(680, loaded.Profit);
                Assert.AreEqual(3, loaded.Ledger.Count);
                Assert.AreEqual(1, loaded.Employees.Count);
                Assert.AreEqual("Catalog sale", loaded.Ledger[1].Description);
            }
            finally
            {
                if (existed)
                {
                    File.WriteAllText(path, backup);
                }
                else if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }

        private static GameState CreateCompany()
        {
            Assert.IsTrue(CompanyRules.TryCreateCompany(NewDraft(), 1892, out GameState state, out string error), error);
            return state;
        }

        private static CompanyDraft NewDraft()
        {
            return new CompanyDraft
            {
                FounderName = "Amina Rahman",
                CompanyName = "Aether Works",
                BrandName = "Aether",
                IndustryId = "telecom"
            };
        }
    }
}
