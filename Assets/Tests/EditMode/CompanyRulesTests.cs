using NUnit.Framework;
using TechnologyEmpire.Core;

namespace TechnologyEmpire.Tests
{
    public sealed class CompanyRulesTests
    {
        [Test]
        public void Normalize_CollapsesWhitespace()
        {
            Assert.AreEqual("Aether Works", CompanyRules.Normalize("  Aether   Works  "));
        }

        [Test]
        public void TryValidateName_RejectsShortName()
        {
            bool ok = CompanyRules.TryValidateName("Company name", "AB", out _, out string error);
            Assert.IsFalse(ok);
            Assert.IsNotNull(error);
        }

        [Test]
        public void TryCreateCompany_Creates1892State()
        {
            var draft = new CompanyDraft
            {
                FounderName = "Amina Rahman",
                CompanyName = "Aether Works",
                BrandName = "Aether",
                IndustryId = "electronics"
            };

            bool ok = CompanyRules.TryCreateCompany(draft, 1892, out GameState state, out string error);
            Assert.IsTrue(ok, error);
            Assert.AreEqual("Aether Works", state.CompanyName);
            Assert.AreEqual("Aether", state.BrandName);
            Assert.AreEqual(1892, state.Year);
            Assert.AreEqual(1, state.Month);
            Assert.AreEqual(1, state.Day);
            Assert.AreEqual(GameConstants.StartingCash, state.Cash);
            Assert.AreEqual(1, state.Month);
            Assert.AreEqual(1, state.Day);
            Assert.AreEqual(10, state.Reputation);
            Assert.AreEqual(0, state.Revenue);
            Assert.AreEqual(0, state.Expenses);
            Assert.AreEqual(0, state.Profit);
            Assert.AreEqual(1, state.Ledger.Count);
            Assert.AreEqual("Founding capital", state.Ledger[0].Description);
            Assert.AreEqual(GameConstants.StartingCash, state.Ledger[0].Amount);
            Assert.AreEqual(3, state.Activity.Count);
        }

        [Test]
        public void TryCreateCompany_RejectsLockedIndustry()
        {
            var draft = new CompanyDraft
            {
                FounderName = "Amina Rahman",
                CompanyName = "Aether Works",
                BrandName = "Aether",
                IndustryId = "auto"
            };

            bool ok = CompanyRules.TryCreateCompany(draft, 1892, out _, out string error);
            Assert.IsFalse(ok);
            StringAssert.Contains("not available in 1892", error);
        }
    }
}
