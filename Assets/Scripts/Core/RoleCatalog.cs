namespace TechnologyEmpire.Core
{
    public sealed class RoleDefinition
    {
        public RoleDefinition(string id, string name, int wage)
        {
            Id = id;
            Name = name;
            Wage = wage;
        }

        public string Id { get; }
        public string Name { get; }
        public int Wage { get; }
    }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class RoleCatalog
    {
        public static readonly RoleDefinition[] All =
        {
            new RoleDefinition("salesperson", "Salesperson", GameConstants.SalespersonWage),
            new RoleDefinition("clerk", "Order Clerk", GameConstants.OrderClerkWage),
            new RoleDefinition("manager", "Store Manager", GameConstants.StoreManagerWage)
        };

        public static RoleDefinition Find(string roleId)
        {
            for (int i = 0; i < All.Length; i++)
            {
                if (All[i].Id == roleId)
                {
                    return All[i];
                }
            }

            return null;
        }
    }
}
