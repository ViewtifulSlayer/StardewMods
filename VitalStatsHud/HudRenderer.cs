using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;

namespace VitalStatsHud
{
    internal sealed class HudRenderer
    {
        private static readonly Rectangle EnergyIconSource = new(0, 411, 16, 16);
        private static readonly Rectangle HealthIconSource = new(16, 411, 16, 16);
        private const float BaseIconSize = 32f;
        private const float RowSpacing = 4f;

        public void Draw(SpriteBatch spriteBatch, ModConfig config, Vector2 origin, float alpha)
        {
            SpriteFont font = Game1.smallFont;
            float scale = config.UiScale;

            int currentHealth = Game1.player.health;
            int maxHealth = Game1.player.maxHealth;
            int currentStamina = (int)Math.Ceiling(Game1.player.stamina);
            int maxStamina = Game1.player.MaxStamina;

            string curHpText = currentHealth.ToString();
            string maxHpText = maxHealth.ToString();
            string curStamText = currentStamina.ToString();
            string maxStamText = maxStamina.ToString();

            // Dynamically align columns based on actual max values (supports 4+ digits from other mods)
            float leftColWidth = Math.Max(
                font.MeasureString(maxHpText).X,
                font.MeasureString(maxStamText).X
            ) * scale;

            float slashWidth = font.MeasureString("/").X * scale;
            float iconAdvance = (BaseIconSize + 6f) * scale;
            float slashOffsetX = iconAdvance + leftColWidth + (2f * scale);
            float rightColOffsetX = slashOffsetX + slashWidth + (2f * scale);

            Vector2 cursor = origin;

            if (Game1.showingHealth || config.AlwaysShowHealth)
            {
                float healthRatio = maxHealth > 0 ? Math.Clamp((float)currentHealth / maxHealth, 0f, 1f) : 1f;
                Color hpColor = Utility.getRedToGreenLerpColor(healthRatio);

                this.DrawStatRow(
                    spriteBatch,
                    font,
                    HealthIconSource,
                    curHpText,
                    maxHpText,
                    cursor,
                    iconAdvance,
                    leftColWidth,
                    slashOffsetX,
                    rightColOffsetX,
                    scale,
                    hpColor,
                    alpha
                );

                cursor.Y += (BaseIconSize + RowSpacing) * scale;
            }

            float staminaRatio = maxStamina > 0 ? Math.Clamp((float)currentStamina / maxStamina, 0f, 1f) : 1f;
            Color stamColor = Utility.getRedToGreenLerpColor(staminaRatio);

            this.DrawStatRow(
                spriteBatch,
                font,
                EnergyIconSource,
                curStamText,
                maxStamText,
                cursor,
                iconAdvance,
                leftColWidth,
                slashOffsetX,
                rightColOffsetX,
                scale,
                stamColor,
                alpha
            );
        }

        private void DrawStatRow(
            SpriteBatch spriteBatch,
            SpriteFont font,
            Rectangle iconSource,
            string currentText,
            string maxText,
            Vector2 rowOrigin,
            float iconAdvance,
            float leftColWidth,
            float slashOffsetX,
            float rightColOffsetX,
            float scale,
            Color textColor,
            float alpha)
        {
            // Draw vanilla HUD icon
            spriteBatch.Draw(
                Game1.mouseCursors,
                rowOrigin,
                iconSource,
                Color.White * alpha,
                0f,
                Vector2.Zero,
                2f * scale,
                SpriteEffects.None,
                0f
            );

            // Vertically center text alongside the 32px scaled icon
            float textHeight = font.MeasureString(currentText).Y * scale;
            float verticalCenterOffset = ((BaseIconSize * scale) - textHeight) * 0.5f;

            float curWidth = font.MeasureString(currentText).X * scale;
            Vector2 curPos = rowOrigin + new Vector2(iconAdvance + (leftColWidth - curWidth), verticalCenterOffset);
            Vector2 slashPos = rowOrigin + new Vector2(slashOffsetX, verticalCenterOffset);
            Vector2 maxPos = rowOrigin + new Vector2(rightColOffsetX, verticalCenterOffset);

            this.DrawOutlinedText(spriteBatch, font, currentText, curPos, textColor, scale, alpha);
            this.DrawOutlinedText(spriteBatch, font, "/", slashPos, textColor, scale, alpha);
            this.DrawOutlinedText(spriteBatch, font, maxText, maxPos, textColor, scale, alpha);
        }

        private void DrawOutlinedText(
            SpriteBatch spriteBatch,
            SpriteFont font,
            string text,
            Vector2 position,
             Color color,
             float scale,
             float alpha)
        {
            Color outlineColor = Color.Lerp(color, Color.Black, 0.8f) * alpha;
            Color fillColor = color * alpha;

            spriteBatch.DrawString(font, text, position + new Vector2(-1f, 0f), outlineColor, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, text, position + new Vector2(1f, 0f), outlineColor, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, text, position + new Vector2(0f, -1f), outlineColor, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, text, position + new Vector2(0f, 1f), outlineColor, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, text, position, fillColor, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }
    }
}
