using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Security.Cryptography;

namespace Topic_1_5_Summative
{

    public enum Screen
    {
        Cover,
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
        MouseState prevMouseState;

        Rectangle window;

        Texture2D dioStandingTexture;
        Texture2D shadowDioTexture;
        Texture2D jotaroStandingTexture;
        Texture2D starPlatniumidleTexture;
        Texture2D theWorldandDioTexture;
        Texture2D pixelTexture;
        Texture2D knifeTexture;
        Texture2D jjbaIntroTexture;

        Rectangle dioStandingRect;
        Rectangle shadowDioRect;
        Rectangle jotaroStandingRect;
        Rectangle starPlatniumidleRect;
        Rectangle shadowDioStandingRect;
        Rectangle theWorldandDioRect;
        Rectangle knifeRect;
        Rectangle jjbaIntroRect;


        double fightTimer;
        bool isTimeStopped;
        float timeStopFlash;
        Random rng = new Random();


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

            ResetAnimation(); //Method
            currentScreen = Screen.Cover;

            base.Initialize();
        }

        private void ResetAnimation() //Method to reset animation
        {
            fightTimer = 0f;
            isTimeStopped = false;
            timeStopFlash = 0f;


            jotaroStandingRect = new Rectangle(120, 320, 140, 220);
            starPlatniumidleRect = new Rectangle(60, 290, 150, 230);

            dioStandingRect = new Rectangle(740, 320, 140, 220);
            shadowDioRect = new Rectangle(740, 320, 140, 220);
            shadowDioStandingRect = new Rectangle(740, 320, 140, 220);
            theWorldandDioRect = new Rectangle(720, 290, 190, 240);
        }

