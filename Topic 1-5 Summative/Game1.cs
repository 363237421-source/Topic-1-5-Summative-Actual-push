using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Topic_1_5_Summative
{

    public enum Screen
    {
        Intro,
        Fight,
        End
    }

    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Screen currentScreen;

        MouseState mouseState;

        Rectangle window;

        Texture2D dioStandingTexture;
        Texture2D shadowDioTexture;
        Texture2D jotaroStandingTexture;
        Texture2D starPlatniumidleTexture;
        Texture2D theWorldandDioTexture;

        Rectangle dioStandingRect;
        Rectangle shadowDioRect;
        Rectangle jotaroStandingRect;
        Rectangle starPlatniumidleRect;
        Rectangle shadowDioStandingRect;
        Rectangle theWorldandDioRect;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;


        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            window = new Rectangle(0, 0, 1000, 600);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();

            currentScreen = Screen.Intro;

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            dioStandingTexture = Content.Load<Texture2D>("DioStanding");
            shadowDioTexture = Content.Load<Texture2D>("ShadowDio");
            jotaroStandingTexture = Content.Load<Texture2D>("JotaroStanding");
            starPlatniumidleTexture = Content.Load<Texture2D>("star platnium idle");
            theWorldandDioTexture = Content.Load<Texture2D>("the world and dio");


        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();

            _spriteBatch.Draw(dioStandingTexture, new Vector2(100, 100), Color.White);
            _spriteBatch.Draw(shadowDioTexture, new Vector2(300, 100), Color.White);
            _spriteBatch.Draw(jotaroStandingTexture, new Vector2(500, 100), Color.White);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
