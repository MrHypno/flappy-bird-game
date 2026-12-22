using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FlappyBirdProject;

public class MainMenu
{
    // a lot of variables
    private SpriteFont menuFont;
    private Texture2D overlayTexture;
    private int screenWidth;
    private int screenHeight;

    private string titleText = "FLAPPY DRAGON";
    private string playText = "Play";
    private string settingsText = "Settings";
    private string exitText = "Exit";
    private string settingsTitleText = "SETTINGS";
    private string backText = "Back";

    private float titleCenterY;
    private float playCenterY;
    private float settingsCenterY;
    private float exitCenterY;
    private float musicLabelCenterY;
    private float sfxLabelCenterY;
    private float backCenterY;

    private Rectangle playHitbox;
    private Rectangle settingsHitbox;
    private Rectangle exitHitbox;
    private Rectangle backHitbox;

    private Rectangle musicSliderBarBounds;
    private Rectangle musicSliderGrabBounds;
    private Rectangle sfxSliderBarBounds;
    private Rectangle sfxSliderGrabBounds;

    private bool isInSettings;
    private bool isPlayHovered;
    private bool isSettingsHovered;
    private bool isExitHovered;
    private bool isBackHovered;
    private bool isMusicSliderHovered;
    private bool isDraggingMusicSlider;
    private bool isSfxSliderHovered;
    private bool isDraggingSfxSlider;
    private bool isSfxSliderReleased;

    private float musicVolume;
    private float sfxVolume;

    public float MusicVolume
    {
        get { return musicVolume; }
    }

    public float SfxVolume
    {
        get { return sfxVolume; }
    }

    public bool IsSfxSliderReleased
    {
        get { return isSfxSliderReleased; }
    }

    public MainMenu(SpriteFont menuFont, Texture2D overlayTexture, int screenWidth, int screenHeight, float initialMusicVolume, float initialSfxVolume)
    {
        this.menuFont = menuFont;
        this.overlayTexture = overlayTexture;
        this.screenWidth = screenWidth;
        this.screenHeight = screenHeight;
        musicVolume = MathHelper.Clamp(initialMusicVolume, 0f, 1f);
        sfxVolume = MathHelper.Clamp(initialSfxVolume, 0f, 1f);

        titleCenterY = screenHeight / 2f - 115f;
        playCenterY = screenHeight / 2f - 10f;
        settingsCenterY = screenHeight / 2f + 45f;
        exitCenterY = screenHeight / 2f + 100f;

        musicLabelCenterY = screenHeight / 2f - 45f;
        sfxLabelCenterY = screenHeight / 2f + 35f;
        backCenterY = screenHeight / 2f + 135f;

        playHitbox = CreateTextHitbox(playText, playCenterY);
        settingsHitbox = CreateTextHitbox(settingsText, settingsCenterY);
        exitHitbox = CreateTextHitbox(exitText, exitCenterY);
        backHitbox = CreateTextHitbox(backText, backCenterY);

        int sliderWidth = 260;
        int sliderHeight = 8;
        int sliderLeft = (screenWidth - sliderWidth) / 2;

        int musicSliderTop = screenHeight / 2 - 12;
        musicSliderBarBounds = new Rectangle(sliderLeft, musicSliderTop, sliderWidth, sliderHeight);
        musicSliderGrabBounds = new Rectangle(sliderLeft - 10, musicSliderTop - 14, sliderWidth + 20, sliderHeight + 28);

        int sfxSliderTop = screenHeight / 2 + 68;
        sfxSliderBarBounds = new Rectangle(sliderLeft, sfxSliderTop, sliderWidth, sliderHeight);
        sfxSliderGrabBounds = new Rectangle(sliderLeft - 10, sfxSliderTop - 14, sliderWidth + 20, sliderHeight + 28);
    }

    // handles menu hover, settings switch and volume sliders
    public void Update(MouseState currentMouse, MouseState oldMouse, bool isWindowActive)
    {
        Point mousePoint = currentMouse.Position;
        bool isLeftJustPressed = isWindowActive &&
                                 currentMouse.LeftButton == ButtonState.Pressed &&
                                 oldMouse.LeftButton == ButtonState.Released;
        isSfxSliderReleased = false;

        if (!isInSettings)
        {
            isPlayHovered = playHitbox.Contains(mousePoint);
            isSettingsHovered = settingsHitbox.Contains(mousePoint);
            isExitHovered = exitHitbox.Contains(mousePoint);
            isBackHovered = false;
            isMusicSliderHovered = false;
            isDraggingMusicSlider = false;
            isSfxSliderHovered = false;
            isDraggingSfxSlider = false;

            if (isLeftJustPressed && isSettingsHovered)
            {
                isInSettings = true;
            }
        }
        else
        {
            isPlayHovered = false;
            isSettingsHovered = false;
            isExitHovered = false;
            isBackHovered = backHitbox.Contains(mousePoint);
            isMusicSliderHovered = musicSliderGrabBounds.Contains(mousePoint);
            isSfxSliderHovered = sfxSliderGrabBounds.Contains(mousePoint);

            if (isLeftJustPressed && isMusicSliderHovered)
            {
                isDraggingMusicSlider = true;
            }
            else if (isLeftJustPressed && isSfxSliderHovered)
            {
                isDraggingSfxSlider = true;
            }

            if (isDraggingMusicSlider && isWindowActive && currentMouse.LeftButton == ButtonState.Pressed)
            {
                float musicRatio = (mousePoint.X - musicSliderBarBounds.X) / (float)musicSliderBarBounds.Width;
                musicVolume = MathHelper.Clamp(musicRatio, 0f, 1f);
            }
            else
            {
                isDraggingMusicSlider = false;
            }

            if (isDraggingSfxSlider && isWindowActive && currentMouse.LeftButton == ButtonState.Pressed)
            {
                float sfxRatio = (mousePoint.X - sfxSliderBarBounds.X) / (float)sfxSliderBarBounds.Width;
                sfxVolume = MathHelper.Clamp(sfxRatio, 0f, 1f);
            }
            else
            {
                if (isDraggingSfxSlider)
                {
                    isSfxSliderReleased = true;
                }
                isDraggingSfxSlider = false;
            }

            if (isLeftJustPressed && isBackHovered)
            {
                isInSettings = false;
            }
        }
    }

