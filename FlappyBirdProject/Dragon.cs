using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBirdProject;

// player class
public class Dragon : GameObject
{
    private Texture2D wingsUpTexture;
    private Texture2D wingsMidTexture;
    private Texture2D wingsDownTexture;
    private Texture2D[] deathEffectFrames;
    private Texture2D shieldBubbleTexture;
    private SoundEffect jumpSound;
    private Vector2 bodyOrigin;
    private Vector2 shieldBubbleOrigin;

    private float fallSpeed;
    private float gravity;
    private float jumpSpeed;
    private float maxFallSpeed;
    private float spriteScale;
    private float flapAnimationTimer;
    private float jumpSoundVolume = 1f;
    private float shieldTimer;
    private float shieldBubbleScale = 0.044f;

    private bool isDead;
    private int currentDeathFrame;
    private float deathFrameTimer;
    private float deathFrameDuration = 0.09f;
    private float deathEffectScale = 0.065f;

    private int hitboxWidth;
    private int hitboxHeight;

    public bool IsDead
    {
        get { return isDead; }
    }

    public bool HasShield
    {
        get { return shieldTimer > 0f; }
    }

    public float ShieldTimeLeft
    {
        get { return shieldTimer; }
    }

    public float JumpSoundVolume
    {
        get { return jumpSoundVolume; }
        set { jumpSoundVolume = MathHelper.Clamp(value, 0f, 1f); }
    }

    public float FlightAngle
    {
        get { return MathHelper.Clamp(fallSpeed / 650f, -0.35f, 0.6f); }
    }

    public Dragon(Texture2D wingsUpTexture, Texture2D wingsMidTexture, Texture2D wingsDownTexture, Texture2D[] deathEffectFrames, Texture2D shieldBubbleTexture, SoundEffect jumpSound, Vector2 startPosition)
    {
        this.wingsUpTexture = wingsUpTexture;
        this.wingsMidTexture = wingsMidTexture;
        this.wingsDownTexture = wingsDownTexture;
        this.deathEffectFrames = deathEffectFrames;
        this.shieldBubbleTexture = shieldBubbleTexture;
        this.jumpSound = jumpSound;
        bodyOrigin = new Vector2(2304f, 2400f);
        shieldBubbleOrigin = new Vector2(2104f, 2120f);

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
        flapAnimationTimer = 0f;
        isDead = false;
        currentDeathFrame = 0;
        deathFrameTimer = 0f;
        shieldTimer = 0f;
    }

    public void ActivateShield(float shieldDuration)
    {
        shieldTimer = shieldDuration;
    }

    // starts smoke puff animation when dragon dies
    public void StartDeathAnimation()
    {
        isDead = true;
        currentDeathFrame = 0;
        deathFrameTimer = deathFrameDuration;
    }

    public void UpdateDeathAnimation(GameTime gameTime)
    {
        if (!isDead || currentDeathFrame >= deathEffectFrames.Length)
        {
            return;
        }

        float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
        deathFrameTimer -= elapsedSeconds;

        if (deathFrameTimer <= 0f)
        {
            currentDeathFrame++;
            deathFrameTimer = deathFrameDuration;
        }
    }

    public void Jump()
    {
        fallSpeed = jumpSpeed;
        flapAnimationTimer = 0.24f;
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

        if (flapAnimationTimer > 0f)
        {
            flapAnimationTimer -= elapsedSeconds;
        }

        if (shieldTimer > 0f)
        {
            shieldTimer -= elapsedSeconds;
            if (shieldTimer < 0f)
            {
                shieldTimer = 0f;
            }
        }
    }

    // switches wing sprite through mid, down and back to up
    public override void Draw(SpriteBatch spriteBatch)
    {
        if (isDead)
        {
            if (currentDeathFrame < deathEffectFrames.Length)
            {
                spriteBatch.Draw(
                    deathEffectFrames[currentDeathFrame],
                    position,
                    null,
                    Color.White,
                    0f,
                    bodyOrigin,
                    deathEffectScale,
                    SpriteEffects.None,
                    0f
                );
            }
            return;
        }

        Texture2D activeWingTexture;
        if (flapAnimationTimer > 0.19f)
        {
            activeWingTexture = wingsMidTexture;
        }
        else if (flapAnimationTimer > 0.08f)
        {
            activeWingTexture = wingsDownTexture;
        }
        else if (flapAnimationTimer > 0f)
        {
            activeWingTexture = wingsMidTexture;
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

        // draws blue shield bubble around dragon while shield is active
        if (HasShield)
        {
            float shieldBubbleOpacity = 0.62f;
            if (shieldTimer < 1.2f)
            {
                shieldBubbleOpacity = 0.25f + MathF.Abs(MathF.Sin(shieldTimer * 10f)) * 0.45f;
            }

            Color shieldBubbleColor = new Color(255, 255, 255, (int)(255 * shieldBubbleOpacity));
            spriteBatch.Draw(
                shieldBubbleTexture,
                position,
                null,
                shieldBubbleColor,
                0f,
                shieldBubbleOrigin,
                shieldBubbleScale,
                SpriteEffects.None,
                0f
            );
        }
    }
}
