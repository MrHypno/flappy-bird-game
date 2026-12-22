using System;
using System.Collections.Generic;
using System.Numerics;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBirdProject;

// this class is useless i should erease it one day
public class Tail
{
    private Texture2D texture2D;
    private float tailMoveSpeed;
    private float size;
    private List<Tail> parentList;
    private Vector2 position;

    public Tail(Texture2D texture2D, float tailMoveSpeed, float size, List<Tail> parentList, Vector2 position)
    {
        this.texture2D = texture2D;
        this.tailMoveSpeed = tailMoveSpeed;
        this.size = size;
        this.parentList = parentList;
        this.position = position;
    }

    public void Follow(int index)
    {
        
    }
}