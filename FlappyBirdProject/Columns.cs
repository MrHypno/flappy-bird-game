using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBirdProject;

public class Columns : GameObject
{
    private Texture2D columnTexture;
    private Color columnColor;
    private int columnWidth;
    private int gapCenterY;
    private int gapHeight;
    private int playableHeight;
    private float columnMoveSpeed;
    private bool hasPassedDragon;

    public int ColumnWidth
    {
        get { return columnWidth; }
    }

    public bool HasPassedDragon
    {
        get { return hasPassedDragon; }
        set { hasPassedDragon = value; }
    }

    public Columns(Texture2D columnTexture, float startX, int gapCenterY, int gapHeight, int playableHeight, Color columnColor)
    {
        this.columnTexture = columnTexture;
        this.position = new Vector2(startX, 0f);
        this.gapCenterY = gapCenterY;
        this.gapHeight = gapHeight;
        this.playableHeight = playableHeight;
        this.columnColor = columnColor;

        columnWidth = 72;
        columnMoveSpeed = 210f;
        hasPassedDragon = false;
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
        int bottomColumnHeight = playableHeight - bottomColumnTopY;
        if (bottomColumnHeight < 0)
        {
            bottomColumnHeight = 0;
        }

        return new Rectangle((int)position.X, bottomColumnTopY, columnWidth, bottomColumnHeight);
    }

    public bool CheckCollision(Rectangle dragonBounds)
    {
        if (dragonBounds.Intersects(GetTopColumnBounds()) || dragonBounds.Intersects(GetBottomColumnBounds()))
        {
            return true;
        }

        return false;
    }

    public override void Update(GameTime gameTime)
    {
        float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
        position.X -= columnMoveSpeed * elapsedSeconds;
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(columnTexture, GetTopColumnBounds(), columnColor);
        spriteBatch.Draw(columnTexture, GetBottomColumnBounds(), columnColor);
    }
}
