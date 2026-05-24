using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SFML.System;
using SFML.Window;
using SFML.Audio;
using SFML.Graphics;
using SFML.Learning;


namespace Arcanoid
{
    class Program : Game
    {
        static RenderWindow window;

        static Texture ballTexture;
        static Texture stickTexture;
        static Texture blockTexture;

        static Sprite stick;
        static Sprite[] bloks;
        static Ball ball;

        public static void SetStartPosition()
        {
            int index = 0;
            for (int y = 0; y < 10; y++)
            {
                for (int x = 0; x < 10; x++)
                {
                    bloks[index] = new Sprite(blockTexture);
                    bloks[index].Position = new Vector2f(x * 65 + 75, y * 30 + 50);
                    index++;
                }
            }

            stick.Position = new Vector2f(400, 500);
            ball.sprite.Position = new Vector2f(375, 400);
        }

        static void Main(string[] args)
        {
            window = new RenderWindow( new VideoMode(800, 600), "Game");
            window.SetFramerateLimit(60);
            window.Closed += Window_Closed;

            // Load Textures
            ballTexture = new Texture("Ball.png");
            stickTexture = new Texture("Stick.png");
            blockTexture = new Texture("Block.png");

            ball = new Ball(ballTexture);
            stick = new Sprite(stickTexture);
            bloks = new Sprite[100];

            for (int i = 0; i < bloks.Length; i++) bloks[i] = new Sprite(blockTexture);

            SetStartPosition();

            while (window.IsOpen == true)
            {
                window.Clear();

                window.DispatchEvents();

                if (Mouse.IsButtonPressed(Mouse.Button.Left))
                {
                    ball.Start(10, new Vector2f(0, -1));
                }

                ball.Move(new Vector2i(0, 0), new Vector2i(800, 600));

                ball.CheckCollision(stick, "Stick");
                for (int i = 0; i < bloks.Length; i++)
                {
                    if (ball.CheckCollision(bloks[i], "Block") == true)
                    {
                        bloks[i].Position = new Vector2f(1000, 1000);
                        break;
                    }
                }

                // Stick
                stick.Position = new Vector2f(Mouse.GetPosition(window).X - stick.Texture.Size.X * 0.5f, stick.Position.Y);

                //Draw
                window.Draw(ball.sprite);
                window.Draw(stick);
                for (int i = 0; i < bloks.Length; i++)
                {
                    window.Draw(bloks[i]);
                }

                window.Display();
            }
        }

        private static void Window_Closed(object sender, EventArgs e)
        {
            window.Close();
        }
    }

}
