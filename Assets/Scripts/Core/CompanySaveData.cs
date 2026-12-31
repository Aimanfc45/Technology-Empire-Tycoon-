using System;

namespace TechnologyEmpire.Core
{
    [Serializable]
    public sealed class CompanySaveData
    {
        public int SaveVersion;
        public string SavedAtUtc;
        public GameState Company;
    }
}
