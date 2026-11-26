using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace CityDatabaseApp
{
    // Власне виключення для обробки некоректних даних
    public class InvalidCityDataException : Exception
    {
        public InvalidCityDataException(string message) : base(message) { }
    }

    // Клас "Місто" (містить не менше 5 полів)
    public class City : IComparable
    {
        private string name;          // 1. Назва міста
        private string country;       // 2. Країна
        private double territory;     // 3. Територія (км²)
        private long population;      // 4. Кількість населення
        private int foundationYear;   // 5. Рік заснування

        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new InvalidCityDataException("Назва міста не може бути порожньою.");
                name = value.Trim();
            }
        }

        public string Country
        {
            get => country;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new InvalidCityDataException("Країна не може бути порожньою.");
                country = value.Trim();
            }
        }

        public double Territory
        {
            get => territory;
            set
            {
                if (value <= 0)
                    throw new InvalidCityDataException("Територія повинна бути більшою за нуль.");
                territory = value;
            }
        }

        public long Population
        {
            get => population;
            set
            {
                if (value < 0)
                    throw new InvalidCityDataException("Кількість населення не може бути від'ємною.");
                population = value;
            }
        }

        public int FoundationYear
        {
            get => foundationYear;
            set
            {
                if (value > DateTime.Now.Year)
                    throw new InvalidCityDataException("Рік заснування не може бути в майбутньому.");
                foundationYear = value;
            }
        }

        public City()
        {
            Name = "Невідомо";
            Country = "Україна";
            Territory = 10.0;
            Population = 1000;
            FoundationYear = 2000;
        }

        public City(string name, string country, double territory, long population, int foundationYear)
        {
            Name = name;
            Country = country;
            Territory = territory;
            Population = population;
            FoundationYear = foundationYear;
        }

        // А) Реалізація IComparable для порівняння міст ЗА ТЕРИТОРІЄЮ
        public int CompareTo(object obj)
        {
            if (obj is City otherCity)
            {
                return this.territory.CompareTo(otherCity.territory);
            }
            throw new ArgumentException("Порівнюваний об'єкт не є містом.");
        }

        // Б1) Допоміжний клас для сортування ЗА ТЕРИТОРІЄЮ (через IComparer<City>)
        public class SortByTerritory : IComparer<City>
        {
            public int Compare(City c1, City c2)
            {
                if (c1 == null || c2 == null) return 0;
                return c1.Territory.CompareTo(c2.Territory);
            }
        }

        // Б2) Допоміжний клас для сортування ЗА КІЛЬКІСТЮ НАСЕЛЕННЯ (через IComparer<City>)
        public class SortByPopulation : IComparer<City>
        {
            public int Compare(City c1, City c2)
            {
                if (c1 == null || c2 == null) return 0;
                return c1.Population.CompareTo(c2.Population);
            }
        }

        public void Passport()
        {
            Console.WriteLine($"Місто: {Name,-15} | Країна: {Country,-12} | Територія: {Territory,8:F1} км² | Населення: {Population,10} | Заснування: {FoundationYear}");
        }

        public override string ToString()
        {
            return $"{Name};{Country};{Territory};{Population};{FoundationYear}";
        }

        public static City FromString(string line)
        {
            string[] parts = line.Split(';');
            if (parts.Length != 5) throw new FormatException("Невірний формат рядка файлу.");
            return new City(
                parts[0],
                parts[1],
                double.Parse(parts[2]),
                long.Parse(parts[3]),
                int.Parse(parts[4])
            );
        }
    }

    // В) Контейнерний клас, що реалізує IEnumerable (з ітератором yield return)
    public class CityCollection : IEnumerable
    {
        private List<City> cities;
        private string filePath;

        public CityCollection(string filePath)
        {
            this.filePath = filePath;
            cities = new List<City>();
            LoadFromFile();

            // Якщо файл порожній або відсутній, створюємо 10+ записів згідно з вимогами
            if (cities.Count == 0)
            {
                CreateDefaultCities();
                SaveToFile();
            }
        }

        private void CreateDefaultCities()
        {
            cities.Add(new City("Київ", "Україна", 839.0, 2950000, 482));
            cities.Add(new City("Львів", "Україна", 182.0, 717000, 1256));
            cities.Add(new City("Харків", "Україна", 350.0, 1421000, 1654));
            cities.Add(new City("Токіо", "Японія", 2194.0, 13960000, 1457));
            cities.Add(new City("Париж", "Франція", 105.4, 2148000, 300));
            cities.Add(new City("Берлін", "Німеччина", 891.1, 3850000, 1237));
            cities.Add(new City("Рим", "Італія", 1285.0, 2750000, -753));
            cities.Add(new City("Варшава", "Польща", 517.2, 1860000, 1300));
            cities.Add(new City("Прага", "Чехія", 496.0, 1335000, 870));
            cities.Add(new City("Відень", "Австрія", 414.6, 1982000, 881));
        }

        public void LoadFromFile()
        {
            if (!File.Exists(filePath)) return;
            cities.Clear();
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    try { cities.Add(City.FromString(line)); } catch { }
                }
            }
        }

        public void SaveToFile()
        {
            var lines = cities.Select(c => c.ToString()).ToList();
            File.WriteAllLines(filePath, lines, Encoding.UTF8);
        }

        public void AddCity(City city)
        {
            cities.Add(city);
            SaveToFile();
        }

        // Реалізація інтерфейсу IEnumerable за допомогою ітератора yield return (впорядковано за кількістю населення)
        public IEnumerator GetEnumerator()
        {
            var sortedList = cities.OrderBy(c => c.Population).ToList();
            foreach (var city in sortedList)
            {
                yield return city;
            }
        }

        // Метод сортування за допомогою IComparable (за територією)
        public void SortByIComparable()
        {
            cities.Sort();
            SaveToFile();
        }

        // Метод сортування за допомогою IComparer (за територією)
        public void SortByTerritoryComparer()
        {
            cities.Sort(new City.SortByTerritory());
            SaveToFile();
        }

        // Метод сортування за допомогою IComparer (за кількістю населення)
        public void SortByPopulationComparer()
        {
            cities.Sort(new City.SortByPopulation());
            SaveToFile();
        }

        public List<City> GetAll() => cities;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            string dbFile = "cities_db.txt";
            CityCollection cityCollection = new CityCollection(dbFile);

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== БАЗА ДАНИХ: МІСТА (ЛАБОРАТОРНА №7, ВАРІАНТ 8) ===");
                Console.WriteLine("[1] - Вивести всі міста з файлу");
                Console.WriteLine("[2] - Сортувати за допомогою IComparable (за територією)");
                Console.WriteLine("[3] - Сортувати за допомогою IComparer (за кількістю населення)");
                Console.WriteLine("[4] - Вивести список через IEnumerable, впорядкований за населенням (пункт В)");
                Console.WriteLine("[5] - Додати нове місто (з обробкою виключень)");
                Console.WriteLine("[Enter] - Вихід");
                Console.Write("\nОберіть дію: ");

                var keyInfo = Console.ReadKey(true);
                Console.WriteLine();

                if (keyInfo.Key == ConsoleKey.Enter) break;

                try
                {
                    switch (keyInfo.KeyChar)
                    {
                        case '1':
                            Console.WriteLine("\n--- Список міст у базі ---");
                            foreach (City c in cityCollection.GetAll()) c.Passport();
                            break;

                        case '2':
                            cityCollection.SortByIComparable();
                            Console.WriteLine("\n--- Відсортовано за територією (IComparable) ---");
                            foreach (City c in cityCollection.GetAll()) c.Passport();
                            break;

                        case '3':
                            cityCollection.SortByPopulationComparer();
                            Console.WriteLine("\n--- Відсортовано за кількістю населення (IComparer) ---");
                            foreach (City c in cityCollection.GetAll()) c.Passport();
                            break;

                        case '4':
                            Console.WriteLine("\n--- Виведення через IEnumerable (впорядковано за населенням) ---");
                            foreach (City c in cityCollection)
                            {
                                c.Passport();
                            }
                            break;

                        case '5':
                            Console.Write("Введіть назву міста: ");
                            string name = Console.ReadLine();

                            Console.Write("Введіть країну: ");
                            string country = Console.ReadLine();

                            Console.Write("Введіть територію (км²): ");
                            if (!double.TryParse(Console.ReadLine(), out double terr))
                                throw new InvalidCityDataException("Некоректний формат території.");

                            Console.Write("Введіть кількість населення: ");
                            if (!long.TryParse(Console.ReadLine(), out long pop))
                                throw new InvalidCityDataException("Некоректний формат населення.");

                            Console.Write("Введіть рік заснування: ");
                            if (!int.TryParse(Console.ReadLine(), out int year))
                                throw new InvalidCityDataException("Некоректний формат року.");

                            City newCity = new City(name, country, terr, pop, year);
                            cityCollection.AddCity(newCity);
                            Console.WriteLine("\nМісто успішно додано та збережено у файл!");
                            break;

                        default:
                            Console.WriteLine("Невідома команда.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[ПОМИЛКА]: {ex.Message}");
                }

                Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                Console.ReadKey();
            }
        }
    }
}