using System;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace VitalStatsHud
{
    public sealed class ModEntry : Mod
    {
        private ModConfig config = new();
        private readonly HudRenderer renderer = new();
        private bool isRepositioning;

        public override void Entry(IModHelper helper)
        {
            this.config = helper.ReadConfig<ModConfig>();

            helper.Events.GameLoop.GameLaunched += this.OnGameLaunched;
            helper.Events.Display.RenderedHud += this.OnRenderedHud;
            helper.Events.Input.ButtonPressed += this.OnButtonPressed;
            helper.Events.Input.ButtonReleased += this.OnButtonReleased;
        }

        private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
        {
            var gmcm = this.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (gmcm is null)
                return;

            gmcm.Register(
                mod: this.ModManifest,
                reset: () => this.config = new ModConfig(),
                save: () => this.Helper.WriteConfig(this.config)
            );

            gmcm.AddBoolOption(
                mod: this.ModManifest,
                name: () => "Enabled",
                tooltip: () => "Show or hide the numeric health and energy HUD.",
                getValue: () => this.config.Enabled,
                setValue: val => this.config.Enabled = val
            );

            gmcm.AddBoolOption(
                mod: this.ModManifest,
                name: () => "Always Show Health",
                tooltip: () => "Keep the health counter visible even when at full health outside combat.",
                getValue: () => this.config.AlwaysShowHealth,
                setValue: val => this.config.AlwaysShowHealth = val
            );

            gmcm.AddNumberOption(
                mod: this.ModManifest,
                name: () => "HUD Scale",
                tooltip: () => "Adjust the size of the icons and numbers.",
                getValue: () => this.config.UiScale,
                setValue: val => this.config.UiScale = val,
                min: 0.5f,
                max: 3.0f,
                interval: 0.1f
            );

            gmcm.AddKeybind(
                mod: this.ModManifest,
                name: () => "Toggle HUD Key",
                getValue: () => this.config.ToggleKey,
                setValue: val => this.config.ToggleKey = val
            );

            gmcm.AddKeybind(
                mod: this.ModManifest,
                name: () => "Reposition HUD Key",
                tooltip: () => "Hold this key to preview and move the HUD to your cursor.",
                getValue: () => this.config.RepositionKey,
                setValue: val => this.config.RepositionKey = val
            );

            gmcm.AddNumberOption(
                mod: this.ModManifest,
                name: () => "Horizontal Position (X)",
                getValue: () => this.config.HudX,
                setValue: val => this.config.HudX = val
            );

            gmcm.AddNumberOption(
                mod: this.ModManifest,
                name: () => "Vertical Position (Y)",
                getValue: () => this.config.HudY,
                setValue: val => this.config.HudY = val
            );
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsPlayerFree)
                return;

            if (e.Button == this.config.ToggleKey)
            {
                this.config.Enabled = !this.config.Enabled;
                this.Helper.WriteConfig(this.config);
            }
            else if (e.Button == this.config.RepositionKey)
            {
                this.isRepositioning = true;
            }
        }

        private void OnButtonReleased(object? sender, ButtonReleasedEventArgs e)
        {
            if (e.Button == this.config.RepositionKey && this.isRepositioning)
            {
                Vector2 scaledPos = GetScaledCursorPosition();
                this.config.HudX = MathF.Round(scaledPos.X);
                this.config.HudY = MathF.Round(scaledPos.Y);
                this.isRepositioning = false;
                this.Helper.WriteConfig(this.config);
            }
        }

        private void OnRenderedHud(object? sender, RenderedHudEventArgs e)
        {
            if (!Context.IsWorldReady || !this.config.Enabled)
                return;

            Vector2 savedOrigin = new(this.config.HudX, this.config.HudY);
            this.renderer.Draw(e.SpriteBatch, this.config, savedOrigin, 1f);

            if (this.isRepositioning)
            {
                this.renderer.Draw(e.SpriteBatch, this.config, GetScaledCursorPosition(), 0.5f);
            }
        }

        private Vector2 GetScaledCursorPosition()
        {
            // ScreenPixels returns true unscaled window pixels regardless of Game1.uiMode or world zoom
            Vector2 rawPixels = this.Helper.Input.GetCursorPosition().ScreenPixels;
            return Utility.ModifyCoordinatesForUIScale(rawPixels);
        }
    }
}
