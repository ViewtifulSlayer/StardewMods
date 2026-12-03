using StardewModdingAPI;

namespace VitalStatsHud
{
    public sealed class ModConfig
    {
            public bool Enabled { get; set; } = true;

            public bool AlwaysShowHealth { get; set; } = false;

            public float HudX { get; set; } =  32f;

            public float HudY { get; set; } = 32f;
            
            public float UiScale { get; set; } = 1.0f;

            public SButton ToggleKey { get; set; } = SButton.P;

            public SButton RepositionKey { get; set; } = SButton.O;
    }
}
