using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core;

namespace Services
{
    public class RoomQueryService
    {
        private readonly AppDbContext _context = new AppDbContext();

        public RoomQueryService()
        {
        }
        public void GetAvailableRooms()
        {
            Console.WriteLine("--- 1. WHERE: Вільні номери ---");
            var rooms = _context.Rooms.Where(r => r.Status == "Вільний").ToList();
            Console.WriteLine($"Знайдено {rooms.Count} вільних номерів");
            foreach (var room in rooms)
                Console.WriteLine($"  • {room.RoomNumber} ({room.Type}) - {room.PricePerDay} грн");
            Console.WriteLine();
        }

        public void GetFirstLuxuryRoom()
        {
            Console.WriteLine("--- 2. FIRSTORDEFAULT: Перший номер Люкс ---");
            var room = _context.Rooms.FirstOrDefault(r => r.Type == "Люкс");
            if (room != null)
                Console.WriteLine($"  Знайдено: {room.RoomNumber} - {room.Description}");
            Console.WriteLine();
        }

        public void FindRoomById(int id)
        {
            Console.WriteLine($"--- 3. FIND: Номер з ID = {id} ---");
            var room = _context.Rooms.Find(id);
            if (room != null)
                Console.WriteLine($"  {room.RoomNumber} ({room.Type}) - {room.Status}");
            Console.WriteLine();
        }

        public void GetRoomsSortedByPrice()
        {
            Console.WriteLine("--- 4. ORDERBY: Сортування за ціною ---");
            var rooms = _context.Rooms.OrderBy(r => r.PricePerDay).Take(3).ToList();
            foreach (var room in rooms)
                Console.WriteLine($"  {room.PricePerDay} грн - {room.RoomNumber}");
            Console.WriteLine();
        }

        public void GetRoomStatistics()
        {
            Console.WriteLine("--- 5. COUNT: Статистика ---");
            Console.WriteLine($"  Всього номерів: {_context.Rooms.Count()}");
            Console.WriteLine($"  Вільних: {_context.Rooms.Count(r => r.Status == "Вільний")}");
            Console.WriteLine($"  Зайнятих: {_context.Rooms.Count(r => r.Status == "Зайнятий")}");
            Console.WriteLine();
        }

        public void GetAveragePriceStatistics()
        {
            Console.WriteLine("--- 6. AVERAGE: Середня ціна ---");
            var avg = _context.Rooms.Average(r => r.PricePerDay);
            Console.WriteLine($"  Середня ціна: {avg:F2} грн");
            Console.WriteLine($"  Мін: {_context.Rooms.Min(r => r.PricePerDay)} грн");
            Console.WriteLine($"  Макс: {_context.Rooms.Max(r => r.PricePerDay)} грн");
            Console.WriteLine();
        }

        public void GetRoomsGroupedByFloor()
        {
            Console.WriteLine("--- 7. GROUPBY: Групування за поверхом ---");
            var groups = _context.Rooms
                .GroupBy(r => r.Floor)
                .Select(g => new { Floor = g.Key, Count = g.Count(), AvgPrice = g.Average(r => r.PricePerDay) })
                .ToList();
            foreach (var g in groups)
                Console.WriteLine($"  Поверх {g.Floor}: {g.Count} номерів, середня ціна {g.AvgPrice:F2} грн");
            Console.WriteLine();
        }
    }
}
