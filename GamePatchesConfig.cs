using BrilliantSkies.PlayerProfiles;
using System;
using System.Collections.Generic;

namespace GamePatches
{
    /// <summary>
    /// Profile-backed settings backend for the mod. The game's ProfileManager loads and saves
    /// this module automatically in the player profile; access it with
    /// ProfileManager.Instance.GetModule&lt;GamePatchesConfig&gt;().
    /// </summary>
    public class GamePatchesConfig : ProfileModule<GamePatchesConfig.InternalData>
    {
        public class InternalData
        {
            // Example settings; replace/add real settings here and expose mirror properties below.
            public bool exampleToggle { get; set; } = true;
            public float exampleValue { get; set; } = 25f;
        }

        public override ModuleType ModuleType => ModuleType.Options;
        protected override string FilenameAndExtension => "profile.GamePatchesConfig";

        public bool exampleToggle
        {
            get => Internal.exampleToggle;
            set => Internal.exampleToggle = value;
        }

        public float exampleValue
        {
            get => Internal.exampleValue;
            set => Internal.exampleValue = value;
        }
    }
}
