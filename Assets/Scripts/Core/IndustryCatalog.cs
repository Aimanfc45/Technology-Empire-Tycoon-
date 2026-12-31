using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

namespace TechnologyEmpire.Core
{
    public sealed class IndustryDefinition
    {
        public IndustryDefinition(string id, string name, string summary, int unlockYear)
        {
            Id = id;
            Name = name;
            Summary = summary;
            UnlockYear = unlockYear;
        }

        public string Id { get; }
        public string Name { get; }
        public string Summary { get; }
        public int UnlockYear { get; }

        public bool IsAvailableIn(int year)
        {
            return year >= UnlockYear;
        }
    }

    [NoAutoStaticsCleanup]
    public static partial class IndustryCatalog
    {
        public static readonly IReadOnlyList<IndustryDefinition> All = new[]
        {
            new IndustryDefinition("electronics", "Electronics & Telephone", "Telegraph gear, early telephones and electric lighting.", 1892),
            new IndustryDefinition("telecom", "Telecommunications", "Lines, switchboards and message services.", 1892),
            new IndustryDefinition("home", "Home Equipment", "Mechanical household goods. Electric appliances unlock later.", 1892),
            new IndustryDefinition("energy", "Energy", "Dynamos and small generation equipment.", 1892),
            new IndustryDefinition("medical", "Medical Technology", "Locked until the mid-1890s.", 1895),
            new IndustryDefinition("auto", "Automotive", "Locked until the first commercial motor cars.", 1896)
        };

        public static IndustryDefinition Find(string id)
        {
            for (int i = 0; i < All.Count; i++)
            {
                if (All[i].Id == id)
                {
                    return All[i];
                }
            }

            return null;
        }
    }
}
