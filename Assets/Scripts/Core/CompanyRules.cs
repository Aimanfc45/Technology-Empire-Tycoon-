using System.Text;

namespace TechnologyEmpire.Core
{
    public static class CompanyRules
    {
        public static string Normalize(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            var builder = new StringBuilder(value.Length);
            var pendingSpace = false;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsWhiteSpace(c))
                {
                    pendingSpace = builder.Length > 0;
                    continue;
                }

                if (pendingSpace)
                {
                    builder.Append(' ');
                    pendingSpace = false;
                }

                builder.Append(c);
            }

            return builder.ToString();
        }

        public static bool TryValidateName(string label, string raw, out string normalized, out string error)
        {
            normalized = Normalize(raw);
            if (normalized.Length < GameConstants.MinNameLength)
            {
                error = label + " must be at least " + GameConstants.MinNameLength + " characters.";
                return false;
            }

            if (normalized.Length > GameConstants.MaxNameLength)
            {
                error = label + " must be " + GameConstants.MaxNameLength + " characters or fewer.";
                return false;
            }

            for (int i = 0; i < normalized.Length; i++)
            {
                char c = normalized[i];
                if (!(char.IsLetterOrDigit(c) || c == ' ' || c == '-' || c == '\''))
                {
                    error = label + " can use letters, numbers, spaces, hyphens and apostrophes only.";
                    return false;
                }
            }

            error = null;
            return true;
        }

        public static bool TryCreateCompany(CompanyDraft draft, int year, out GameState state, out string error)
        {
            state = null;
            if (draft == null)
            {
                error = "Company details are missing.";
                return false;
            }

            if (!TryValidateName("Founder name", draft.FounderName, out string founder, out error))
            {
                return false;
            }

            if (!TryValidateName("Company name", draft.CompanyName, out string company, out error))
            {
                return false;
            }

            if (!TryValidateName("Brand name", draft.BrandName, out string brand, out error))
            {
                return false;
            }

            IndustryDefinition industry = IndustryCatalog.Find(draft.IndustryId);
            if (industry == null)
            {
                error = "Choose a starting industry.";
                return false;
            }

            if (!industry.IsAvailableIn(year))
            {
                error = industry.Name + " is not available in " + year + ".";
                return false;
            }

            state = GameState.CreateNew(founder, company, brand, industry);
            error = null;
            return true;
        }
    }
}
