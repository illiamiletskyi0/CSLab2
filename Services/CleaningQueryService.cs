using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Services
{
    public class CleaningQueryService
    {
        private readonly AppDbContext _context = new AppDbContext();

        public CleaningQueryService()
        {
        }

        public void GetScheduledCleanings()
        {
            Console.WriteLine("--- 1. WHERE: Заплановані прибирання ---");
            var scheduled = _context.Cleanings.Where(c => c.Status == "Заплановане").ToList();
            Console.WriteLine($"Заплановано: {scheduled.Count}");
            foreach (var cleaning in scheduled)
                Console.WriteLine($"  • {cleaning.CleaningType} - {cleaning.ScheduledTime:dd.MM HH:mm}");
            Console.WriteLine();
        }

        public void GetCleaningWithDetails()
        {
            Console.WriteLine("--- 2. INCLUDE: Прибирання з деталями ---");
            var cleanings = _context.Cleanings
                .Include(c => c.Room)
                .Include(c => c.Housekeeper)
                .Take(3)
                .ToList();
            foreach (var c in cleanings)
            {
                var housekeeper = c.Housekeeper != null ? $"{c.Housekeeper.FirstName} {c.Housekeeper.LastName}" : "Не призначено";
                Console.WriteLine($"  • Номер {c.Room.RoomNumber} - {c.CleaningType} - {housekeeper}");
            }
            Console.WriteLine();
        }

        public void GetCleaningsStatistics()
        {
            Console.WriteLine("--- 3. COUNT + GROUPBY: Статистика ---");
            Console.WriteLine($"  Всього: {_context.Cleanings.Count()}");
            var byStatus = _context.Cleanings
                .GroupBy(c => c.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();
            foreach (var group in byStatus)
                Console.WriteLine($"  {group.Status}: {group.Count}");
            Console.WriteLine();
        }
    }
}
