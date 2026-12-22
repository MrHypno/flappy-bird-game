using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FlappyBirdProject;

public class MainMenu
{
    private SpriteFont menuFont;
    private Texture2D overlayTexture;
    private int screenWidth;
    private int screenHeight;

    private string titleText = "FLAPPY DRAGON";
    private string playText = "Play";
    private string exitText = "Exit";

    private float titleCenterY;
    private float playCenterY;
    private float exitCenterY;

    private Rectangle playHitbox;
    private Rectangle exitHitbox;

    private bool isPlayHovered;
    private bool isExitHovered;

    public MainMenu(SpriteFont menuFont, Texture2D overlayTexture, int screenWidth, int screenHeight)
    {
        this.menuFont = menuFont;
        this.overlayTexture = overlayTexture;
        this.screenWidth = screenWidth;
        this.screenHeight = screenHeight;

        titleCenterY = screenHeight / 2f - 80f;
        playCenterY = screenHeight / 2f + 10f;
        exitCenterY = screenHeight / 2f + 65f;

        playHitbox = CreateTextHitbox(playText, playCenterY);
        exitHitbox = CreateTextHitbox(exitText, exitCenterY);
    }

    public void Update(MouseState currentMouse)
    {
        Point mousePoint = currentMouse.Position;
        isPlayHovered = playHitbox.Contains(mousePoint);
        isExitHovered = exitHitbox.Contains(mousePoint);
    }

    public bool IsPlayClicked(MouseState currentMouse, MouseState oldMouse, bool isWindowActive)
    {
        return isWindowActive &&
               isPlayHovered &&
               currentMouse.LeftButton == ButtonState.Pressed &&
               oldMouse.LeftButton == ButtonState.Released;
    }

    public bool IsExitClicked(MouseState currentMouse, MouseState oldMouse, bool isWindowActive)
    {
        return isWindowActive &&
               isExitHovered &&
               currentMouse.LeftButton == ButtonState.Pressed &&
               oldMouse.LeftButton == ButtonState.Released;
    }

    public void DrawOverlay(SpriteBatch spriteBatch)
    {
        Rectangle menuOverlayBounds = new Rectangle(0, 0, screenWidth, screenHeight);
        spriteBatch.Draw(overlayTexture, menuOverlayBounds, new Color(0, 0, 0, 120));
    }

    public void DrawText(SpriteBatch spriteBatch)
    {
        DrawCenteredText(spriteBatch, titleText, titleCenterY, Color.Gold);

        Color playColor = isPlayHovered ? Color.Gold : Color.White;
        Color exitColor = isExitHovered ? Color.OrangeRed : Color.White;

        DrawCenteredText(spriteBatch, playText, playCenterY, playColor);
        DrawCenteredText(spriteBatch, exitText, exitCenterY, exitColor);
    }

    private Rectangle CreateTextHitbox(string text, float textCenterY)
    {
        Vector2 textSize = menuFont.MeasureString(text);
        int paddingX = 20;
        int paddingY = 8;

        int left = (int)((screenWidth - textSize.X) / 2f) - paddingX;
        int top = (int)(textCenterY - textSize.Y / 2f) - paddingY;
        int width = (int)textSize.X + paddingX * 2;
        int height = (int)textSize.Y + paddingY * 2;

        return new Rectangle(left, top, width, height);
    }

    private void DrawCenteredText(SpriteBatch spriteBatch, string message, float textCenterY, Color textColor)
    {
        Vector2 textSize = menuFont.MeasureString(message);
        Vector2 textPosition = new Vector2((screenWidth - textSize.X) / 2f, textCenterY - textSize.Y / 2f);
        spriteBatch.DrawString(menuFont, message, textPosition + new Vector2(2f, 2f), Color.Black * 0.6f);
        spriteBatch.DrawString(menuFont, message, textPosition, textColor);
    }
}
