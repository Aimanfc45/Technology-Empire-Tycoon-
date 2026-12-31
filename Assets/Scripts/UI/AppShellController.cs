using System.Collections.Generic;
using TechnologyEmpire.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace TechnologyEmpire.UI
{
    [RequireComponent(typeof(PanelRenderer))]
    public sealed class AppShellController : MonoBehaviour
    {
        private PanelRenderer panelRenderer;
        private int uiVersion;
        private VisualElement root;
        private readonly List<Button> industryButtons = new List<Button>();
        private string selectedIndustryId;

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
            ShowMenu();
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
                var detail = new Label("Empty. There is no saved company in this slot.");
                detail.AddToClassList("slot-detail");
                copy.Add(title);
                copy.Add(detail);

                var loadButton = new Button();
                loadButton.name = "load-slot-" + slot;
                loadButton.text = "Load";
                loadButton.AddToClassList("secondary-button");
                loadButton.SetEnabled(false);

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

            ShowFoundedCompany();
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
            root.Q<Label>("founded-cash").text = "$" + state.Cash.ToString("N0");
            root.Q<Label>("founded-reputation").text = state.Reputation.ToString();
            SetScreen("founded-screen");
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
            string[] screens = { "menu-screen", "slots-screen", "create-screen", "founded-screen" };
            for (int i = 0; i < screens.Length; i++)
            {
                VisualElement screen = root.Q<VisualElement>(screens[i]);
                screen.style.display = screens[i] == screenName ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }
    }
}
