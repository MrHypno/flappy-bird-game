using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBirdProject;

public class Columns : GameObject
{
    private Texture2D columnTexture;
    private int columnWidth;
    private int gapCenterY;
    private int gapHeight;
    private int playableHeight;
    private float columnMoveSpeed;
    private bool hasPassedDragon;
    private bool isTopBroken;
    private bool isBottomBroken;

    private int towerCropLeft;
    private int towerCropTop;
    private int towerCropWidth;
    private int towerMaxCropHeight;

    public int ColumnWidth
    {
        get { return columnWidth; }
    }

    public bool HasPassedDragon
    {
        get { return hasPassedDragon; }
        set { hasPassedDragon = value; }
    }

    public Columns(Texture2D columnTexture, float startX, int gapCenterY, int gapHeight, int playableHeight)
    {
        this.columnTexture = columnTexture;
        this.position = new Vector2(startX, 0f);
        this.gapCenterY = gapCenterY;
        this.gapHeight = gapHeight;
        this.playableHeight = playableHeight;

        columnWidth = 84;
        columnMoveSpeed = 210f;
        hasPassedDragon = false;

        towerCropLeft = 1432;
        towerCropTop = 132;
        towerCropWidth = 1115;
        towerMaxCropHeight = 3963;
    }

    public Rectangle GetTopColumnBounds()
    {
        int topColumnHeight = gapCenterY - gapHeight / 2;
        if (topColumnHeight < 0)
        {
            topColumnHeight = 0;
        }

        return new Rectangle((int)position.X, 0, columnWidth, topColumnHeight);
    }

    public Rectangle GetBottomColumnBounds()
    {
        int bottomColumnTopY = gapCenterY + gapHeight / 2;
        int bottomColumnHeight = playableHeight + 25 - bottomColumnTopY;
        if (bottomColumnHeight < 0)
        {
            bottomColumnHeight = 0;
        }

        return new Rectangle((int)position.X, bottomColumnTopY, columnWidth, bottomColumnHeight);
    }

    public bool CheckTopCollision(Rectangle dragonBounds)
    {
        return !isTopBroken && dragonBounds.Intersects(GetTopColumnBounds());
    }

    public bool CheckBottomCollision(Rectangle dragonBounds)
    {
        return !isBottomBroken && dragonBounds.Intersects(GetBottomColumnBounds());
    }

    public void BreakTopColumn()
    {
        isTopBroken = true;
    }

    public void BreakBottomColumn()
    {
        isBottomBroken = true;
    }

    public bool CheckCollision(Rectangle dragonBounds)
    {
        return CheckTopCollision(dragonBounds) || CheckBottomCollision(dragonBounds);
    }

    private Rectangle GetTowerCropArea(int columnHeight)
    {
        float heightScaleRatio = (float)towerCropWidth / columnWidth;
        int croppedTowerHeight = (int)(columnHeight * heightScaleRatio);
        if (croppedTowerHeight > towerMaxCropHeight)
        {
            croppedTowerHeight = towerMaxCropHeight;
        }

        return new Rectangle(towerCropLeft, towerCropTop, towerCropWidth, croppedTowerHeight);
    }

    public override void Update(GameTime gameTime)
    {
        float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
        position.X -= columnMoveSpeed * elapsedSeconds;
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        if (!isTopBroken)
        {
            Rectangle topColumnBounds = GetTopColumnBounds();

            spriteBatch.Draw(
                columnTexture,
                topColumnBounds,
                GetTowerCropArea(topColumnBounds.Height),
                Color.White,
                0f,
                Vector2.Zero,
                SpriteEffects.FlipVertically,
                0f
            );
        }

        if (!isBottomBroken)
        {
            Rectangle bottomColumnBounds = GetBottomColumnBounds();

            spriteBatch.Draw(
                columnTexture,
                bottomColumnBounds,
                GetTowerCropArea(bottomColumnBounds.Height),
                Color.White,
                0f,
                Vector2.Zero,
                SpriteEffects.None,
                0f
            );
        }
    }
}
