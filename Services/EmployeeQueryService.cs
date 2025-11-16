using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class EmployeeQueryService
    {
        private readonly AppDbContext _context = new AppDbContext();

        public EmployeeQueryService()
        {
        }

        public void GetEmployeesByPosition()
        {
            Console.WriteLine("--- 1. WHERE: Покоївки ---");
            var housekeepers = _context.Employees.Where(e => e.Position == "Покоївка").ToList();
            Console.WriteLine($"Знайдено {housekeepers.Count} покоївок:");
            foreach (var emp in housekeepers)
                Console.WriteLine($"  • {emp.FirstName} {emp.LastName} (працює з {emp.HireDate:dd.MM.yyyy})");
            Console.WriteLine();
        }

        public void GetNewestEmployee()
        {
            Console.WriteLine("--- 2. ORDERBY + FIRSTORDEFAULT: Найновіший працівник ---");
            var newest = _context.Employees.OrderByDescending(e => e.HireDate).FirstOrDefault();
            if (newest != null)
                Console.WriteLine($"  {newest.FirstName} {newest.LastName} - {newest.Position} (з {newest.HireDate:dd.MM.yyyy})");
            Console.WriteLine();
        }

        public void GetEmployeesStatistics()
        {
            Console.WriteLine("--- 3. COUNT + GROUPBY: Статистика за посадами ---");
            var byPosition = _context.Employees
                .GroupBy(e => e.Position)
                .Select(g => new { Position = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .ToList();
            foreach (var group in byPosition)
                Console.WriteLine($"  {group.Position}: {group.Count} осіб");
            Console.WriteLine();
        }

        public void GetEmployeesSortedByHireDate()
        {
            Console.WriteLine("--- 4. ORDERBY: Сортування за стажем ---");
            var employees = _context.Employees.OrderBy(e => e.HireDate).ToList();
            foreach (var emp in employees)
            {
                var experience = DateTime.Now.Year - emp.HireDate.Year;
                Console.WriteLine($"  {emp.FirstName} {emp.LastName} ({emp.Position}) - стаж {experience} років");
            }
            Console.WriteLine();
        }
    }
}