        protected override void LoadContent()
        {
            // TODO: use this.Content to load your game content here
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            dioStandingTexture = Content.Load<Texture2D>("DioStanding");
            shadowDioTexture = Content.Load<Texture2D>("ShadowDIO");
            jotaroStandingTexture = Content.Load<Texture2D>("JotaroStanding");
            starPlatniumidleTexture = Content.Load<Texture2D>("star platnium idle");
            theWorldandDioTexture = Content.Load<Texture2D>("the world and dio");
            knifeTexture = Content.Load<Texture2D>("knife");
            jjbaIntroTexture = Content.Load<Texture2D>("JJBAintro");


            pixelTexture = new Texture2D(GraphicsDevice, 1, 1);
            pixelTexture.SetData(new[] { Color.White });
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            prevMouseState = mouseState;
            mouseState = Mouse.GetState();
            bool leftClicked = mouseState.LeftButton == ButtonState.Pressed && prevMouseState.LeftButton == ButtonState.Released;

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (currentScreen == Screen.Cover)
            {
                if (leftClicked)
                {
                    ResetAnimation();
                    currentScreen = Screen.Intro;
                }
            }
            else if (currentScreen == Screen.Intro)
            { 
                int bob = (int)(Math.Sin(gameTime.TotalGameTime.TotalSeconds * 4) * 4);
                jotaroStandingRect.Y = 320 + bob;
                dioStandingRect.Y = 320 - bob;

                if (leftClicked)
                {
                    ResetAnimation();
                    currentScreen = Screen.Fight;
                }
            }
            else if (currentScreen == Screen.Fight)
            {
                fightTimer += dt;


                if (fightTimer < 2.0f)  //Walking towards each other
                {
                    isTimeStopped = false;
                    jotaroStandingRect.X += 2;
                    dioStandingRect.X -= 2;
                    shadowDioRect = dioStandingRect;
                }

                else if (fightTimer < 4.0f)  //Clashing
                {
                    isTimeStopped = false;

                    starPlatniumidleRect.X = jotaroStandingRect.X + 40 + rng.Next(-8, 9);
                    starPlatniumidleRect.Y = jotaroStandingRect.Y - 20 + rng.Next(-8, 9);

                    theWorldandDioRect.X = dioStandingRect.X - 50 + rng.Next(-8, 9);
                    theWorldandDioRect.Y = dioStandingRect.Y - 20 + rng.Next(-8, 9);

                }

                else if (fightTimer < 7.0f) //Time Stop
                {
                    if (!isTimeStopped)
                    {
                        isTimeStopped = true;
                        timeStopFlash = 0.85f;
                    }


                    if (timeStopFlash > 0.35f)
                        timeStopFlash -= dt * 1.5f;

                    if (fightTimer > 5.2f && fightTimer < 5.3f)
                    {
                        dioStandingRect.X = jotaroStandingRect.X - 110;
                        theWorldandDioRect.X = dioStandingRect.X - 20;
                    }


                    if (fightTimer > 5.8f && fightTimer < 6.3f)
                    {
                        dioStandingRect.X += 3;
                        theWorldandDioRect.X += 4;
                    }
                }

                else if (fightTimer < 9.2f) //Dio losing
                {
                    isTimeStopped = false;
                    timeStopFlash = 0f;

                    if (fightTimer < 7.6f)
                    {
                        starPlatniumidleRect.X = dioStandingRect.X + 20;
                        dioStandingRect.X += 14;
                        dioStandingRect.Y -= 3;
                    }
                    else
                    {

                        if (dioStandingRect.Y < 380)
                            dioStandingRect.Y += 8;
                    }
                }

                else
                {
                    currentScreen = Screen.End;
                }
            }
            else if (currentScreen == Screen.End)
            {

                if (leftClicked)
                {
                    ResetAnimation();
                    currentScreen = Screen.Intro;
                }
            }
            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            // TODO: Add your drawing code here

            if (isTimeStopped)
                GraphicsDevice.Clear(new Color(35, 25, 65));
            else
                GraphicsDevice.Clear(new Color(25, 25, 35));

            _spriteBatch.Begin();

            if (currentScreen == Screen.Cover)
            {
                _spriteBatch.Draw(jjbaIntroTexture, new Rectangle(0, 0, window.Width, window.Height), Color.White);
            }
            else if (currentScreen == Screen.Intro)
            {

                _spriteBatch.Draw(jotaroStandingTexture, jotaroStandingRect, Color.White);
                _spriteBatch.Draw(shadowDioTexture, dioStandingRect, Color.White);
            }
            else if (currentScreen == Screen.Fight)
            {

                Color jotaroTint = isTimeStopped ? Color.CornflowerBlue : Color.White;
                _spriteBatch.Draw(jotaroStandingTexture, jotaroStandingRect, jotaroTint);

                if (fightTimer >= 2.0f && !isTimeStopped)
                {
                    _spriteBatch.Draw(starPlatniumidleTexture, starPlatniumidleRect, Color.White);
                }


                if (fightTimer < 2.0f)
                {
                    _spriteBatch.Draw(shadowDioTexture, dioStandingRect, Color.White);
                }
                else if (fightTimer < 4.0f)
                {
                    _spriteBatch.Draw(theWorldandDioTexture, theWorldandDioRect, Color.White);

                    _spriteBatch.Draw(knifeTexture, knifeRect, Color.White);
                }
                else if (isTimeStopped)
                {

                    _spriteBatch.Draw(theWorldandDioTexture, theWorldandDioRect, Color.Gold);
                    _spriteBatch.Draw(dioStandingTexture, dioStandingRect, Color.White);
                }
                else
                {

                    _spriteBatch.Draw(dioStandingTexture, dioStandingRect, Color.IndianRed);
                }


                if (isTimeStopped && timeStopFlash > 0f)
                {
                    _spriteBatch.Draw(pixelTexture, window, Color.MediumPurple * timeStopFlash);
                }

            }
            else if (currentScreen == Screen.End)
            {

                jotaroStandingRect = new Rectangle(350, 300, 160, 240);
                starPlatniumidleRect = new Rectangle(470, 270, 170, 250);
                _spriteBatch.Draw(jotaroStandingTexture, jotaroStandingRect, Color.White);
                _spriteBatch.Draw(starPlatniumidleTexture, starPlatniumidleRect, Color.White);
            }
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}