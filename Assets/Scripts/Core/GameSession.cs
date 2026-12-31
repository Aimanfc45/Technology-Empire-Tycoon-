using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace TechnologyEmpire.Core
{
    [AutoStaticsCleanup]
    public sealed partial class GameSession : MonoBehaviour
    {
        public static GameSession Instance { get; private set; }

        public GameState Current { get; private set; }

        public bool HasActiveCompany
        {
            get { return Current != null; }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
        }

        public void Clear()
        {
            Current = null;
        }

        public bool TryFoundCompany(CompanyDraft draft, out string error)
        {
            if (!CompanyRules.TryCreateCompany(draft, GameConstants.StartingYear, out GameState state, out error))
            {
                return false;
            }

            Current = state;
            CompanySaveService.TryAutoSave(Current, out _);
            return true;
        }

        public bool TryLoadSlot(int slot, out string error)
        {
            if (!CompanySaveService.TryLoadSlot(slot, out GameState state, out error))
            {
                return false;
            }

            Current = state;
            return true;
        }

        public bool TrySaveSlot(int slot, out string error)
        {
            return CompanySaveService.TrySaveSlot(slot, Current, out error);
        }

        public bool TryRecordIncome(string description, int amount, out string error)
        {
            if (!FinanceLedger.TryRecordIncome(Current, description, amount, out error))
            {
                return false;
            }

            CompanySaveService.TryAutoSave(Current, out _);
            return true;
        }

        public bool TryHireEmployee(string employeeName, string roleId, out string error)
        {
            if (!CompanyRules.TryValidateName("Employee name", employeeName, out string normalized, out error))
            {
                return false;
            }

            RoleDefinition role = RoleCatalog.Find(roleId);
            if (role == null)
            {
                error = "Choose a role before hiring.";
                return false;
            }

            if (!FinanceLedger.TryRecordExpense(Current, "Payroll: " + normalized + ", " + role.Name, role.Wage, out error))
            {
                return false;
            }

            Current.Employees.Add(new EmployeeRecord
            {
                Name = normalized,
                RoleId = role.Id,
                RoleName = role.Name,
                Wage = role.Wage
            });
            CompanySaveService.TryAutoSave(Current, out _);
            error = null;
            return true;
        }

        public bool TryOpenStore(string storeName, out string error)
        {
            if (!CompanyRules.TryValidateName("Store name", storeName, out string normalized, out error))
            {
                return false;
            }

            if (!FinanceLedger.TryRecordExpense(Current, "Store operating cost: " + normalized, GameConstants.StoreOpenCost, out error))
            {
                return false;
            }

            Current.Stores.Add(new StoreRecord
            {
                Name = normalized,
                OpenCost = GameConstants.StoreOpenCost
            });
            CompanySaveService.TryAutoSave(Current, out _);
            error = null;
            return true;
        }
    }
}
