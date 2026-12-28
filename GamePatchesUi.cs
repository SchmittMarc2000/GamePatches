using BrilliantSkies.Core;
using BrilliantSkies.Ui.Consoles;
using BrilliantSkies.Ui.Consoles.Getters;
using BrilliantSkies.Ui.Consoles.Interpretters;
using BrilliantSkies.Ui.Consoles.Interpretters.Subjective;
using BrilliantSkies.Ui.Consoles.Interpretters.Subjective.Buttons;
using BrilliantSkies.Ui.Consoles.Interpretters.Subjective.Choices;
using BrilliantSkies.Ui.Consoles.Interpretters.Subjective.Numbers;
using BrilliantSkies.Ui.Consoles.Segments;
using BrilliantSkies.Ui.Consoles.Styles;
using BrilliantSkies.Ui.Tips;
using System;

namespace GamePatches
{
    /// <summary>
    /// Options-menu screen injected by OptionsMenuPatch.
    /// </summary>
    public class GamePatchesUi : SuperScreen<GamePatchesConfig>
    {
        public GamePatchesUi(ConsoleWindow window, GamePatchesConfig config) : base(window, config)
        {
        }

        public override Content Name => new Content("GamePatches", new ToolTip("Options for the GamePatches mod."));

        public override void Build()
        {
            GamePatchesConfig config = _focus;

            ScreenSegmentTable general = CreateTableSegment(2, 3);
            general.SqueezeTable = false;
            general.NameWhereApplicable = "General";
            general.SpaceBelow = 40f;
            general.BackgroundStyleWhereApplicable = ConsoleStyles.Instance.Styles.Segments.OptionalSegmentDarkBackgroundWithHeader.Style;

            general.AddInterpretter(new SubjectiveDisplay<GamePatchesConfig>(
                config,
                M.m((GamePatchesConfig c) => $"GamePatches v{GamePatchPlugin.ModVersion}")));

            general.AddInterpretter(SubjectiveToggle<GamePatchesConfig>.Quick(config,
                "Example toggle",
                "Replace this with a real toggle setting.",
                (GamePatchesConfig c, bool b) => c.exampleToggle = b,
                (GamePatchesConfig c) => c.exampleToggle));

            general.AddInterpretter(SubjectiveFloatClampedWithBarFromMiddle<GamePatchesConfig>.Quick(config,
                0f, 100f, 25f, 5f,
                M.m((GamePatchesConfig c) => c.exampleValue),
                "Example slider",
                (GamePatchesConfig c, float f) => c.exampleValue = f,
                new ToolTip("Replace this with a real numeric setting.")));
        }
    }
}
