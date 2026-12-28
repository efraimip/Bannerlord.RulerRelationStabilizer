using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;
using MCM.Common;

namespace RulerRelationStabilizer
{
    public sealed class Settings : AttributeGlobalSettings<Settings>
    {
        public override string Id => "RulerRelationStabilizer_v1";
        public override string DisplayName => "Ruler Relation Stabilizer";
        public override string FolderName => "RulerRelationStabilizer";
        public override string FormatType => "json2";

        // ==========================================
        // GLOBAL SCOPE SETTING
        // ==========================================
        [SettingPropertyBool(
            "Apply to All Lords in Kingdom/Clan",
            Order = 0,
            RequireRestart = false,
            HintText = "ON: Applies to all adult nobles in every vassal clan (recommended for True Noble Opinion). OFF: Applies only between the Kingdom Ruler and the Clan Leader of each vassal clan.")]
        [SettingPropertyGroup("General")]
        public bool ApplyToAllLords { get; set; } = true;

        // ==========================================
        // SECTION 1: NEW GAME START (Header Toggle)
        // ==========================================
        [SettingPropertyBool(
            "Relationship Change at Game Start",
            IsToggle = true,
            Order = 0,
            RequireRestart = false,
            HintText = "Master toggle: Enable or disable relationship adjustments when a new campaign starts.")]
        [SettingPropertyGroup("1. Relationship Change at Game Start", GroupOrder = 1)]
        public bool EnableGameStartChange { get; set; } = true;

        [SettingPropertyDropdown(
            "Game Start Mode",
            Order = 1,
            RequireRestart = false,
            HintText = "1) Add value to existing relationship. 2) Set exact relationship value (clamped -100 to 100).")]
        [SettingPropertyGroup("1. Relationship Change at Game Start")]
        public Dropdown<string> GameStartMode { get; set; } = new Dropdown<string>(new[]
        {
            "Add value to relationship",
            "Set exact relationship value"
        }, selectedIndex: 1);

        [SettingPropertyInteger(
            "Game Start Relationship Value",
            minValue: -100,
            maxValue: 100,
            Order = 2,
            RequireRestart = false,
            HintText = "Amount to add or exact value to set at new game creation (-100 to +100).")]
        [SettingPropertyGroup("1. Relationship Change at Game Start")]
        public int GameStartValue { get; set; } = 20;

        // ==========================================
        // SECTION 2: DAILY TICK (Header Toggle)
        // ==========================================
        [SettingPropertyBool(
            "Relationship Change Per Day",
            IsToggle = true,
            Order = 0,
            RequireRestart = false,
            HintText = "Master toggle: Enable or disable daily relationship drift between rulers and vassals.")]
        [SettingPropertyGroup("2. Relationship Change Per Day", GroupOrder = 2)]
        public bool EnableDailyChange { get; set; } = true;

        [SettingPropertyInteger(
            "Relationship Gain Per Day",
            minValue: -10,
            maxValue: 10,
            Order = 1,
            RequireRestart = false,
            HintText = "Daily relationship change applied every in-game day (-10 to +10).")]
        [SettingPropertyGroup("2. Relationship Change Per Day")]
        public int DailyRelationGain { get; set; } = 1;

        [SettingPropertyInteger(
            "Daily Target Cap",
            minValue: -100,
            maxValue: 100,
            Order = 2,
            RequireRestart = false,
            HintText = "Daily gain stops rising once relation reaches this cap (or stops dropping once at/below this floor when daily gain is negative).")]
        [SettingPropertyGroup("2. Relationship Change Per Day")]
        public int DailyTargetCap { get; set; } = 40;
    }
}
