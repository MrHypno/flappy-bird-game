using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBirdProject;

public class ParallaxLayer : GameObject
{
    private Texture2D layerTexture;
    private float layerScrollSpeed;
    private float currentScrollX;
    private int tileWidth;
    private int tileHeight;

    public ParallaxLayer(Texture2D layerTexture, float layerScrollSpeed, int screenHeight)
    {
        this.layerTexture = layerTexture;
        this.layerScrollSpeed = layerScrollSpeed;
        tileHeight = screenHeight;
        tileWidth = (int)((float)layerTexture.Width / layerTexture.Height * screenHeight);
        currentScrollX = 0f;
    }

    public void Reset()
    {
        currentScrollX = 0f;
    }

    // scrolls layer left and loops it endlessly
    public override void Update(GameTime gameTime)
    {
        if (layerScrollSpeed <= 0f)
        {
            return;
        }

        float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
        currentScrollX -= layerScrollSpeed * elapsedSeconds;

        if (currentScrollX <= -tileWidth)
        {
            currentScrollX += tileWidth;
        }
    }

    // draws two copies side by side so there is no gap
    public override void Draw(SpriteBatch spriteBatch)
    {
        int firstTileX = (int)currentScrollX;
        Rectangle firstTileBounds = new Rectangle(firstTileX, 0, tileWidth, tileHeight);
        Rectangle secondTileBounds = new Rectangle(firstTileX + tileWidth, 0, tileWidth, tileHeight);

        spriteBatch.Draw(layerTexture, firstTileBounds, Color.White);
        spriteBatch.Draw(layerTexture, secondTileBounds, Color.White);
    }
}
