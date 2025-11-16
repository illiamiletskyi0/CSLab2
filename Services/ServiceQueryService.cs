using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ServiceQueryService
    {
        private readonly AppDbContext _context = new AppDbContext();

        public ServiceQueryService()
        {
        }

        public void GetAvailableServices()
        {
            Console.WriteLine("--- 1. WHERE: Доступні послуги ---");
            var services = _context.Services.Where(s => s.Status == "Доступна").ToList();
            Console.WriteLine($"Доступних послуг: {services.Count}");
            foreach (var service in services)
                Console.WriteLine($"  • {service.Name} - {service.Price} грн");
            Console.WriteLine();
        }

        public void GetMostExpensiveService()
        {
            Console.WriteLine("--- 2. ORDERBY: Найдорожча послуга ---");
            var service = _context.Services.OrderByDescending(s => s.Price).FirstOrDefault();
            if (service != null)
                Console.WriteLine($"  {service.Name} - {service.Price} грн ({service.Description})");
            Console.WriteLine();
        }

        public void GetServicesStatistics()
        {
            Console.WriteLine("--- 3. AGGREGATE: Статистика цін ---");
            Console.WriteLine($"  Середня ціна: {_context.Services.Average(s => s.Price):F2} грн");
            Console.WriteLine($"  Мінімальна: {_context.Services.Min(s => s.Price)} грн");
            Console.WriteLine($"  Максимальна: {_context.Services.Max(s => s.Price)} грн");
            Console.WriteLine();
        }

        public void GetServicesSortedByPrice()
        {
            Console.WriteLine("--- 4. ORDERBY: Послуги за ціною ---");
            var services = _context.Services.OrderBy(s => s.Price).ToList();
            foreach (var service in services)
                Console.WriteLine($"  {service.Price,6} грн - {service.Name}");
            Console.WriteLine();
        }
    }
}
