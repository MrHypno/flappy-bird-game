using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBirdProject;

// basic class for inheritance
public class GameObject
{
    protected Vector2 position;

    public Vector2 Position
    {
        get { return position; }
    }

    public virtual void Update(GameTime gameTime)
    {
    }

    public virtual void Draw(SpriteBatch spriteBatch)
    {
    }
}
