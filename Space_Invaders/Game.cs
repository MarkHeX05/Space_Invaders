using System;
using System.Collections.Generic;
using System.Text;

namespace Space_Invaders
{
    internal class Game
    {
        const int Width = 18;
        const int Height = 10;

        int playerX = Width / 2;
        int score = 0;
        int wave = 1;
        int direction = 1;

        List<Enemy> enemies = new List<Enemy>();
        List<Bullet> bullets = new List<Bullet>();

        bool gameOver = false;

        public void Start()
        {
            Console.CursorVisible = false;

            StartWave();

            while (!gameOver)
            {
                Draw();

                ConsoleKey key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.Escape)
                    break;

                if (key == ConsoleKey.LeftArrow || key == ConsoleKey.A)
                {
                    if (playerX > 0)
                        playerX--;
                }

                if (key == ConsoleKey.RightArrow || key == ConsoleKey.D)
                {
                    if (playerX < Width - 1)
                        playerX++;
                }

                if (key == ConsoleKey.Spacebar)
                    bullets.Add(new Bullet(playerX, Height - 2));

                MoveBullets();
                CheckCollisions();
                MoveEnemies();
                CheckGameOver();

                if (enemies.Count == 0)
                {
                    if (wave < 3)
                    {
                        wave++;
                        StartWave();
                    }
                    else
                    {
                        Draw();
                        Console.WriteLine();
                        Console.WriteLine("YOU WIN!");
                        Console.WriteLine("Final score: " + score);
                        break;
                    }
                }
            }

            if (gameOver)
            {
                Draw();
                Console.WriteLine();
                Console.WriteLine("GAME OVER!");
                Console.WriteLine("Final score: " + score);
            }

            Console.CursorVisible = true;
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey(true);
        }

        void StartWave()
        {
            enemies.Clear();
            bullets.Clear();

            direction = 1;

            int rows = wave == 3 ? 4 : 3;
            int columns = wave == 1 ? 4 : 5;

            int startX = (Width - columns) / 2;

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    enemies.Add(new Enemy(startX + x, y + 1));
                }
            }
        }

        void Draw()
        {
            Console.SetCursorPosition(0, 0);

            char[,] field = new char[Height, Width];

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                    field[y, x] = '.';
            }

            foreach (Enemy enemy in enemies)
            {
                field[enemy.Y, enemy.X] = 'V';
            }

            foreach (Bullet bullet in bullets)
            {
                field[bullet.Y, bullet.X] = '|';
            }

            field[Height - 1, playerX] = 'A';

            Console.WriteLine("SPACE INVADERS     Wave: " + wave + "/3");
            Console.WriteLine("+" + new string('-', Width) + "+");

            for (int y = 0; y < Height; y++)
            {
                Console.Write("|");

                for (int x = 0; x < Width; x++)
                    Console.Write(field[y, x]);

                Console.WriteLine("|");
            }

            Console.WriteLine("+" + new string('-', Width) + "+");
            Console.WriteLine("Score: " + score);
            Console.WriteLine("A/D: Move | Space: Fire | Esc: Exit");
        }

        void MoveBullets()
        {
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                bullets[i].Y--;

                if (bullets[i].Y < 0)
                    bullets.RemoveAt(i);
            }
        }

        void CheckCollisions()
        {
            for (int i = bullets.Count - 1; i >= 0; i--)
            {
                for (int j = enemies.Count - 1; j >= 0; j--)
                {
                    if (bullets[i].X == enemies[j].X &&
                        bullets[i].Y == enemies[j].Y)
                    {
                        enemies.RemoveAt(j);
                        bullets.RemoveAt(i);
                        score += 10;
                        break;
                    }
                }
            }
        }

        void MoveEnemies()
        {
            if (enemies.Count == 0)
                return;

            int minX = enemies.Min(e => e.X);
            int maxX = enemies.Max(e => e.X);

            if ((direction == 1 && maxX >= Width - 1) ||
                (direction == -1 && minX <= 0))
            {
                direction *= -1;

                foreach (Enemy enemy in enemies)
                    enemy.Y++;
            }
            else
            {
                foreach (Enemy enemy in enemies)
                    enemy.X += direction;
            }
        }

        void CheckGameOver()
        {
            foreach (Enemy enemy in enemies)
            {
                if (enemy.Y >= Height - 1)
                {
                    gameOver = true;
                    return;
                }
            }
        }
    }
}
