using System;
using System.IO.Pipes;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace flappyBird;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private SpriteFont font;
    private SpriteFont fontBig;
    private Texture2D pixel;
    private Texture2D playerTexture;
    private Texture2D pipeTexture;
    private Texture2D floorTexture;
    private Random random = new Random();
    private bool gameOn = false;
    private bool gameOver = false;
    private bool firstRun = true;
    private bool newHighscore = false;
    private int[] pipeY = { -100, -200, -300, -400, -500 };
    private int[] pipeX;
    private int pipeSpacing = 400;
    private int pipeSpeed = 5;
    private int playerY = 450;
    private int playerX = 200;
    private int score = 0;
    private int highScore = 0;
    private int velocityY = 5;
    private int gravity = 1;
    private int jumpStrength = -15; //negativ hastighet när du åker neråt


    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferWidth = 1000;
        _graphics.PreferredBackBufferHeight = 1000;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        pixel = new Texture2D(GraphicsDevice, 1, 1);
        pixel.SetData(new[] { Color.White });

        //ger ut X positioner för pipsen
        pipeX = new int[pipeY.Length];
        for (int i = 0; i < pipeY.Length; i++)
        {
            pipeX[i] = 1000 + i * pipeSpacing;
        }

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        playerTexture = Content.Load<Texture2D>("bird");
        pipeTexture = Content.Load<Texture2D>("pipe");
        floorTexture = Content.Load<Texture2D>("floor");
        font = Content.Load<SpriteFont>("flappyFont");
        fontBig = Content.Load<SpriteFont>("flappyFontBig");


        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
        
    if (gameOn == false && gameOver == false)
    {
    //starta spelet när mellanslag trycks
    if (Keyboard.GetState().IsKeyDown(Keys.Space) && gameOn == false)
        {
            gameOn = true;
        }
    }

        if (gameOn == true && gameOver == false)
        {
            //hoppa upp när mellanslag trycks
            if (Keyboard.GetState().IsKeyDown(Keys.Space))
            {
                velocityY = jumpStrength;
            }

            velocityY += gravity;
            playerY += velocityY;

            //flytta pipsen
            for (int i = 0; i < pipeY.Length; i++)
            {
                pipeX[i] -= pipeSpeed;

                //återanvänd pipen om den kommer utanför skärmen på vänster sida
                if (pipeX[i] < -pipeTexture.Width)
                {
                    pipeX[i] = pipeX.Max() + pipeSpacing; //placera den längst till höger

                    pipeY[i] = -150 - random.Next(0, 300); //ger slumpmässigt Y

                }
        }
        }

        if (playerY > 925 - playerTexture.Height || playerY < 0)
        {
            //stannar spelaren om Y är utanför skärmen
            playerY = Math.Clamp(playerY, 0, 925 - playerTexture.Height);
            velocityY = 0;
            gameOver = true;
            gameOn = false;
            firstRun = false;
        }

        for (int i = 0; i < pipeY.Length; i++)
        {
            //kollar om spelaren kolliderar med en pipe och då blir det "Game Over"        
            if ((playerY + playerTexture.Height >= pipeY[i] + 908 || playerY <= pipeY[i] + 640)
            && playerX + playerTexture.Width >= pipeX[i] && playerX <= pipeX[i] + playerTexture.Width)
            {
                gameOver = true;
                gameOn = false;
                firstRun = false;
            }
        }
        
        //kollar om det är highscore
        if (gameOver == true && score > highScore)
        {
            highScore = score;
            newHighscore = true;
        }

        for (int i = 0; i < pipeY.Length; i++)
        {
            //lägger till poäng när spelaren passerar en pipe
            if (pipeX[i] == playerX && gameOn == true)
            {
                score++;
            }
        }


        if (gameOn == false && firstRun == false && gameOver == true)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.R))
            {
                //återställ spelaren och poäng på R
                playerY = 450;
                velocityY = 0;
                gameOn = false;
                gameOver = false;
                firstRun = false;
                score = 0;
                newHighscore = false;


                //återställ pipsen
                for (int i = 0; i < pipeY.Length; i++)
                {
                    pipeX[i] = 1000 + i * pipeSpacing; //återställ X
                    pipeY[i] = -150 - random.Next(0, 300); //återställ Y med nytt slumpmässigt värde
                }
            }
        }
    
        
        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin();

        _spriteBatch.Draw(playerTexture, new Vector2(playerX, playerY), Color.White);

        for (int i = 0; i < pipeY.Length; i++)
        {
            _spriteBatch.Draw(pipeTexture, new Vector2(pipeX[i], pipeY[i]), Color.White);
        }

        _spriteBatch.Draw(floorTexture, new Vector2(pipeX[1] - 3000, 925), Color.White);


    if (firstRun == true && gameOn == false)
        {
        //mäter texten så att den kan centreras
        string startText = "Flappy Bird - Press Space to Start";
        Vector2 textSize = font.MeasureString(startText);               //mäter texten
        Vector2 textPos = new Vector2(
        (_graphics.PreferredBackBufferWidth - textSize.X) / 2, 300);    //centrerar
        _spriteBatch.DrawString(font, startText, textPos, Color.Yellow);
        }

    if (firstRun == false && gameOn == false && gameOver == false)
        {
        //mäter texten så att den kan centreras
        string playAgainText = "Press Space to Play Again";
        Vector2 textSize = font.MeasureString(playAgainText);               //mäter texten
        Vector2 textPos = new Vector2(
        (_graphics.PreferredBackBufferWidth - textSize.X) / 2, 300);        //centrerar
        _spriteBatch.DrawString(font, playAgainText, textPos, Color.Yellow);
        }

    if (gameOn == false && firstRun == false && gameOver == true)
        {
        //mäter texten så att den kan centreras
        string restartText = "Game Over - Press R to Restart";
        Vector2 textSize = font.MeasureString(restartText);               //mäter texten
        Vector2 textPos = new Vector2(
        (_graphics.PreferredBackBufferWidth - textSize.X) / 2, 300);      //centrerar
        _spriteBatch.DrawString(font, restartText, textPos, Color.Red);
        }

    if (gameOn == true && gameOver == false)
        {
        //mäter texten så att den kan centreras
        string scoreText = score.ToString();
        Vector2 textSize = fontBig.MeasureString(scoreText);               //mäter texten
        Vector2 textPos = new Vector2(
        (_graphics.PreferredBackBufferWidth - textSize.X) / 2, 150);    //centrerar
        _spriteBatch.DrawString(fontBig, scoreText, textPos, Color.White);
        }

        if (newHighscore == true)
        {
            //mäter texten så att den kan centreras
        string newHighscoreText = "NEW HIGHSCORE: " + highScore.ToString();
        Vector2 textSize = fontBig.MeasureString(newHighscoreText);               //mäter texten
        Vector2 textPos = new Vector2(
        (_graphics.PreferredBackBufferWidth - textSize.X) / 2, 150);           //centrerar
        _spriteBatch.DrawString(fontBig, newHighscoreText, textPos, Color.White);
        }

        _spriteBatch.DrawString(font, "High Score: " + highScore.ToString(), new Vector2(10, 10), Color.White);



        _spriteBatch.End();

        // TODO: Add your drawing code here

        base.Draw(gameTime);
    }
}