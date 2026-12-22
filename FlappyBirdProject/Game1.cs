using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace FlappyBirdProject;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private int screenWidth = 800; // setting the screen size
    private int screenHeight = 600;
    private int groundHeight = 46; // min height limit
    private int playableHeight; // max height limit

    private Texture2D shapeTexture;
    private Texture2D towerTexture;
    private Texture2D dragonWingsUpTexture;
    private Texture2D dragonWingsMidTexture;
    private Texture2D dragonWingsDownTexture;
    private Texture2D[] dragonDeathTextures;
    private Texture2D tailPieceTexture; // combined together to create the tail
    private Texture2D shieldIconTexture;
    private Texture2D shieldBubbleTexture;
    private Texture2D brickTexture;
    private List<Texture2D> backgroundTextures;
    private SoundEffect jumpSound;
    private SoundEffect deathSound;
    private Song backgroundMusic;
    private Song menuMusic;
    private SoundEffect scoreSound;
    private SpriteFont scoreFont;

    private Dragon playerDragon;
    private DragonTail dragonTail;
    private MainMenu mainMenu;
    private List<ParallaxLayer> backgroundLayers;
    private ParallaxLayer groundLayer;
    private List<Columns> activeColumns;
    private List<ShieldPickup> activeShieldPickups;
    private List<BrickDebris> activeBrickDebris;
    private Random gapRandomizer;

    private float nextColumnTimer;
    private float columnDelay = 1.7f;
    private int columnGapHeight = 165;
    private int columnsSinceShieldCheck;
    private int shieldCheckInterval = 3;
    private int shieldSpawnChance = 55;
    private float shieldDuration = 5f;
    private float maxMusicVolume = 0.25f;
    private float sfxVolume = 1f;

    private bool isInMainMenu = true;
    private bool isGameStarted;
    private bool isGameOver;
    private bool isGameWon;
    private bool menu_music = false;
    private int playerScore;
    private int winningScore = 15;

    private KeyboardState oldKeyboard;
    private MouseState oldMouse;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.GraphicsProfile = GraphicsProfile.HiDef;
        _graphics.PreferredBackBufferWidth = screenWidth;
        _graphics.PreferredBackBufferHeight = screenHeight;

        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        playableHeight = screenHeight - groundHeight;
        activeColumns = new List<Columns>();
        activeShieldPickups = new List<ShieldPickup>();
        activeBrickDebris = new List<BrickDebris>();
        backgroundTextures = new List<Texture2D>();
        backgroundLayers = new List<ParallaxLayer>();
        gapRandomizer = new Random();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        shapeTexture = new Texture2D(GraphicsDevice, 1, 1);
        shapeTexture.SetData(new Color[] { Color.White });

        // setting the sprites
        string spritesDirectory = Path.Combine(AppContext.BaseDirectory, "Sprites");
        towerTexture = Texture2D.FromFile(GraphicsDevice, Path.Combine(spritesDirectory, "Tower.png"));
        dragonWingsUpTexture = Texture2D.FromFile(GraphicsDevice, Path.Combine(spritesDirectory, "FlappyDragonUp.png"));
        dragonWingsMidTexture = Texture2D.FromFile(GraphicsDevice, Path.Combine(spritesDirectory, "FlappyDragonMid.png"));
        dragonWingsDownTexture = Texture2D.FromFile(GraphicsDevice, Path.Combine(spritesDirectory, "FlappyDragonDown.png"));
        dragonDeathTextures = new Texture2D[5];
        for (int i = 0; i < dragonDeathTextures.Length; i++)
        {
            dragonDeathTextures[i] = Texture2D.FromFile(GraphicsDevice, Path.Combine(spritesDirectory, "death" + (i + 1) + ".png"));
        }
        tailPieceTexture = Texture2D.FromFile(GraphicsDevice, Path.Combine(spritesDirectory, "RedBall.png"));
        shieldIconTexture = Texture2D.FromFile(GraphicsDevice, Path.Combine(spritesDirectory, "ShieldIcon.png"));
        shieldBubbleTexture = Texture2D.FromFile(GraphicsDevice, Path.Combine(spritesDirectory, "Shield.png"));
        brickTexture = Texture2D.FromFile(GraphicsDevice, Path.Combine(spritesDirectory, "Brick.png"));

        // loads parallax layers from back to front
        AddBackgroundLayer(spritesDirectory, "FlappyBackground1.png", 0f);
        AddBackgroundLayer(spritesDirectory, "FlappyBackground4.png", 20f);
        AddBackgroundLayer(spritesDirectory, "FlappyBackground5.png", 35f);
        AddBackgroundLayer(spritesDirectory, "FlappyBackground3M1.png", 55f);
        AddBackgroundLayer(spritesDirectory, "FlappyBackground3M2.png", 60f);

        Texture2D groundTexture = Texture2D.FromFile(GraphicsDevice, Path.Combine(spritesDirectory, "FlappyBackground2.png"));
        backgroundTextures.Add(groundTexture);
        groundLayer = new ParallaxLayer(groundTexture, 210f, screenHeight);

        // setting the sound/music
        jumpSound = Content.Load<SoundEffect>("Audio/flapping");
        deathSound = Content.Load<SoundEffect>("Audio/gameOver");
        backgroundMusic = Content.Load<Song>("Audio/Fireball(loop ver)");
        menuMusic = Content.Load<Song>("Audio/Regret(loop ver)");
        scoreSound = Content.Load<SoundEffect>("Audio/scoreIncrease");
        scoreFont = Content.Load<SpriteFont>("ScoreFont");

        MediaPlayer.IsRepeating = true;

        playerDragon = new Dragon(dragonWingsUpTexture, dragonWingsMidTexture, dragonWingsDownTexture, dragonDeathTextures, shieldBubbleTexture, jumpSound, new Vector2(180f, playableHeight / 2f));
        dragonTail = new DragonTail(tailPieceTexture, playerDragon.Position);
        mainMenu = new MainMenu(scoreFont, shapeTexture, screenWidth, screenHeight, 0.5f, sfxVolume);
        MediaPlayer.Volume = mainMenu.MusicVolume * maxMusicVolume;
        playerDragon.JumpSoundVolume = sfxVolume;
        RestartGame();
    }

    protected override void UnloadContent()
    {
        MediaPlayer.Stop();
        shapeTexture?.Dispose();
        towerTexture?.Dispose();
        dragonWingsUpTexture?.Dispose();
        dragonWingsMidTexture?.Dispose();
        dragonWingsDownTexture?.Dispose();
        if (dragonDeathTextures != null)
        {
            foreach (Texture2D deathFrame in dragonDeathTextures)
            {
                deathFrame?.Dispose();
            }
        }
        tailPieceTexture?.Dispose();
        shieldIconTexture?.Dispose();
        shieldBubbleTexture?.Dispose();
        brickTexture?.Dispose();
        if (backgroundTextures != null)
        {
            foreach (Texture2D backgroundTexture in backgroundTextures)
            {
                backgroundTexture?.Dispose();
            }
        }
        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime) // where the game is fr fr
    {
        KeyboardState currentKeyboard = Keyboard.GetState();
        MouseState currentMouse = Mouse.GetState();

        if (currentKeyboard.IsKeyDown(Keys.Escape)) //Quitting
        {
            Exit();
        }

        bool isSpacePressed = currentKeyboard.IsKeyDown(Keys.Space) && oldKeyboard.IsKeyUp(Keys.Space);
        bool isLeftClickPressed = IsActive &&
                                  currentMouse.LeftButton == ButtonState.Pressed &&
                                  oldMouse.LeftButton == ButtonState.Released;
        bool isJumpTriggered = isSpacePressed || isLeftClickPressed;

        if (isInMainMenu) // main menu controls
        {
            UpdateBackgroundLayers(gameTime, false);
            mainMenu.Update(currentMouse, oldMouse, IsActive);
            MediaPlayer.Volume = mainMenu.MusicVolume * maxMusicVolume; // sets music volume
            sfxVolume = mainMenu.SfxVolume; // take a wild guess
            playerDragon.JumpSoundVolume = sfxVolume;

            if (!menu_music) // plays the menu music if it's not already playing
            {
                MediaPlayer.Play(menuMusic);
                menu_music = true;
            }

            // coolest thing ever (makes a sound so you know how much you changed the sound effect volume)
            if (mainMenu.IsSfxSliderReleased && sfxVolume > 0f)
            {
                scoreSound.Play(sfxVolume * 0.65f, 0f, 0f);
            }

            if (mainMenu.IsPlayClicked(currentMouse, oldMouse, IsActive)) // gameplay starts
            {
                isInMainMenu = false;
                UpdateWindowTitle();
            }
            else if (mainMenu.IsExitClicked(currentMouse, oldMouse, IsActive)) // quit button
            {
                Exit();
            }
        }
        else if (!isGameStarted) // the part between menu and gameplay
        {
            UpdateBackgroundLayers(gameTime, false);
            MediaPlayer.Stop(); //stops menu music before game starts
            menu_music = false;

            if (isJumpTriggered) // starts the gameplay
            {
                isGameStarted = true;
                MediaPlayer.Play(backgroundMusic);
                playerDragon.Jump();
                UpdateWindowTitle();
            }
        }
        else if (!isGameOver && !isGameWon) // gameplay
        {
            if (isJumpTriggered)
            {
                playerDragon.Jump();
            }

            playerDragon.Update(gameTime);
            dragonTail.UpdateTail(gameTime, playerDragon.Position, playerDragon.FlightAngle);
            UpdateBackgroundLayers(gameTime, true);

            float elapsedSeconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
            nextColumnTimer -= elapsedSeconds;
            if (nextColumnTimer <= 0f)
            {
                SpawnColumnPair();
                nextColumnTimer = columnDelay;
            }

            Rectangle dragonBounds = playerDragon.GetBounds(); // gets the hitbox

            for (int i = activeColumns.Count - 1; i >= 0; i--)
            {
                Columns columnPair = activeColumns[i];
                columnPair.Update(gameTime);

                if (!isGameOver && columnPair.CheckCollision(dragonBounds)) //when you hit a tower
                {
                    if (playerDragon.HasShield)
                    {
                        if (columnPair.CheckTopCollision(dragonBounds))
                        {
                            SpawnBricksForPart(columnPair.GetTopColumnBounds(), 8);
                            columnPair.BreakTopColumn();
                        }

                        if (columnPair.CheckBottomCollision(dragonBounds))
                        {
                            SpawnBricksForPart(columnPair.GetBottomColumnBounds(), 8);
                            columnPair.BreakBottomColumn();
                        }
                    }
                    else
                    {
                        TriggerGameOver();
                    }
                }

                if (!columnPair.HasPassedDragon && columnPair.Position.X + columnPair.ColumnWidth < playerDragon.Position.X)
                {
                    columnPair.HasPassedDragon = true;
                    playerScore++; // getting a point
                    if (sfxVolume > 0f) // only plays sound effect if it's on
                    {
                        scoreSound.Play(sfxVolume * 0.65f, 0f, 0f);
                    }
                    if (!isGameOver && playerScore >= winningScore) // winning
                    {
                        isGameWon = true;
                        MediaPlayer.Stop();
                    }
                    UpdateWindowTitle();
                }

                if (columnPair.Position.X + columnPair.ColumnWidth < 0) // deletes column when off screen
                {
                    activeColumns.RemoveAt(i);
                }
            }

            // checks shield pickups
            for (int i = activeShieldPickups.Count - 1; i >= 0; i--)
            {
                ShieldPickup shieldPickup = activeShieldPickups[i];
                shieldPickup.Update(gameTime);

                if (dragonBounds.Intersects(shieldPickup.GetBounds()))
                {
                    playerDragon.ActivateShield(shieldDuration);
                    activeShieldPickups.RemoveAt(i);
                }
                else if (shieldPickup.Position.X + shieldPickup.ShieldIconWidth < 0)
                {
                    activeShieldPickups.RemoveAt(i);
                }
            }

            UpdateBrickDebris(gameTime);

            if (!isGameOver && !isGameWon && (dragonBounds.Top <= 0 || dragonBounds.Bottom >= playableHeight))
            {
                TriggerGameOver(); // game over when too high/low
            }
        }
        else // game over or win screen
        {
            if (isGameOver)
            {
                playerDragon.UpdateDeathAnimation(gameTime);
            }

            UpdateBrickDebris(gameTime);

            bool isRestartTriggered = (currentKeyboard.IsKeyDown(Keys.R) && oldKeyboard.IsKeyUp(Keys.R)) || isSpacePressed;
            if (isRestartTriggered)
            {
                RestartGame(); // yea it does that
            }
        }

        oldKeyboard = currentKeyboard;
        oldMouse = currentMouse;

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue); // clears everything first

        _spriteBatch.Begin(blendState: BlendState.NonPremultiplied);

        // draws every background layer
        foreach (ParallaxLayer backgroundLayer in backgroundLayers)
        {
            backgroundLayer.Draw(_spriteBatch);
        }

        // draws the columns
        foreach (Columns columnPair in activeColumns)
        {
            columnPair.Draw(_spriteBatch);
        }

        foreach (ShieldPickup shieldPickup in activeShieldPickups)
        {
            shieldPickup.Draw(_spriteBatch);
        }

        foreach (BrickDebris brickPiece in activeBrickDebris)
        {
            brickPiece.Draw(_spriteBatch);
        }

        groundLayer.Draw(_spriteBatch);

        // draws the dragon and it's tail if not dead yet
        if (!playerDragon.IsDead)
        {
            dragonTail.Draw(_spriteBatch);
            playerDragon.Draw(_spriteBatch);
        }

        // little dark menu effect
        if (isInMainMenu)
        {
            mainMenu.DrawOverlay(_spriteBatch);
        }
        else if (isGameOver || isGameWon)
        {
            Rectangle endScreenOverlayBounds = new Rectangle(0, 0, screenWidth, screenHeight);
            _spriteBatch.Draw(shapeTexture, endScreenOverlayBounds, new Color(0, 0, 0, 120));

            if (playerDragon.IsDead)
            {
                playerDragon.Draw(_spriteBatch);
            }
        }

        _spriteBatch.End();

        _spriteBatch.Begin();

        if (isInMainMenu)
        {
            mainMenu.DrawText(_spriteBatch);
        }
        else
        {
            string scoreText = "Score: " + playerScore + " / " + winningScore;
            _spriteBatch.DrawString(scoreFont, scoreText, new Vector2(22f, 22f), Color.Black * 0.5f);
            _spriteBatch.DrawString(scoreFont, scoreText, new Vector2(20f, 20f), Color.White);

            if (playerDragon.HasShield)
            {
                string shieldText = "Shield: " + playerDragon.ShieldTimeLeft.ToString("0.0") + "s";
                _spriteBatch.DrawString(scoreFont, shieldText, new Vector2(22f, 56f), Color.Black * 0.5f);
                _spriteBatch.DrawString(scoreFont, shieldText, new Vector2(20f, 54f), Color.DeepSkyBlue);
            }

            if (isGameWon)
            {
                DrawCenteredText("You Win!", screenHeight / 2f - 30f, Color.Gold);
                DrawCenteredText("Press R or Space to Restart", screenHeight / 2f + 20f, Color.White);
            }
            else if (isGameOver)
            {
                DrawCenteredText("Game Over!", screenHeight / 2f - 30f, Color.OrangeRed);
                DrawCenteredText("Press R or Space to Restart", screenHeight / 2f + 20f, Color.White);
            }
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    // Functions!!
    private void AddBackgroundLayer(string spritesDirectory, string fileName, float scrollSpeed)
    {
        Texture2D layerTexture = Texture2D.FromFile(GraphicsDevice, Path.Combine(spritesDirectory, fileName));
        backgroundTextures.Add(layerTexture);
        backgroundLayers.Add(new ParallaxLayer(layerTexture, scrollSpeed, screenHeight));
    }

    private void UpdateBackgroundLayers(GameTime gameTime, bool includeGround)
    {
        foreach (ParallaxLayer backgroundLayer in backgroundLayers)
        {
            backgroundLayer.Update(gameTime);
        }

        if (includeGround)
        {
            groundLayer.Update(gameTime);
        }
    }

    // spawns a new tower pair with random gap
    private void SpawnColumnPair()
    {
        int minGapCenterY = 100 + columnGapHeight / 2;
        int maxGapCenterY = playableHeight - 100 - columnGapHeight / 2;
        int selectedGapCenterY = gapRandomizer.Next(minGapCenterY, maxGapCenterY);

        Columns spawnedColumn = new Columns(
            towerTexture,
            screenWidth + 20f,
            selectedGapCenterY,
            columnGapHeight,
            playableHeight
        );

        activeColumns.Add(spawnedColumn);

        // random chance to spawn a shield every 3-4 towers
        columnsSinceShieldCheck++;
        if (columnsSinceShieldCheck >= shieldCheckInterval)
        {
            columnsSinceShieldCheck = 0;
            shieldCheckInterval = gapRandomizer.Next(3, 5);

            if (!playerDragon.HasShield && activeShieldPickups.Count == 0 && gapRandomizer.Next(100) < shieldSpawnChance)
            {
                Vector2 shieldSpawnPosition = new Vector2(screenWidth + 20f + spawnedColumn.ColumnWidth / 2f, selectedGapCenterY);
                activeShieldPickups.Add(new ShieldPickup(shieldIconTexture, shieldSpawnPosition));
            }
        }
    }

    // spawns flying bricks when a shielded dragon breaks a tower part
    private void SpawnBricksForPart(Rectangle brokenPartBounds, int brickCount)
    {
        if (brokenPartBounds.Height <= 0)
        {
            return;
        }

        for (int i = 0; i < brickCount; i++)
        {
            float brickSpawnX = brokenPartBounds.X + gapRandomizer.Next(10, brokenPartBounds.Width - 10);
            float brickSpawnY = brokenPartBounds.Y + gapRandomizer.Next(0, brokenPartBounds.Height);
            float brickSpeedX = gapRandomizer.Next(110, 340);
            float brickSpeedY = gapRandomizer.Next(-260, 120);
            float brickSpinSpeed = (float)(gapRandomizer.NextDouble() * 12.0 - 6.0);
            float brickScale = 0.0065f + (float)(gapRandomizer.NextDouble() * 0.003);

            activeBrickDebris.Add(new BrickDebris(
                brickTexture,
                new Vector2(brickSpawnX, brickSpawnY),
                new Vector2(brickSpeedX, brickSpeedY),
                brickSpinSpeed,
                brickScale
            ));
        }
    }

    private void UpdateBrickDebris(GameTime gameTime)
    {
        for (int i = activeBrickDebris.Count - 1; i >= 0; i--)
        {
            activeBrickDebris[i].Update(gameTime);
            if (activeBrickDebris[i].IsFinished)
            {
                activeBrickDebris.RemoveAt(i);
            }
        }
    }

    // handles collision loss and starts death animation
    private void TriggerGameOver()
    {
        isGameOver = true;
        MediaPlayer.Stop();
        playerDragon.StartDeathAnimation();
        if (sfxVolume > 0f)
        {
            deathSound.Play(sfxVolume, 0f, 0f);
        }
        UpdateWindowTitle();
    }

    // resets everything for a new run
    private void RestartGame()
    {
        MediaPlayer.Stop();
        playerScore = 0;
        isGameStarted = false;
        isGameOver = false;
        isGameWon = false;
        nextColumnTimer = 0.6f;
        columnsSinceShieldCheck = 0;
        shieldCheckInterval = gapRandomizer.Next(3, 5);

        activeColumns.Clear();
        activeShieldPickups.Clear();
        activeBrickDebris.Clear();
        playerDragon.Reset(new Vector2(180f, playableHeight / 2f));
        dragonTail.Reset(playerDragon.Position);
        UpdateWindowTitle();
    }

    private void DrawCenteredText(string message, float textCenterY, Color textColor)
    {
        Vector2 textSize = scoreFont.MeasureString(message);
        Vector2 textPosition = new Vector2((screenWidth - textSize.X) / 2f, textCenterY - textSize.Y / 2f);
        _spriteBatch.DrawString(scoreFont, message, textPosition + new Vector2(2f, 2f), Color.Black * 0.6f);
        _spriteBatch.DrawString(scoreFont, message, textPosition, textColor);
    }

    // changes the game/program name, cool
    private void UpdateWindowTitle()
    {
        if (isInMainMenu)
        {
            Window.Title = "Flappy Dragon | Main Menu";
        }
        else if (!isGameStarted)
        {
            Window.Title = "Flappy Dragon | Press Space or Left Click to Start";
        }
        else if (isGameWon)
        {
            Window.Title = "Flappy Dragon | You Win! Score: " + playerScore + " | Press R or Space to Restart";
        }
        else if (isGameOver)
        {
            Window.Title = "Flappy Dragon | Game Over! Score: " + playerScore + " | Press R or Space to Restart";
        }
        else
        {
            Window.Title = "Flappy Dragon | Score: " + playerScore + " / " + winningScore;
        }
    }
}
