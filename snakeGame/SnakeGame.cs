using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace SnakeGameProject
{
    public class SnakeGame
    {
        private int width = 30;
        private int height = 20;
        private List<Point> snake;
        private Point food;
        private Direction dir = Direction.Right;
        private bool isGameOver = false;
        private int score = 0;

        struct Point
        {
            public int x, y;
            public Point(int x, int y) { this.x = x; this.y = y; }
        }

        enum Direction { Up, Down, Left, Right }

        public void Start()
        {
            Setup();
            Draw(); // Vẽ màn hình ban đầu

            while (!isGameOver)
            {
                if (Console.KeyAvailable)
                {
                    Input();
                    Logic();
                    Draw();
                }
                Thread.Sleep(10); 
            }

            Console.SetCursorPosition(width / 4, height / 2);
            Console.WriteLine($"GAME OVER! Điểm: {score}");
        }

        private void Setup()
        {
            Console.CursorVisible = false;
            snake = new List<Point> { new Point(10, 10), new Point(9, 10), new Point(8, 10) };
            SpawnFood();
        }

        private void SpawnFood()
        {
            Random rand = new Random();
            food = new Point(rand.Next(1, width - 1), rand.Next(1, height - 1));
        }

        private void Input()
        {
            var key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.W: if (dir != Direction.Down) dir = Direction.Up; break;
                case ConsoleKey.S: if (dir != Direction.Up) dir = Direction.Down; break;
                case ConsoleKey.A: if (dir != Direction.Right) dir = Direction.Left; break;
                case ConsoleKey.D: if (dir != Direction.Left) dir = Direction.Right; break;
            }
        }

        private void Logic()
        {
            Point head = snake[0];
            Point newHead = head;

            if (dir == Direction.Up) newHead.y--;
            if (dir == Direction.Down) newHead.y++;
            if (dir == Direction.Left) newHead.x--;
            if (dir == Direction.Right) newHead.x++;

            if (newHead.x <= 0 || newHead.x >= width - 1 || newHead.y <= 0 || newHead.y >= height - 1)
                isGameOver = true;

            if (snake.Any(p => p.x == newHead.x && p.y == newHead.y))
                isGameOver = true;

            snake.Insert(0, newHead);

            if (newHead.x == food.x && newHead.y == food.y)
            {
                score += 10;
                SpawnFood();
            }
            else
            {
                snake.RemoveAt(snake.Count - 1);
            }
        }

        private void Draw()
        {
            Console.SetCursorPosition(0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (y == 0 || y == height - 1 || x == 0 || x == width - 1) Console.Write("#");
                    else if (x == food.x && y == food.y) Console.Write("O");
                    else if (snake.Any(p => p.x == x && p.y == y)) Console.Write("■");
                    else Console.Write(" ");
                }
                Console.WriteLine();
            }
        }
    }
}