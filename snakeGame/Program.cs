using System;

namespace SnakeGameProject
{
    class Program
    {
        static void Main(string[] args)
        {
            // Khởi tạo một thực thể (object) của trò chơi
            SnakeGame myGame = new SnakeGame();
            
            // Bắt đầu trò chơi
            myGame.Start();

            // Giữ màn hình sau khi thua
            Console.WriteLine("Nhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}