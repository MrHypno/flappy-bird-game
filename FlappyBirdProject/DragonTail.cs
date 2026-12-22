using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBirdProject;

public class DragonTail : GameObject
{
    private Texture2D tailPieceTexture;
    private Rectangle tailCircleCrop;
    private Vector2 tailCircleCenter;
    private Vector2[] tailPiecePositions;

    private int tailPieceCount = 26;
    private float distanceBetweenPieces = 2f;
    private float windPushSpeed = 210f;
    private float tailBaseSize = 16f;
    private float tailTipSize = 2f;

    public DragonTail(Texture2D tailPieceTexture, Vector2 dragonStartPosition)
    {
        this.tailPieceTexture = tailPieceTexture;
        tailCircleCrop = new Rectangle(256, 256, 502, 502);
        tailCircleCenter = new Vector2(tailCircleCrop.Width / 2f, tailCircleCrop.Height / 2f);
        tailPiecePositions = new Vector2[tailPieceCount];

        Reset(dragonStartPosition);
    }

    public void Reset(Vector2 dragonPosition)
    {
        Vector2 tailStartPoint = new Vector2(dragonPosition.X - 29f, dragonPosition.Y - 2f);

        for (int i = 0; i < tailPieceCount; i++)
        {
            tailPiecePositions[i] = new Vector2(tailStartPoint.X - i * distanceBetweenPieces, tailStartPoint.Y);
        }
    }

    // moves tail pieces to follow the dragon body
    public void UpdateTail(GameTime gameTime, Vector2 dragonPosition, float dragonAngle)
    {
        float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;

        // attaches first piece to the back of dragon
        float attachOffsetX = -29f;
        float attachOffsetY = -2f;
        float tailStartX = dragonPosition.X + attachOffsetX * MathF.Cos(dragonAngle) - attachOffsetY * MathF.Sin(dragonAngle);
        float tailStartY = dragonPosition.Y + attachOffsetX * MathF.Sin(dragonAngle) + attachOffsetY * MathF.Cos(dragonAngle);

        tailPiecePositions[0] = new Vector2(tailStartX, tailStartY);

        // pushes pieces back with airspeed and keeps fixed distance
        for (int i = 1; i < tailPieceCount; i++)
        {
            tailPiecePositions[i].X -= windPushSpeed * elapsedSeconds;

            Vector2 directionFromPrevious = tailPiecePositions[i] - tailPiecePositions[i - 1];
            if (directionFromPrevious.Length() > 0f)
            {
                directionFromPrevious.Normalize();
                tailPiecePositions[i] = tailPiecePositions[i - 1] + directionFromPrevious * distanceBetweenPieces;
            }
        }
    }

    // draws tail smaller towards the end
    public override void Draw(SpriteBatch spriteBatch)
    {
        for (int i = tailPieceCount - 1; i >= 0; i--)
        {
            float tailRatio = (float)i / (tailPieceCount - 1);
            float pieceSize = MathHelper.Lerp(tailBaseSize, tailTipSize, tailRatio);
            float pieceScale = pieceSize / tailCircleCrop.Width;

            spriteBatch.Draw(
                tailPieceTexture,
                tailPiecePositions[i],
                tailCircleCrop,
                Color.White,
                0f,
                tailCircleCenter,
                pieceScale,
                SpriteEffects.None,
                0f
            );
        }
    }
}
