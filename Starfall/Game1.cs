using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Starfall;

public class Game1 : Game
{
    private const int ScreenWidth = 1280;
    private const int ScreenHeight = 720;

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    // 1x1 white texture; tinted and stretched to draw placeholder shapes
    private Texture2D _pixel;

    private Player _player;
    private readonly List<Projectile> _bullets = new List<Projectile>();
    private Rectangle _playArea;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferWidth = ScreenWidth;
        _graphics.PreferredBackBufferHeight = ScreenHeight;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _playArea = new Rectangle(0, 0, ScreenWidth, ScreenHeight);

        // Spawn at bottom-centre of the play area
        float startX = (ScreenWidth - Player.Width) / 2f;
        float startY = ScreenHeight - Player.Height - 40;
        _player = new Player(new Vector2(startX, startY));

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    protected override void Update(GameTime gameTime)
    {
        KeyboardState keyboard = Keyboard.GetState();

        // Temporary: Esc closes the game (becomes Pause on Day 5)
        if (keyboard.IsKeyDown(Keys.Escape))
            Exit();

        // The player may add new bullets to the list
        _player.Update(gameTime, keyboard, _playArea, _bullets);

        // Move bullets (nothing is removed inside the loop)
        foreach (Projectile bullet in _bullets)
            bullet.Update(gameTime, _playArea);

        // Remove finished bullets after the loop
        _bullets.RemoveAll(b => !b.IsActive);

        // Temporary debug info: bullet count in the window title (removed on Day 5)
        Window.Title = "STARFALL | bullets: " + _bullets.Count;

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(8, 12, 30)); // dark navy space

        _spriteBatch.Begin();

        foreach (Projectile bullet in _bullets)
            bullet.Draw(_spriteBatch, _pixel);

        _player.Draw(_spriteBatch, _pixel);

        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
