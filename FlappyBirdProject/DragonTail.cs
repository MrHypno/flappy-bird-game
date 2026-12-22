using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBirdProject;

public class DragonTail : GameObject
{
    private Texture2D tailPieceTexture;
    private Rectangle tailCircleCrop;
    private Vector2[] tailPiecePositions;

    private int tailPieceCount = 12;
    private float distanceBetweenPieces = 4.5f;
    private float tailFollowSpeed = 18f;
    private float tailBaseSize = 17f;
    private float tailTipSize = 4f;

    public DragonTail(Texture2D tailPieceTexture, Vector2 dragonStartPosition)
    {
        this.tailPieceTexture = tailPieceTexture;
        tailCircleCrop = new Rectangle(256, 256, 502, 502);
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

        float followStep = MathHelper.Clamp(tailFollowSpeed * elapsedSeconds, 0f, 1f);

        // each piece follows the one in front of it
        for (int i = 1; i < tailPieceCount; i++)
        {
            tailPiecePositions[i].X = tailPiecePositions[i - 1].X - distanceBetweenPieces;
            tailPiecePositions[i].Y = MathHelper.Lerp(tailPiecePositions[i].Y, tailPiecePositions[i - 1].Y, followStep);
        }
    }

    // draws tail smaller towards the end
    public override void Draw(SpriteBatch spriteBatch)
    {
        for (int i = tailPieceCount - 1; i >= 0; i--)
        {
            float tailRatio = (float)i / (tailPieceCount - 1);
            int pieceSize = (int)MathHelper.Lerp(tailBaseSize, tailTipSize, tailRatio);

            Rectangle pieceBounds = new Rectangle(
                (int)(tailPiecePositions[i].X - pieceSize / 2f),
                (int)(tailPiecePositions[i].Y - pieceSize / 2f),
                pieceSize,
                pieceSize
            );

            spriteBatch.Draw(tailPieceTexture, pieceBounds, tailCircleCrop, Color.White);
        }
    }
}