    public bool IsPlayClicked(MouseState currentMouse, MouseState oldMouse, bool isWindowActive)
    {
        return !isInSettings &&
               isWindowActive &&
               isPlayHovered &&
               currentMouse.LeftButton == ButtonState.Pressed &&
               oldMouse.LeftButton == ButtonState.Released;
    }

    public bool IsExitClicked(MouseState currentMouse, MouseState oldMouse, bool isWindowActive)
    {
        return !isInSettings &&
               isWindowActive &&
               isExitHovered &&
               currentMouse.LeftButton == ButtonState.Pressed &&
               oldMouse.LeftButton == ButtonState.Released;
    }

    public void DrawOverlay(SpriteBatch spriteBatch)
    {
        Rectangle menuOverlayBounds = new Rectangle(0, 0, screenWidth, screenHeight);
        spriteBatch.Draw(overlayTexture, menuOverlayBounds, new Color(0, 0, 0, 120));

        if (isInSettings)
        {
            DrawVolumeSlider(spriteBatch, musicSliderBarBounds, musicVolume, isMusicSliderHovered, isDraggingMusicSlider);
            DrawVolumeSlider(spriteBatch, sfxSliderBarBounds, sfxVolume, isSfxSliderHovered, isDraggingSfxSlider);
        }
    }

    public void DrawText(SpriteBatch spriteBatch)
    {
        if (!isInSettings)
        {
            DrawCenteredText(spriteBatch, titleText, titleCenterY, Color.Gold);

            Color playColor = isPlayHovered ? Color.Gold : Color.White;
            Color settingsColor = isSettingsHovered ? Color.Gold : Color.White;
            Color exitColor = isExitHovered ? Color.OrangeRed : Color.White;

            DrawCenteredText(spriteBatch, playText, playCenterY, playColor);
            DrawCenteredText(spriteBatch, settingsText, settingsCenterY, settingsColor);
            DrawCenteredText(spriteBatch, exitText, exitCenterY, exitColor);
        }
        else
        {
            DrawCenteredText(spriteBatch, settingsTitleText, titleCenterY, Color.Gold);

            int musicPercent = (int)Math.Round(musicVolume * 100f);
            DrawCenteredText(spriteBatch, "Music Volume: " + musicPercent + "%", musicLabelCenterY, Color.White);

            int sfxPercent = (int)Math.Round(sfxVolume * 100f);
            DrawCenteredText(spriteBatch, "SFX Volume: " + sfxPercent + "%", sfxLabelCenterY, Color.White);

            Color backColor = isBackHovered ? Color.Gold : Color.White;
            DrawCenteredText(spriteBatch, backText, backCenterY, backColor);
        }
    }

    // draws slider bar and knob for a volume setting
    private void DrawVolumeSlider(SpriteBatch spriteBatch, Rectangle barBounds, float volume, bool isHovered, bool isDragging)
    {
        spriteBatch.Draw(overlayTexture, barBounds, new Color(255, 255, 255, 90));

        int filledWidth = (int)(barBounds.Width * volume);
        Rectangle filledBarBounds = new Rectangle(barBounds.X, barBounds.Y, filledWidth, barBounds.Height);
        spriteBatch.Draw(overlayTexture, filledBarBounds, Color.Gold);

        int knobSize = 18;
        int knobCenterX = barBounds.X + filledWidth;
        int knobCenterY = barBounds.Y + barBounds.Height / 2;
        Rectangle knobBounds = new Rectangle(knobCenterX - knobSize / 2, knobCenterY - knobSize / 2, knobSize, knobSize);

        Color knobColor = (isHovered || isDragging) ? Color.Gold : Color.White;
        spriteBatch.Draw(overlayTexture, knobBounds, knobColor);
    }

    // makes clickable area around text
    private Rectangle CreateTextHitbox(string text, float textCenterY)
    {
        Vector2 textSize = menuFont.MeasureString(text);
        int clickPaddingX = 20;
        int clickPaddingY = 8;

        int hitboxLeft = (int)((screenWidth - textSize.X) / 2f) - clickPaddingX;
        int hitboxTop = (int)(textCenterY - textSize.Y / 2f) - clickPaddingY;
        int hitboxWidth = (int)textSize.X + clickPaddingX * 2;
        int hitboxHeight = (int)textSize.Y + clickPaddingY * 2;

        return new Rectangle(hitboxLeft, hitboxTop, hitboxWidth, hitboxHeight);
    }

    private void DrawCenteredText(SpriteBatch spriteBatch, string message, float textCenterY, Color textColor)
    {
        Vector2 textSize = menuFont.MeasureString(message);
        Vector2 textPosition = new Vector2((screenWidth - textSize.X) / 2f, textCenterY - textSize.Y / 2f);
        spriteBatch.DrawString(menuFont, message, textPosition + new Vector2(2f, 2f), Color.Black * 0.6f);
        spriteBatch.DrawString(menuFont, message, textPosition, textColor);
    }
}
