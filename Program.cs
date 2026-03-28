using System;
using TheReelList.Models;

namespace TheReelList
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("============================================");
            Console.WriteLine("     TheReelList - Керування колекцією     ");
            Console.WriteLine("============================================\n");
            
            Console.WriteLine("--- Тестування класу User ---");
            try
            {
                User user = new User("Назар Губа", "nazar27@gmail.com", "password123");
                user.DisplayInfo();
                Console.WriteLine($"ToString: {user}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}\n");
            }
            
            Console.WriteLine("--- Тестування класу Movie ---");
            try
            {
                Movie interstellar = new Movie("Інтерстеллар", 2014);
                Console.WriteLine($"Створено фільм: {interstellar}");
                interstellar.UpdateRating(10);
                Console.WriteLine($"Оновлено рейтинг: {interstellar}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}\n");
            }
            
            Console.WriteLine("--- Тестування класу TVSeries ---");
            try
            {
                TVSeries lastOfUs = new TVSeries("Останні з нас", 2023, "Драма", 2);
                Console.WriteLine($"Створено серіал: {lastOfUs}");
                lastOfUs.UpdateProgress(1, 4);
                Console.WriteLine($"Прогрес: {lastOfUs.GetProgressString()}");
                lastOfUs.Rating = 9;
                Console.WriteLine($"Оновлено рейтинг: {lastOfUs}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}\n");
            }
            
            Console.WriteLine("--- Тестування валідації ---");
            try
            {
                Movie invalidMovie = new Movie("", 2024);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Валідація назви: {ex.Message}");
            }
            
            try
            {
                TVSeries invalidSeries = new TVSeries("Тест", 2024, "Драма", 3);
                invalidSeries.CurrentSeason = 5;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Валідація сезону: {ex.Message}");
            }
            
            Console.WriteLine("\n============================================");
            Console.WriteLine("Натисніть будь-яку клавішу для завершення...");
            Console.ReadKey();
        }
    }
}