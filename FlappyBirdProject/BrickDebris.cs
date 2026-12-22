using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBirdProject;

public class BrickDebris : GameObject
{
    private Texture2D brickTexture;
    private Vector2 brickOrigin;
    private Vector2 brickVelocity;
    private float brickRotation;
    private float brickSpinSpeed;
    private float brickScale;
    private float brickGravity = 820f;
    private float brickLifeTimer;
    private float brickMaxLife = 0.85f;

    public bool IsFinished
    {
        get { return brickLifeTimer <= 0f; }
    }

    public BrickDebris(Texture2D brickTexture, Vector2 startPosition, Vector2 launchVelocity, float brickSpinSpeed, float brickScale)
    {
        this.brickTexture = brickTexture;
        this.position = startPosition;
        this.brickVelocity = launchVelocity;
        this.brickSpinSpeed = brickSpinSpeed;
        this.brickScale = brickScale;
        brickOrigin = new Vector2(2056f, 1904f);
        brickLifeTimer = brickMaxLife;
    }

    // applies gravity and spins the broken brick piece
    public override void Update(GameTime gameTime)
    {
        float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
        brickVelocity.Y += brickGravity * elapsedSeconds;
        position += brickVelocity * elapsedSeconds;
        brickRotation += brickSpinSpeed * elapsedSeconds;
        brickLifeTimer -= elapsedSeconds;
    }

    // fades brick out before disappearing
    public override void Draw(SpriteBatch spriteBatch)
    {
        float brickOpacity = MathHelper.Clamp(brickLifeTimer / brickMaxLife, 0f, 1f);
        Color brickColor = new Color(255, 255, 255, (int)(255 * brickOpacity));

        spriteBatch.Draw(
            brickTexture,
            position,
            null,
            brickColor,
            brickRotation,
            brickOrigin,
            brickScale,
            SpriteEffects.None,
            0f
        );
    }
}
