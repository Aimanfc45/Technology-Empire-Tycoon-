using System.Collections.Generic;
using TechnologyEmpire.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace TechnologyEmpire.UI
{
    [RequireComponent(typeof(PanelRenderer))]
    public sealed class AppShellController : MonoBehaviour
    {
        private static readonly string[] Screens =
        {
            "loading-screen", "menu-screen", "slots-screen", "create-screen", "founded-screen", "dashboard-screen"
        };

        private static readonly string[] DashboardPages =
        {
            "overview", "finance", "products", "stores", "online", "employees", "research", "reports", "settings"
        };

        private PanelRenderer panelRenderer;
        private int uiVersion;
        private VisualElement root;
        private readonly List<Button> industryButtons = new List<Button>();
        private string selectedIndustryId;
        private string selectedRoleId;
        private string activeDashboardPage = "overview";
        private int pendingSaveSlot;

        public VisualElement Root
        {
            get { return root; }
        }

        private void Awake()
        {
            panelRenderer = GetComponent<PanelRenderer>();
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        private void OnDestroy()
        {
            if (panelRenderer != null)
            {
                panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            }
        }

        private void OnUIReload(PanelRenderer renderer, VisualElement rootElement, int version)
        {
            if (version == uiVersion)
            {
                return;
            }

            uiVersion = version;
            root = rootElement;
            Bind();
            ShowLoading();
        }

        private void Bind()
        {
            root.Q<Button>("new-game-button").clicked += StartNewGame;
            root.Q<Button>("continue-button").clicked += ShowSlots;
            root.Q<Button>("resume-button").clicked += ResumeSession;
            root.Q<Button>("slots-back-button").clicked += ShowMenu;
            root.Q<Button>("create-back-button").clicked += ShowMenu;
            root.Q<Button>("found-company-button").clicked += FoundCompany;
            root.Q<Button>("founded-menu-button").clicked += ShowMenu;
            root.Q<Button>("founded-new-button").clicked += StartNewGame;
            root.Q<Button>("founded-dashboard-button").clicked += OpenDashboard;
            root.Q<Button>("dash-menu-button").clicked += ShowMenu;
            root.Q<Button>("settings-menu-button").clicked += ShowMenu;
            root.Q<Button>("open-store-button").clicked += OpenStore;
            root.Q<Button>("hire-employee-button").clicked += HireEmployee;
            root.Q<Button>("role-salesperson").clicked += () => SelectRole("salesperson");
            root.Q<Button>("role-clerk").clicked += () => SelectRole("clerk");
            root.Q<Button>("role-manager").clicked += () => SelectRole("manager");
            root.Q<Button>("save-slot-1").clicked += () => SaveSlot(1);
            root.Q<Button>("save-slot-2").clicked += () => SaveSlot(2);
            root.Q<Button>("save-slot-3").clicked += () => SaveSlot(3);
            root.Q<Button>("action-products").clicked += () => ShowDashboardPage("products");
            root.Q<Button>("action-stores").clicked += () => ShowDashboardPage("stores");
            root.Q<Button>("action-employees").clicked += () => ShowDashboardPage("employees");
            root.Q<Button>("action-research").clicked += () => ShowDashboardPage("research");
            root.Q<Button>("camera-reset-button").clicked += ResetCamera;
            root.Q<Button>("camera-rotate-left").clicked += () => RotateCamera(-25f);
            root.Q<Button>("camera-rotate-right").clicked += () => RotateCamera(25f);
            root.Q<Button>("camera-zoom-in").clicked += () => ZoomCamera(-4f);
            root.Q<Button>("camera-zoom-out").clicked += () => ZoomCamera(4f);
            root.Q<Button>("graphics-low").clicked += () => ApplyGraphics("Low");
            root.Q<Button>("graphics-medium").clicked += () => ApplyGraphics("Medium");
            root.Q<Button>("graphics-high").clicked += () => ApplyGraphics("High");

            for (int i = 0; i < DashboardPages.Length; i++)
            {
                string page = DashboardPages[i];
                root.Q<Button>("nav-" + page).clicked += () => ShowDashboardPage(page);
            }

            VisualElement industryList = root.Q<VisualElement>("industry-list");
            industryList.Clear();
            industryButtons.Clear();
            for (int i = 0; i < IndustryCatalog.All.Count; i++)
            {
                IndustryDefinition industry = IndustryCatalog.All[i];
                var button = new Button();
                button.name = "industry-" + industry.Id;
                button.AddToClassList("industry-card");
                button.text = industry.Name;
                bool available = industry.IsAvailableIn(GameConstants.StartingYear);
                button.SetEnabled(available);
                if (!available)
                {
                    button.text = industry.Name + "  ·  " + industry.UnlockYear;
                    button.AddToClassList("industry-card-locked");
                }

                string capturedId = industry.Id;
                button.clicked += () => SelectIndustry(capturedId);
                industryList.Add(button);
                industryButtons.Add(button);
            }
        }

        public void ShowLoading()
        {
            SetScreen("loading-screen");
            root.Q<VisualElement>("loading-fill").style.width = Length.Percent(12f);
            root.Q<Label>("loading-status").text = "Loading company systems...";
            root.schedule.Execute(() =>
            {
                if (root.Q<VisualElement>("loading-screen").resolvedStyle.display != DisplayStyle.Flex)
                {
                    return;
                }

                root.Q<VisualElement>("loading-fill").style.width = Length.Percent(68f);
                root.Q<Label>("loading-status").text = "Preparing the 1892 company desk...";
            }).StartingIn(250);
            root.schedule.Execute(() =>
            {
                if (root.Q<VisualElement>("loading-screen").resolvedStyle.display != DisplayStyle.Flex)
                {
                    return;
                }

                root.Q<VisualElement>("loading-fill").style.width = Length.Percent(100f);
                root.Q<Label>("loading-status").text = "Ready.";
                ShowMenu();
            }).StartingIn(700);
        }

        public void ShowMenu()
        {
            SetScreen("menu-screen");
            bool hasCompany = GameSession.Instance != null && GameSession.Instance.HasActiveCompany;
            root.Q<Button>("resume-button").SetEnabled(hasCompany);
            Label status = root.Q<Label>("menu-status");
            if (hasCompany)
            {
                GameState state = GameSession.Instance.Current;
                status.text = "Session company: " + state.CompanyName + "  ·  " + state.BrandName + "  ·  " + state.DateLabel;
            }
            else
            {
                status.text = "No company is active. Start a new game to found one in 1892.";
            }
        }

        public void StartNewGame()
        {
            selectedIndustryId = null;
            root.Q<TextField>("founder-field").value = string.Empty;
            root.Q<TextField>("company-field").value = string.Empty;
            root.Q<TextField>("brand-field").value = string.Empty;
            root.Q<Label>("create-error").text = string.Empty;
            root.Q<Label>("industry-summary").text = "Select one industry available in 1892.";
            RefreshIndustrySelection();
            root.Q<Label>("year-value").text = GameConstants.StartingYear.ToString();
            root.Q<Label>("capital-value").text = "$" + GameConstants.StartingCash.ToString("N0");
            SetScreen("create-screen");
        }

        public void ShowSlots()
        {
            VisualElement list = root.Q<VisualElement>("slot-list");
            list.Clear();
            for (int slot = 1; slot <= GameConstants.SaveSlotCount; slot++)
            {
                var row = new VisualElement();
                row.AddToClassList("slot-row");

                var copy = new VisualElement();
                copy.AddToClassList("slot-copy");
                var title = new Label("Save Slot " + slot);
                title.AddToClassList("slot-title");
                bool exists = CompanySaveService.SlotExists(slot);
                var detail = new Label(CompanySaveService.DescribeSlot(slot));
                detail.AddToClassList("slot-detail");
                copy.Add(title);
                copy.Add(detail);

                int capturedSlot = slot;
                var loadButton = new Button();
                loadButton.name = "load-slot-" + slot;
                loadButton.text = "Load";
                loadButton.AddToClassList("secondary-button");
                loadButton.SetEnabled(exists);
                loadButton.clicked += () => LoadSlot(capturedSlot);

                row.Add(copy);
                row.Add(loadButton);
                list.Add(row);
            }

            SetScreen("slots-screen");
        }

        public void ResumeSession()
        {
            if (GameSession.Instance == null || !GameSession.Instance.HasActiveCompany)
            {
                ShowMenu();
                return;
            }

            OpenDashboard();
        }

        public void SelectIndustry(string industryId)
        {
            IndustryDefinition industry = IndustryCatalog.Find(industryId);
            if (industry == null || !industry.IsAvailableIn(GameConstants.StartingYear))
            {
                return;
            }

            selectedIndustryId = industryId;
            root.Q<Label>("industry-summary").text = industry.Summary;
            RefreshIndustrySelection();
        }

        public void FoundCompany()
        {
            var draft = new CompanyDraft
            {
                FounderName = root.Q<TextField>("founder-field").value,
                CompanyName = root.Q<TextField>("company-field").value,
                BrandName = root.Q<TextField>("brand-field").value,
                IndustryId = selectedIndustryId
            };

            if (GameSession.Instance == null)
            {
                root.Q<Label>("create-error").text = "Game session is missing.";
                return;
            }

            if (!GameSession.Instance.TryFoundCompany(draft, out string error))
            {
                root.Q<Label>("create-error").text = error;
                return;
            }

            ShowFoundedCompany();
        }

        public void ShowFoundedCompany()
        {
            GameState state = GameSession.Instance.Current;
            root.Q<Label>("founded-company").text = state.CompanyName;
            root.Q<Label>("founded-brand").text = state.BrandName;
            root.Q<Label>("founded-founder").text = state.FounderName;
            root.Q<Label>("founded-industry").text = state.IndustryName;
            root.Q<Label>("founded-date").text = state.DateLabel;
            root.Q<Label>("founded-cash").text = Money(state.Cash);
            root.Q<Label>("founded-reputation").text = state.Reputation.ToString();
            SetScreen("founded-screen");
        }

        public void OpenDashboard()
        {
            if (GameSession.Instance == null || !GameSession.Instance.HasActiveCompany)
            {
                ShowMenu();
                return;
            }

            ShowDashboardPage("overview");
        }

        public void ShowDashboardPage(string page)
        {
            if (GameSession.Instance == null || !GameSession.Instance.HasActiveCompany)
            {
                ShowMenu();
                return;
            }

            bool known = false;
            for (int i = 0; i < DashboardPages.Length; i++)
            {
                if (DashboardPages[i] == page)
                {
                    known = true;
                    break;
                }
            }

            activeDashboardPage = known ? page : "overview";
            RefreshDashboard();
            SetScreen("dashboard-screen");

            for (int i = 0; i < DashboardPages.Length; i++)
            {
                string current = DashboardPages[i];
                VisualElement pageElement = root.Q<VisualElement>("page-" + current);
                pageElement.style.display = current == activeDashboardPage ? DisplayStyle.Flex : DisplayStyle.None;
                root.Q<Button>("nav-" + current).EnableInClassList("nav-button-active", current == activeDashboardPage);
            }
        }

        private void RefreshDashboard()
        {
            GameState state = GameSession.Instance.Current;
            root.Q<Label>("dash-company").text = state.CompanyName;
            root.Q<Label>("dash-brand").text = state.BrandName + "  ·  " + state.IndustryName;
            root.Q<Label>("dash-date").text = state.DateLabel;
            root.Q<Label>("hud-company").text = state.CompanyName;
            root.Q<Label>("hud-industry").text = state.BrandName + "  ·  " + state.IndustryName;
            root.Q<Label>("hud-cash").text = "Cash  " + Money(state.Cash);
            root.Q<Label>("hud-employees").text = "Employees  " + state.Employees.Count;
            root.Q<Label>("hud-reputation").text = "Reputation  " + state.Reputation;
            root.Q<Label>("hud-date").text = state.DateLabel;
            root.Q<Label>("dash-kicker").text = PageKicker(activeDashboardPage);
            root.Q<Label>("dash-title").text = PageTitle(activeDashboardPage);

            string cash = Money(state.Cash);
            string revenue = Money(state.Revenue);
            string expenses = Money(state.Expenses);
            string profit = Money(state.Profit);

            root.Q<Label>("kpi-cash").text = cash;
            root.Q<Label>("kpi-revenue").text = revenue;
            root.Q<Label>("kpi-expenses").text = expenses;
            root.Q<Label>("kpi-profit").text = profit;
            root.Q<Label>("kpi-reputation").text = state.Reputation.ToString();
            root.Q<Label>("kpi-date").text = state.DateLabel;
            root.Q<Label>("overview-founder").text = "Founder  ·  " + state.FounderName;
            root.Q<Label>("overview-industry").text = "Industry  ·  " + state.IndustryName;
            root.Q<Label>("overview-brand").text = "Brand  ·  " + state.BrandName;

            root.Q<Label>("chart-cash-value").text = cash;
            root.Q<Label>("chart-revenue-value").text = revenue;
            root.Q<Label>("chart-expense-value").text = expenses;
            root.Q<Label>("chart-profit-value").text = profit;
            int chartMax = Mathf.Max(state.Cash, Mathf.Max(state.Revenue, Mathf.Max(state.Expenses, Mathf.Abs(state.Profit))));
            SetBar("chart-cash-bar", state.Cash, chartMax);
            SetBar("chart-revenue-bar", state.Revenue, chartMax);
            SetBar("chart-expense-bar", state.Expenses, chartMax);
            SetBar("chart-profit-bar", Mathf.Abs(state.Profit), chartMax);

            FillLines("activity-list", state.Activity);

            root.Q<Label>("finance-capital").text = Money(FinanceLedger.OpeningCapital(state));
            root.Q<Label>("finance-cash").text = cash;
            root.Q<Label>("finance-revenue").text = revenue;
            root.Q<Label>("finance-expenses").text = expenses;
            root.Q<Label>("finance-profit").text = profit;
            root.Q<Label>("finance-cash-chart").text = cash;
            root.Q<Label>("finance-revenue-chart").text = revenue;
            root.Q<Label>("finance-expense-chart").text = expenses;
            root.Q<Label>("finance-profit-chart").text = profit;
            SetBar("finance-cash-bar", state.Cash, chartMax);
            SetBar("finance-revenue-bar", state.Revenue, chartMax);
            SetBar("finance-expense-bar", state.Expenses, chartMax);
            SetBar("finance-profit-bar", Mathf.Abs(state.Profit), chartMax);
            var ledgerLines = new List<string>();
            for (int i = 0; i < state.Ledger.Count; i++)
            {
                LedgerEntry entry = state.Ledger[i];
                string sign = entry.Amount < 0 ? "-" : "+";
                ledgerLines.Add(entry.DateLabel + "  ·  " + entry.Description + "  ·  " + sign + Money(Mathf.Abs(entry.Amount)));
            }

            FillLines("ledger-list", ledgerLines);

            root.Q<Label>("products-industry").text = state.IndustryName;
            root.Q<Label>("stores-cash").text = "Opening a store records an operating cost of " + Money(GameConstants.StoreOpenCost) + ". Cash available: " + cash + ".";
            RefreshStores(state);
            int payroll = 0;
            var employeeLines = new System.Collections.Generic.List<string>();
            for (int i = 0; i < state.Employees.Count; i++)
            {
                EmployeeRecord employee = state.Employees[i];
                payroll += employee.Wage;
                employeeLines.Add(employee.Name + "  ·  " + employee.RoleName + "  ·  " + Money(employee.Wage));
            }

            root.Q<Label>("employees-payroll").text = "Payroll recorded from hiring: " + Money(payroll) + ".";
            FillLines("employee-list", employeeLines);
            root.Q<Label>("employee-empty").style.display = state.Employees.Count == 0 ? DisplayStyle.Flex : DisplayStyle.None;
            root.Q<Label>("research-industry").text = "Industry  ·  " + state.IndustryName;

            root.Q<Label>("report-company").text = "Company: " + state.CompanyName + "  ·  Brand: " + state.BrandName;
            root.Q<Label>("report-date").text = "Date: " + state.DateLabel;
            root.Q<Label>("report-cash").text = "Cash: " + cash;
            root.Q<Label>("report-revenue").text = "Revenue: " + revenue;
            root.Q<Label>("report-expenses").text = "Expenses: " + expenses;
            root.Q<Label>("report-profit").text = "Profit: " + profit;
            root.Q<Label>("report-reputation").text = "Reputation: " + state.Reputation;
            root.Q<Label>("report-industry").text = "Industry: " + state.IndustryName + "  ·  Founder: " + state.FounderName;

            root.Q<Label>("settings-company").text = "Company: " + state.CompanyName;
            root.Q<Label>("settings-brand").text = "Brand: " + state.BrandName;
            root.Q<Label>("settings-founder").text = "Founder: " + state.FounderName;
            root.Q<Label>("settings-graphics").text = "Graphics: " + TechnologyEmpire.World.GraphicsPresets.Current;
        }

        public void ResetCamera()
        {
            if (TechnologyEmpire.World.HeadquartersWorld.Instance != null && TechnologyEmpire.World.HeadquartersWorld.Instance.CameraController != null)
            {
                TechnologyEmpire.World.HeadquartersWorld.Instance.CameraController.ResetView();
            }
        }

        public void RotateCamera(float degrees)
        {
            if (TechnologyEmpire.World.HeadquartersWorld.Instance != null && TechnologyEmpire.World.HeadquartersWorld.Instance.CameraController != null)
            {
                TechnologyEmpire.World.HeadquartersWorld.Instance.CameraController.RotateBy(degrees);
            }
        }

        public void ZoomCamera(float amount)
        {
            if (TechnologyEmpire.World.HeadquartersWorld.Instance != null && TechnologyEmpire.World.HeadquartersWorld.Instance.CameraController != null)
            {
                TechnologyEmpire.World.HeadquartersWorld.Instance.CameraController.ZoomBy(amount);
            }
        }

        public void ApplyGraphics(string preset)
        {
            TechnologyEmpire.World.GraphicsPresets.Apply(preset);
            if (root != null)
            {
                root.Q<Label>("settings-graphics").text = "Graphics: " + TechnologyEmpire.World.GraphicsPresets.Current;
            }
        }

        public void SelectRole(string roleId)
        {
            selectedRoleId = roleId;
            root.Q<Button>("role-salesperson").EnableInClassList("nav-button-active", roleId == "salesperson");
            root.Q<Button>("role-clerk").EnableInClassList("nav-button-active", roleId == "clerk");
            root.Q<Button>("role-manager").EnableInClassList("nav-button-active", roleId == "manager");
        }

        public void HireEmployee()
        {
            if (!GameSession.Instance.TryHireEmployee(root.Q<TextField>("employee-name-field").value, selectedRoleId, out string error))
            {
                root.Q<Label>("employee-error").text = error;
                return;
            }

            root.Q<TextField>("employee-name-field").value = string.Empty;
            root.Q<Label>("employee-error").text = string.Empty;
            ShowDashboardPage("employees");
        }

        public void OpenStore()
        {
            if (!GameSession.Instance.TryOpenStore(root.Q<TextField>("store-name-field").value, out string error))
            {
                root.Q<Label>("store-error").text = error;
                return;
            }

            root.Q<TextField>("store-name-field").value = string.Empty;
            root.Q<Label>("store-error").text = string.Empty;
            ShowDashboardPage("stores");
        }

        public void SaveSlot(int slot)
        {
            if (CompanySaveService.SlotExists(slot) && pendingSaveSlot != slot)
            {
                pendingSaveSlot = slot;
                root.Q<Label>("finance-status").text = "Slot " + slot + " already has a company. Press Save Slot " + slot + " again to overwrite it.";
                return;
            }

            pendingSaveSlot = 0;
            if (!GameSession.Instance.TrySaveSlot(slot, out string error))
            {
                root.Q<Label>("finance-status").text = error;
                return;
            }

            root.Q<Label>("finance-status").text = "Saved financial records and company data to Slot " + slot + ".";
        }

        public void LoadSlot(int slot)
        {
            if (!GameSession.Instance.TryLoadSlot(slot, out string error))
            {
                ShowSlots();
                return;
            }

            OpenDashboard();
        }

        private void RefreshStores(GameState state)
        {
            var lines = new System.Collections.Generic.List<string>();
            for (int i = 0; i < state.Stores.Count; i++)
            {
                StoreRecord store = state.Stores[i];
                lines.Add(store.Name + "  ·  " + Money(store.OpenCost) + "  ·  Open");
            }

            FillLines("store-list", lines);
            root.Q<Label>("store-empty").style.display = state.Stores.Count == 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void FillLines(string listName, List<string> lines)
        {
            VisualElement list = root.Q<VisualElement>(listName);
            list.Clear();
            for (int i = 0; i < lines.Count; i++)
            {
                var label = new Label(lines[i]);
                label.AddToClassList("activity-row");
                list.Add(label);
            }
        }

        private void SetBar(string barName, int value, int max)
        {
            float percent = max <= 0 || value <= 0 ? 3f : Mathf.Clamp(value * 100f / max, 6f, 100f);
            root.Q<VisualElement>(barName).style.height = Length.Percent(percent);
        }

        private static string PageKicker(string page)
        {
            switch (page)
            {
                case "finance": return "FINANCE";
                case "products": return "PRODUCTS";
                case "stores": return "STORES";
                case "online": return "ONLINE SHOP";
                case "employees": return "EMPLOYEES";
                case "research": return "RESEARCH";
                case "reports": return "REPORTS";
                case "settings": return "SETTINGS";
                default: return "OVERVIEW";
            }
        }

        private static string PageTitle(string page)
        {
            switch (page)
            {
                case "finance": return "Cash and Ledger";
                case "products": return "Product Catalog";
                case "stores": return "Store Management";
                case "online": return "Mail-Order Desk";
                case "employees": return "Employee Management";
                case "research": return "Research & Development";
                case "reports": return "Company Reports";
                case "settings": return "Settings";
                default: return "Management Dashboard";
            }
        }

        private static string Money(int amount)
        {
            return "$" + amount.ToString("N0");
        }

        private void RefreshIndustrySelection()
        {
            for (int i = 0; i < industryButtons.Count; i++)
            {
                Button button = industryButtons[i];
                bool selected = button.name == "industry-" + selectedIndustryId;
                button.EnableInClassList("industry-card-selected", selected);
            }
        }

        private void SetScreen(string screenName)
        {
            for (int i = 0; i < Screens.Length; i++)
            {
                VisualElement screen = root.Q<VisualElement>(Screens[i]);
                screen.style.display = Screens[i] == screenName ? DisplayStyle.Flex : DisplayStyle.None;
            }

            bool world = screenName == "dashboard-screen";
            root.EnableInClassList("shell-world", world);
            root.style.backgroundColor = world ? new Color(0f, 0f, 0f, 0f) : new Color(0.031f, 0.102f, 0.2f, 1f);
            VisualElement shell = root.Q<VisualElement>("shell");
            if (shell != null)
            {
                shell.style.backgroundColor = world ? new Color(0f, 0f, 0f, 0f) : new Color(0.031f, 0.102f, 0.2f, 1f);
            }
            VisualElement dashboard = root.Q<VisualElement>("dashboard-screen");
            VisualElement main = root.Q<VisualElement>(className: "dash-main");
            if (dashboard != null)
            {
                dashboard.style.backgroundColor = world ? new Color(0f, 0f, 0f, 0f) : StyleKeyword.Null;
            }

            if (main != null)
            {
                main.style.backgroundColor = world ? new Color(0f, 0f, 0f, 0f) : StyleKeyword.Null;
            }
        }
    }
}
