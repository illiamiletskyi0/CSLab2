using Core;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Services
{
    public class ReservationQueryService
    {
        private readonly AppDbContext _context = new AppDbContext();

        public ReservationQueryService()
        {
        }

        public void GetActiveReservations()
        {
            Console.WriteLine("--- 1. WHERE: Активні бронювання ---");
            var active = _context.Reservations.Where(r => r.Status == "Активне").ToList();
            Console.WriteLine($"Активних бронювань: {active.Count}");
            foreach (var res in active)
                Console.WriteLine($"  • Заїзд: {res.CheckInDate:dd.MM.yyyy}, Виїзд: {res.CheckOutDate:dd.MM.yyyy}");
            Console.WriteLine();
        }

        public void GetReservationWithGuest()
        {
            Console.WriteLine("--- 2. INCLUDE: Бронювання з гостями ---");
            var reservations = _context.Reservations
                .Include(r => r.Guest)
                .Include(r => r.Room)
                .Take(3)
                .ToList();
            foreach (var res in reservations)
                Console.WriteLine($"  • {res.Guest.FirstName} {res.Guest.LastName} - номер {res.Room.RoomNumber}");
            Console.WriteLine();
        }

        public void GetReservationsStatistics()
        {
            Console.WriteLine("--- 3. COUNT: Статистика бронювань ---");
            Console.WriteLine($"  Всього: {_context.Reservations.Count()}");
            Console.WriteLine($"  Активних: {_context.Reservations.Count(r => r.Status == "Активне")}");
            Console.WriteLine($"  Підтверджених: {_context.Reservations.Count(r => r.Status == "Підтверджене")}");
            Console.WriteLine();
        }

        public void GetAverageGuestCount()
        {
            Console.WriteLine("--- 4. AVERAGE: Середня кількість гостей ---");
            var avg = _context.Reservations.Average(r => r.GuestCount);
            Console.WriteLine($"  Середня кількість гостей на бронювання: {avg:F1}");
            Console.WriteLine();
        }
    }
}
