using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class PaymentQueryService
    {
        private readonly AppDbContext _context = new AppDbContext();

        public PaymentQueryService()
        {
        }

        public void GetSuccessfulPayments()
        {
            Console.WriteLine("--- 1. WHERE: Успішні платежі ---");
            var successful = _context.Payments.Where(p => p.TransactionStatus == "Успішно").ToList();
            Console.WriteLine($"Успішних платежів: {successful.Count}");
            foreach (var payment in successful)
                Console.WriteLine($"  • {payment.Amount} {payment.Currency} - {payment.PaymentMethod}");
            Console.WriteLine();
        }

        public void GetPaymentsSummary()
        {
            Console.WriteLine("--- 2. AGGREGATE: Сума платежів ---");
            var total = _context.Payments.Where(p => p.TransactionStatus == "Успішно").Sum(p => p.Amount);
            var avg = _context.Payments.Average(p => p.Amount);
            Console.WriteLine($"  Загальна сума: {total} грн");
            Console.WriteLine($"  Середній платіж: {avg:F2} грн");
            Console.WriteLine();
        }

        public void GetPaymentsByMethod()
        {
            Console.WriteLine("--- 3. GROUPBY: Платежі за методом ---");
            var byMethod = _context.Payments
                .GroupBy(p => p.PaymentMethod)
                .Select(g => new { Method = g.Key, Count = g.Count(), Total = g.Sum(p => p.Amount) })
                .ToList();
            foreach (var group in byMethod)
                Console.WriteLine($"  {group.Method}: {group.Count} платежів, сума {group.Total} грн");
            Console.WriteLine();
        }
    }
}
