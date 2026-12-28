using BrilliantSkies.PlayerProfiles;
using BrilliantSkies.Ui.Consoles;
using BrilliantSkies.Ui.Consoles.Examples;
using HarmonyLib;

namespace GamePatches
{
    /// <summary>
    /// Adds the mod options page to the game's Options menu.
    /// </summary>
    [HarmonyPatch(typeof(OptionsMenuUi))]
    public static class OptionsMenuPatch
    {
        [HarmonyPatch("BuildInterface")]
        [HarmonyPostfix]
        static void BuildInterface(ref ConsoleWindow __result)
        {
            GamePatchesConfig config = ProfileManager.Instance?.GetModule<GamePatchesConfig>();
            if (config == null || __result == null) return;
            __result.AllScreens.Add(new GamePatchesUi(__result, config));
        }
    }
}
