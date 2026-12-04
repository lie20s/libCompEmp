using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libCompEmp;
namespace CEConsole
{
    public static class ViewUtils
    {
        public static void PrintCompanies(IEnumerable<Company> companies)
        {
            Console.WriteLine("=== Компании ===");
            if (!companies.Any())
            {
                Console.WriteLine("  (Список компаний пуст)");
            }
            else
            {
                foreach (var c in companies)
                    Console.WriteLine($"  [{c.Id}] {c.Name} — сотрудников: {c.Employees.Count}");
            }
            Console.WriteLine();
        }
        public static void PrintEmployees(Company company)
        {
            Console.WriteLine($"=== Сотрудники компании {company.Name} ===");
            if (company.Employees.Count == 0)
                Console.WriteLine("(нет сотрудников)");
            foreach (var e in company.Employees)
                Console.WriteLine($"[{e.Id}] {e.Name}");
            Console.WriteLine();
        }
    }
}
