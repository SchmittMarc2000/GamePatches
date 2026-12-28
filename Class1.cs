using BrilliantSkies.Modding;
using BrilliantSkies.Ui.Tips;
using HarmonyLib;
using System;


namespace QolMod
{
    public class QolMod : GamePlugin
    {
        public void OnLoad()
        {
            Harmony HarmonyPatches = new Harmony("GamePatch");
            HarmonyPatches.PatchAll();
        }
        public void OnStart()
        {

        }
        public void OnSave()
        {
        }

        public string name
        {
            get { return "QolMod"; }
        }

        public Version version
        {
            get { return new Version(1, 0); }
        }
    }
}