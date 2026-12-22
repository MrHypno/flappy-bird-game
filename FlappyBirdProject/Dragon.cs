using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBirdProject;

public class Dragon : GameObject
{
    private Texture2D wingsUpTexture;
    private Texture2D wingsDownTexture;
    private SoundEffect jumpSound;
    private Vector2 bodyOrigin;

    private float fallSpeed;
    private float gravity;
    private float jumpSpeed;
    private float maxFallSpeed;
    private float spriteScale;
    private float wingsDownTimer;
    private float jumpSoundVolume = 1f;

    private int hitboxWidth;
    private int hitboxHeight;

    public float JumpSoundVolume
    {
        get { return jumpSoundVolume; }
        set { jumpSoundVolume = MathHelper.Clamp(value, 0f, 1f); }
    }

    public float FlightAngle
    {
        get { return MathHelper.Clamp(fallSpeed / 650f, -0.35f, 0.6f); }
    }

    public Dragon(Texture2D wingsUpTexture, Texture2D wingsDownTexture, SoundEffect jumpSound, Vector2 startPosition)
    {
        this.wingsUpTexture = wingsUpTexture;
        this.wingsDownTexture = wingsDownTexture;
        this.jumpSound = jumpSound;
        bodyOrigin = new Vector2(2304f, 2400f);

        gravity = 1100f;
        jumpSpeed = -370f;
        maxFallSpeed = 500f;
        spriteScale = 0.045f;

        hitboxWidth = 58;
        hitboxHeight = 26;

        Reset(startPosition);
    }

    public void Reset(Vector2 startPosition)
    {
        position = startPosition;
        fallSpeed = 0f;
        wingsDownTimer = 0f;
    }

    public void Jump()
    {
        fallSpeed = jumpSpeed;
        wingsDownTimer = 0.16f;
        if (jumpSoundVolume > 0f)
        {
            jumpSound.Play(jumpSoundVolume, 0f, 0f);
        }
    }

    // collision box for the dragon
    public Rectangle GetBounds()
    {
        int hitboxX = (int)(position.X - hitboxWidth / 2f);
        int hitboxY = (int)(position.Y - hitboxHeight / 2f);
        return new Rectangle(hitboxX, hitboxY, hitboxWidth, hitboxHeight);
    }

    // applies gravity and updates flap timer
    public override void Update(GameTime gameTime)
    {
        float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;

        fallSpeed += gravity * elapsedSeconds;
        if (fallSpeed > maxFallSpeed)
        {
            fallSpeed = maxFallSpeed;
        }

        position.Y += fallSpeed * elapsedSeconds;

        if (wingsDownTimer > 0f)
        {
            wingsDownTimer -= elapsedSeconds;
        }
    }

    // switches wing sprite when flapping
    public override void Draw(SpriteBatch spriteBatch)
    {
        Texture2D activeWingTexture;
        if (wingsDownTimer > 0f)
        {
            activeWingTexture = wingsDownTexture;
        }
        else
        {
            activeWingTexture = wingsUpTexture;
        }

        spriteBatch.Draw(
            activeWingTexture,
            position,
            null,
            Color.White,
            FlightAngle,
            bodyOrigin,
            spriteScale,
            SpriteEffects.None,
            0f
        );
    }
}
