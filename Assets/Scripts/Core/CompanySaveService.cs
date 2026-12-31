using System;
using System.IO;
using UnityEngine;

namespace TechnologyEmpire.Core
{
    public static class CompanySaveService
    {
        public static string RootDirectory
        {
            get { return Path.Combine(Application.persistentDataPath, "saves"); }
        }

        public static string SlotPath(int slot)
        {
            return Path.Combine(RootDirectory, "slot-" + slot + ".json");
        }

        public static string AutoSavePath
        {
            get { return Path.Combine(RootDirectory, "autosave.json"); }
        }

        public static bool SlotExists(int slot)
        {
            return File.Exists(SlotPath(slot));
        }

        public static bool TrySaveSlot(int slot, GameState state, out string error)
        {
            if (slot < 1 || slot > GameConstants.SaveSlotCount)
            {
                error = "Choose save slot 1, 2, or 3.";
                return false;
            }

            return TryWrite(SlotPath(slot), state, out error);
        }

        public static bool TryAutoSave(GameState state, out string error)
        {
            return TryWrite(AutoSavePath, state, out error);
        }

        public static bool TryLoadSlot(int slot, out GameState state, out string error)
        {
            return TryRead(SlotPath(slot), out state, out error);
        }

        public static string DescribeSlot(int slot)
        {
            if (!TryLoadSlot(slot, out GameState state, out string error))
            {
                return SlotExists(slot) ? error : "Empty. There is no saved company in this slot.";
            }

            return state.CompanyName + "  ·  " + state.DateLabel + "  ·  $" + state.Cash.ToString("N0");
        }

        private static bool TryWrite(string path, GameState state, out string error)
        {
            if (state == null)
            {
                error = "No company is active.";
                return false;
            }

            FinanceLedger.Recalculate(state);
            try
            {
                Directory.CreateDirectory(RootDirectory);
                var save = new CompanySaveData
                {
                    SaveVersion = GameConstants.SaveVersion,
                    SavedAtUtc = DateTime.UtcNow.ToString("o"),
                    Company = state
                };
                File.WriteAllText(path, JsonUtility.ToJson(save, true));
                error = null;
                return true;
            }
            catch (Exception exception)
            {
                error = "Save failed: " + exception.Message;
                return false;
            }
        }

        private static bool TryRead(string path, out GameState state, out string error)
        {
            state = null;
            if (!File.Exists(path))
            {
                error = "That save slot is empty.";
                return false;
            }

            try
            {
                CompanySaveData save = JsonUtility.FromJson<CompanySaveData>(File.ReadAllText(path));
                if (save == null || save.Company == null)
                {
                    error = "The save file is incomplete.";
                    return false;
                }

                if (save.SaveVersion > GameConstants.SaveVersion)
                {
                    error = "This save was written by a newer version of the game.";
                    return false;
                }

                if (save.SaveVersion < 1)
                {
                    error = "This save version cannot be loaded.";
                    return false;
                }

                FinanceLedger.EnsureLists(save.Company);
                FinanceLedger.Recalculate(save.Company);
                state = save.Company;
                error = null;
                return true;
            }
            catch (Exception exception)
            {
                error = "Load failed: " + exception.Message;
                return false;
            }
        }
    }
}
