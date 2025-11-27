using System;
using System.Collections.Generic;

namespace задание_1
{
    // Класс Турист
    public class Tourist
    {
        public string FullName;
        public int Age;
        public string Country;
        public decimal Budget;

        // Конструктор
        public Tourist(string name, int age, string country, decimal budget)
        {
            FullName = name;
            Age = age;
            Country = country;
            Budget = budget;
        }

        // Метод вывода информации
        public void ShowInfo()
        {
            Console.WriteLine($"Турист: {FullName}, Возраст: {Age}");
            Console.WriteLine($"Направление: {Country}, Бюджет: {Budget} руб.");
            Console.WriteLine("------------------------------");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Tourist> tourists = new List<Tourist>();

            while (true)
            {
                Console.WriteLine("\n--- ТУРАГЕНТСТВО ---");
                Console.WriteLine("1. Добавить туриста");
                Console.WriteLine("2. Показать всех туристов");
                Console.WriteLine("0. Выход");
                Console.Write("Ваш выбор: ");
                string choice = Console.ReadLine();

                if (choice == "0") break;

                if (choice == "1")
                {
                    Console.Write("Введите ФИО: ");
                    string name = Console.ReadLine();
                    Console.Write("Введите возраст: ");
                    int age = int.Parse(Console.ReadLine());
                    Console.Write("Куда летит (страна): ");
                    string country = Console.ReadLine();
                    Console.Write("Бюджет поездки: ");
                    decimal budget = decimal.Parse(Console.ReadLine());

                    Tourist t = new Tourist(name, age, country, budget);
                    tourists.Add(t);
                    Console.WriteLine("Турист добавлен!");
                }
                else if (choice == "2")
                {
                    Console.WriteLine("\nСписок клиентов:");
                    foreach (var t in tourists)
                    {
                        t.ShowInfo();
                    }
                }
            }
        }
    }
}