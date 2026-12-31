using System;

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

        public static GameState CreateNew(string founderName, string companyName, string brandName, IndustryDefinition industry)
        {
            return new GameState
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
                Reputation = 10
            };
        }

        public string DateLabel
        {
            get { return Day.ToString("00") + "/" + Month.ToString("00") + "/" + Year; }
        }
    }
}
