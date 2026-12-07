using System;
using Colossal.UI.Binding;
using Game;
using Game.SceneFlow;
using Game.UI;
using System.Collections.Generic;
using Game.Input;
using Game.UI.Menu;
using UnityEngine.InputSystem;

namespace SelectToCenter
{
    public sealed class ToolbarSystem : UISystemBase
    {
        private const string Group = "GPTSelectToCenterToolbar";
        private ProxyBinding m_LastBinding;
        private string m_HotkeyLabel;

        protected override void OnCreate()
        {
            base.OnCreate();
            BindToggle("enabled", settings => settings.Enabled, (settings, value) => settings.Enabled = value);
            BindToggle("requireHotkey", settings => settings.RequireArmForNextSelection,
                (settings, value) => settings.RequireArmForNextSelection = value);
            BindToggle("keepFocus", settings => settings.KeepFocusOnSelect,
                (settings, value) => settings.KeepFocusOnSelect = value);
            AddUpdateBinding(new GetterValueBinding<string>(Group, "selectionHotkey", ReadHotkey));
            AddBinding(new TriggerBinding(Group, "editHotkey", EditHotkey));
            AddBinding(new TriggerBinding(Group, "resetBindings", ResetBindings));
        }

        private void BindToggle(string key, Func<SelectToCenterSettings, bool> get, Action<SelectToCenterSettings, bool> set)
        {
            AddUpdateBinding(new GetterValueBinding<bool>(Group, key, () =>
            {
                var settings = Mod.Settings;
                return settings != null && get(settings);
            }));

            AddBinding(new TriggerBinding<bool>(Group, key + "Changed", value =>
            {
                var settings = ActiveSettings();
                if (settings == null || get(settings) == value)
                    return;

                set(settings, value);
                settings.ApplyAndSave();
            }));
        }

        private static SelectToCenterSettings ActiveSettings()
        {
            var game = GameManager.instance;
            if (game == null || game.gameMode != GameMode.Game || game.isGameLoading)
                return null;

            return Mod.Settings;
        }

        private string ReadHotkey()
        {
            var settings = Mod.Settings;
            if (settings == null)
                return string.Empty;

            var binding = settings.ArmNextSelectionBinding;
            if (string.IsNullOrEmpty(binding.path))
                return "Unbound";

            if (m_HotkeyLabel == null || !ProxyBinding.pathAndModifiersComparer.Equals(m_LastBinding, binding))
            {
                const InputControlPath.HumanReadableStringOptions display =
                    InputControlPath.HumanReadableStringOptions.OmitDevice;
                var parts = new List<string>();
                foreach (var modifier in binding.modifiers)
                    parts.Add(InputControlPath.ToHumanReadableString(modifier.m_Path, display));

                parts.Add(InputControlPath.ToHumanReadableString(binding.path, display));
                m_HotkeyLabel = string.Join(" + ", parts);
                m_LastBinding = binding;
            }

            return m_HotkeyLabel;
        }

        private void EditHotkey()
        {
            var settings = ActiveSettings();
            if (settings == null || Mod.ArmAction == null)
                return;

            // Use the game's capture and conflict dialog for the existing mod action.
            World.GetOrCreateSystemManaged<InputRebindingUISystem>().Start(
                settings.ArmNextSelectionBinding,
                binding =>
                {
                    if (ReferenceEquals(Mod.Settings, settings) &&
                        InputManager.instance.SetBinding(binding, out var applied))
                    {
                        settings.ArmNextSelectionBinding = applied;
                        settings.ApplyAndSave();
                    }
                });
        }

        private void ResetBindings()
        {
            var settings = ActiveSettings();
            if (settings != null)
                settings.ResetBindings = true;
        }
    }
}
