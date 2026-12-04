using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using libCompEmp;
namespace CEConsole
{
    public class Menu
    {
        private readonly Repository _repo;
        private readonly CEFactory _factory;
        public Menu(Repository repo, CEFactory factory)
        {
            _repo = repo;
            _factory = factory;
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("--- Главное меню ---");
                Console.WriteLine("1. Добавить компанию");
                Console.WriteLine("2. Показать все компании");
                Console.WriteLine("3. Добавить сотрудника");
                Console.WriteLine("4. Показать сотрудников компании");
                Console.WriteLine("5. Удалить компанию");
                Console.WriteLine("6. Удалить сотрудника");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");

                var choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1": AddCompany(); break;
                        case "2": ViewUtils.PrintCompanies(_repo.GetCompanies()); break;
                        case "3": AddEmployee(); break;
                        case "4": ShowEmployees(); break;
                        case "5": RemoveCompany(); break;
                        case "6": RemoveEmployee(); break;
                        case "0": return;
                        default: Console.WriteLine("Неверный выбор."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        private void AddCompany()
        {
            var name = ConsoleInput.ReadNonEmptyString("Название компании: ");
            var c = _repo.AddCompany(name);
            Console.WriteLine(c is null ? "Не удалось создать." : $"Компания создана: [{c.Id}] {c.Name}");
        }

        private void AddEmployee()
        {
            var cid = ConsoleInput.ReadInt("ID компании: ");
            var name = ConsoleInput.ReadNonEmptyString("Имя сотрудника: ");
            var e = _repo.AddEmployee(name, cid);
            Console.WriteLine(e is null ? "Не удалось создать." : $"Сотрудник создан: [{e.Id}] {e.Name}");
        }

        private void ShowEmployees()
        {
            var cid = ConsoleInput.ReadInt("ID компании: ");
            var c = _repo.GetCompany(cid);
            if (c is null) { Console.WriteLine("Компания не найдена."); return; }
            ViewUtils.PrintEmployees(c);
        }

        private void RemoveCompany()
        {
            var cid = ConsoleInput.ReadInt("ID компании: ");
            var c = _repo.GetCompany(cid);
            if (c is null) { Console.WriteLine("Компания не найдена."); return; }
            _repo.RemoveCompany(c);
            Console.WriteLine("Удалено.");
        }

        private void RemoveEmployee()
        {
            var cid = ConsoleInput.ReadInt("ID компании: ");
            var eid = ConsoleInput.ReadInt("ID сотрудника: ");
            // Затем ищем сотрудника внутри этой компании по его ID
            var c = _repo.GetCompany(cid);
            if (c is null) { Console.WriteLine("Компания не найдена."); return; }
            // Затем ищем сотрудника внутри этой компании по его ID
            var e = _repo.GetEmployee(eid, cid);
            if (e is null) { Console.WriteLine("Сотрудник не найден."); return; }
            _repo.RemoveEmployee(e, c);
            Console.WriteLine("Удалено.");
        }
    }
}
