using System;

namespace TechnologyEmpire.Core
{
    [Serializable]
    public sealed class LedgerEntry
    {
        public string DateLabel;
        public string Description;
        public int Amount;
        public string Kind;
    }
}
