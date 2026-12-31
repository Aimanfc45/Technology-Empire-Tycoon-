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
            return true;
        }
    }
}
