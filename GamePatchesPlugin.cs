using BrilliantSkies.Core.Logger;
using BrilliantSkies.Modding;
using HarmonyLib;
using System;

namespace GamePatches
{
    /// <summary>
    /// Entry point loaded by From The Depths' GamePlugin loader.
    /// Harmony patches are registered in OnLoad before the game starts.
    /// </summary>
    public class GamePatchPlugin : GamePlugin
    {
        public static readonly Version ModVersion = new Version(1, 0, 0);

        public void OnLoad()
        {
            var harmony = new Harmony("GamePatches");
            harmony.PatchAll();
            AdvLogger.LogInfo($"[GamePatches] Loaded v{ModVersion}.");
        }

        public void OnStart()
        {
        }

        public void OnSave()
        {
        }

        public string name
        {
            get { return "GamePatch"; }
        }

        public Version version
        {
            get { return ModVersion; }
        }
    }
}
