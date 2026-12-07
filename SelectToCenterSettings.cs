using Colossal;
using Colossal.IO.AssetDatabase;
using Game.Input;
using Game.Modding;
using Game.Settings;
using Game.UI;
using System.Collections.Generic;

namespace SelectToCenter
{
    [FileLocation("SelectToCenter")]
    [SettingsUIGroupOrder(kGeneralGroup, kKeybindingGroup)]
    [SettingsUIShowGroupName(kGeneralGroup, kKeybindingGroup)]
    [SettingsUIKeyboardAction(
        Mod.kArmActionName,
        ActionType.Button,
        usages: new string[] { Usages.kMenuUsage, "SelectToCenterArmNextSelection" },
        interactions: new string[] { "UIButton" })]
    public class SelectToCenterSettings : ModSetting
    {
        public const string kSection = "Main";
        public const string kGeneralGroup = "General";
        public const string kKeybindingGroup = "Key Binding";

        public const float kHoldSeconds = 0.444f;

        public SelectToCenterSettings(IMod mod) : base(mod)
        {
            SetDefaults();
        }

        [SettingsUISection(kSection, kGeneralGroup)]
        public bool Enabled { get; set; }

        [SettingsUISection(kSection, kGeneralGroup)]
        public bool RequireArmForNextSelection { get; set; }

        [SettingsUISection(kSection, kGeneralGroup)]
        public bool KeepFocusOnSelect { get; set; }

        [SettingsUIKeyboardBinding(BindingKeyboard.Z, Mod.kArmActionName, shift: true, alt: true)]
        [SettingsUISection(kSection, kKeybindingGroup)]
        public ProxyBinding ArmNextSelectionBinding { get; set; }

        [SettingsUISection(kSection, kKeybindingGroup)]
        public bool ResetBindings
        {
            set { ResetKeyBindings(); }
        }

        public override void SetDefaults()
        {
            Enabled = true;
            RequireArmForNextSelection = false;
            KeepFocusOnSelect = false;
        }
    }

    public class LocaleEN : IDictionarySource
    {
        private readonly SelectToCenterSettings m_Setting;

        public LocaleEN(SelectToCenterSettings setting)
        {
            m_Setting = setting;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(
            IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), "GPT's Select to Center" },
                { m_Setting.GetOptionTabLocaleID(SelectToCenterSettings.kSection), "Main" },

                { m_Setting.GetOptionGroupLocaleID(SelectToCenterSettings.kGeneralGroup), "General" },
                { m_Setting.GetOptionGroupLocaleID(SelectToCenterSettings.kKeybindingGroup), "Key Binding" },

                { m_Setting.GetOptionLabelLocaleID(nameof(SelectToCenterSettings.Enabled)), "Enabled" },
                { m_Setting.GetOptionDescLocaleID(nameof(SelectToCenterSettings.Enabled)), "Turn the mod on or off." },

                { m_Setting.GetOptionLabelLocaleID(nameof(SelectToCenterSettings.RequireArmForNextSelection)), "Only center when the arm hotkey is pressed before selecting an object" },
                { m_Setting.GetOptionDescLocaleID(nameof(SelectToCenterSettings.RequireArmForNextSelection)), "When off, the mod centers on every selected object" },

                { m_Setting.GetOptionLabelLocaleID(nameof(SelectToCenterSettings.KeepFocusOnSelect)), "Keep object in focus when selecting (Will not work w/game controllers)" },
                { m_Setting.GetOptionDescLocaleID(nameof(SelectToCenterSettings.KeepFocusOnSelect)), "Keep object in focus when selecting (Will not work w/game controllers)" },

                { m_Setting.GetOptionLabelLocaleID(nameof(SelectToCenterSettings.ArmNextSelectionBinding)), "Arm next selection hotkey" },
                { m_Setting.GetOptionDescLocaleID(nameof(SelectToCenterSettings.ArmNextSelectionBinding)), "Press the configured hotkey, then select an object to center it" },

                { m_Setting.GetOptionLabelLocaleID(nameof(SelectToCenterSettings.ResetBindings)), "Reset key bindings" },
                { m_Setting.GetOptionDescLocaleID(nameof(SelectToCenterSettings.ResetBindings)), "Reset all GPT's Select to Center key bindings." },

                { m_Setting.GetBindingKeyLocaleID(Mod.kArmActionName), "Arm next selection key" },
                { m_Setting.GetBindingMapLocaleID(), "GPT's Select to Center key bindings" },
            };
        }

        public void Unload()
        {
        }
    }
}