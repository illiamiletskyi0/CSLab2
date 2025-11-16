using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class GuestQueryService
    {
        private readonly AppDbContext _context = new AppDbContext();

        public GuestQueryService()
        {
        }

        public void GetVipGuests()
        {
            Console.WriteLine("--- 1. WHERE: VIP гості ---");
            var vipGuests = _context.Guests.Where(g => g.Status == "VIP").ToList();
            Console.WriteLine($"Знайдено {vipGuests.Count} VIP гостей:");
            foreach (var guest in vipGuests)
                Console.WriteLine($"  • {guest.FirstName} {guest.LastName} ({guest.Country})");
            Console.WriteLine();
        }

        public void GetGuestByEmail()
        {
            Console.WriteLine("--- 2. FIRSTORDEFAULT: Пошук за email ---");
            var guest = _context.Guests.FirstOrDefault(g => g.Email.Contains("john"));
            if (guest != null)
                Console.WriteLine($"  Знайдено: {guest.FirstName} {guest.LastName} - {guest.Email}");
            Console.WriteLine();
        }

        public void GetGuestsByCountry()
        {
            Console.WriteLine("--- 3. GROUPBY: Гості за країнами ---");
            var byCountry = _context.Guests
                .GroupBy(g => g.Country)
                .Select(g => new { Country = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .ToList();
            foreach (var group in byCountry)
                Console.WriteLine($"  {group.Country}: {group.Count} гостей");
            Console.WriteLine();
        }

        public void GetGuestsStatistics()
        {
            Console.WriteLine("--- 4. COUNT: Статистика гостей ---");
            Console.WriteLine($"  Всього гостей: {_context.Guests.Count()}");
            Console.WriteLine($"  VIP: {_context.Guests.Count(g => g.Status == "VIP")}");
            Console.WriteLine($"  Звичайних: {_context.Guests.Count(g => g.Status == "Звичайний")}");
            Console.WriteLine();
        }
    }
}
