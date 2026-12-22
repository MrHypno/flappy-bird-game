using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBirdProject;

public class ShieldPickup : GameObject
{
    private Texture2D shieldIconTexture;
    private Rectangle shieldIconCrop;
    private float hoverCenterY;
    private float hoverTimer;
    private float pickupMoveSpeed = 210f;
    private int shieldIconWidth = 40;
    private int shieldIconHeight = 48;

    public int ShieldIconWidth
    {
        get { return shieldIconWidth; }
    }

    public ShieldPickup(Texture2D shieldIconTexture, Vector2 startPosition)
    {
        this.shieldIconTexture = shieldIconTexture;
        shieldIconCrop = new Rectangle(160, 88, 688, 824);
        position = startPosition;
        hoverCenterY = startPosition.Y;
        hoverTimer = 0f;
    }

    public Rectangle GetBounds()
    {
        int hitboxX = (int)(position.X - shieldIconWidth / 2f);
        int hitboxY = (int)(position.Y - shieldIconHeight / 2f);
        return new Rectangle(hitboxX, hitboxY, shieldIconWidth, shieldIconHeight);
    }

    // moves shield icon left with a gentle up and down motion
    public override void Update(GameTime gameTime)
    {
        float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
        position.X -= pickupMoveSpeed * elapsedSeconds;

        hoverTimer += elapsedSeconds;
        position.Y = hoverCenterY + MathF.Sin(hoverTimer * 4f) * 6f;
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(shieldIconTexture, GetBounds(), shieldIconCrop, Color.White);
    }
}
