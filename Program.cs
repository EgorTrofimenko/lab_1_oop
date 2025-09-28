using System;
using System.Collections.Generic;
using System.Linq;

namespace VendingMachine
{
    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Code { get; set; }

        public Product(string code, string name, decimal price, int quantity)
        {
            Code = code;
            Name = name;
            Price = price;
            Quantity = quantity;
        }
    }

    public class Coin
    {
        public decimal Value { get; set; }
        public int Count { get; set; }

        public Coin(decimal value, int count)
        {
            Value = value;
            Count = count;
        }
    }

    public class VendingMachine
    {
        private List<Product> products;
        private List<Coin> coins;
        private decimal currentBalance;
        private bool isAdminMode;
        private string adminPassword = "admin";

        public VendingMachine()
        {
            products = new List<Product>();
            coins = new List<Coin>();
            currentBalance = 0;
            isAdminMode = false;
            
            InitializeProducts();
            InitializeCoins();
        }

        private void InitializeProducts()
        {
            products.Add(new Product("A1", "Добрый Кола", 50, 10));
            products.Add(new Product("A2", "Чипсы Русская Картошка", 35, 15));
            products.Add(new Product("A3", "Шоколад Алёнка", 45, 8));
            products.Add(new Product("B1", "Вода Святой Источник", 25, 20));
            products.Add(new Product("B2", "Печенье Юбилейное", 30, 12));
        }

        private void InitializeCoins()
        {
            coins.Add(new Coin(10, 20));
            coins.Add(new Coin(5, 30));
            coins.Add(new Coin(2, 50));
            coins.Add(new Coin(1, 100));
        }

        public void Run()
        {
            Console.WriteLine("Добро пожаловать в вендинговый автомат!");
            
            while (true)
            {
                if (isAdminMode)
                {
                    ShowAdminMenu();
                }
                else
                {
                    ShowUserMenu();
                }
            }
        }

        private void ShowUserMenu()
        {
            Console.WriteLine("\n=== МЕНЮ ПОЛЬЗОВАТЕЛЯ ===");
            Console.WriteLine($"Текущий баланс: {currentBalance} руб.");
            Console.WriteLine("1. Просмотреть товары");
            Console.WriteLine("2. Вставить монету");
            Console.WriteLine("3. Выбрать товар");
            Console.WriteLine("4. Вернуть деньги");
            Console.WriteLine("5. Администраторский режим");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");

            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    DisplayProducts();
                    break;
                case "2":
                    InsertCoin();
                    break;
                case "3":
                    SelectProduct();
                    break;
                case "4":
                    ReturnMoney();
                    break;
                case "5":
                    EnterAdminMode();
                    break;
                case "0":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }

        private void ShowAdminMenu()
        {
            Console.WriteLine("\n=== АДМИНИСТРАТОРСКИЙ РЕЖИМ ===");
            Console.WriteLine("1. Просмотреть товары");
            Console.WriteLine("2. Пополнить ассортимент");
            Console.WriteLine("3. Добавить новый товар");
            Console.WriteLine("4. Просмотреть монеты");
            Console.WriteLine("5. Собрать деньги");
            Console.WriteLine("6. Пополнить монеты");
            Console.WriteLine("7. Выйти из админ-режима");
            Console.Write("Выберите действие: ");

            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    DisplayProducts();
                    break;
                case "2":
                    RestockProduct();
                    break;
                case "3":
                    AddNewProduct();
                    break;
                case "4":
                    DisplayCoins();
                    break;
                case "5":
                    CollectMoney();
                    break;
                case "6":
                    RestockCoins();
                    break;
                case "7":
                    isAdminMode = false;
                    Console.WriteLine("Выход из админ-режима.");
                    break;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
        private void DisplayProducts()
        {
            Console.WriteLine("\n=== ДОСТУПНЫЕ ТОВАРЫ ===");
            Console.WriteLine("Код\tНазвание\tЦена\tКоличество");
            Console.WriteLine(new string('-', 40));
            
            foreach (var product in products)
            {
                Console.WriteLine($"{product.Code}\t{product.Name}\t\t{product.Price} руб.\t{product.Quantity}");
            }
        }

        private void InsertCoin()
        {
            Console.WriteLine("\nДоступные номиналы монет:");
            foreach (var coin in coins)
            {
                Console.WriteLine($"{coin.Value} руб.");
            }

            Console.Write("Введите номинал монеты: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal coinValue))
            {
                var coin = coins.FirstOrDefault(c => c.Value == coinValue);
                if (coin != null)
                {
                    currentBalance += coinValue;
                    coin.Count++;
                    Console.WriteLine($"Монета {coinValue} руб. принята. Текущий баланс: {currentBalance} руб.");
                }
                else
                {
                    Console.WriteLine("Монета не принята. Проверьте номинал или доступность.");
                }
            }
            else
            {
                Console.WriteLine("Неверный формат номинала!");
            }
        }

        private void SelectProduct()
        {
            DisplayProducts();
            Console.Write("Введите код товара: ");
            var code = Console.ReadLine().ToUpper();

            var product = products.FirstOrDefault(p => p.Code == code);
            if (product == null)
            {
                Console.WriteLine("Товар не найден!");
                return;
            }

            if (product.Quantity <= 0)
            {
                Console.WriteLine("Товар закончился!");
                return;
            }

            if (currentBalance >= product.Price)
            {
                product.Quantity--;
                decimal change = currentBalance - product.Price;
                currentBalance = 0;

                Console.WriteLine($"Вы купили: {product.Name}");
                Console.WriteLine($"Сдача: {change} руб.");

                if (change > 0)
                {
                    GiveChange(change);
                }
            }
            else
            {
                Console.WriteLine($"Недостаточно средств! Нужно: {product.Price} руб., у вас: {currentBalance} руб.");
            }
        }

        private void GiveChange(decimal change)
        {
            Console.Write("Выдача сдачи: ");
            decimal remainingChange = change;

            foreach (var coin in coins.OrderByDescending(c => c.Value))
            {
                while (remainingChange >= coin.Value && coin.Count > 0)
                {
                    remainingChange -= coin.Value;
                    coin.Count--;
                    Console.Write($"{coin.Value} руб. ");
                }
            }

            if (remainingChange > 0)
            {
                Console.WriteLine($"\nВнимание: невозможно выдать полную сдачу! Остаток: {remainingChange} руб.");
            }
            else
            {
                Console.WriteLine();
            }
        }

        private void ReturnMoney()
        {
            if (currentBalance > 0)
            {
                Console.WriteLine($"Возвращено: {currentBalance} руб.");
                GiveChange(currentBalance);
                currentBalance = 0;
            }
            else
            {
                Console.WriteLine("Нет денег для возврата.");
            }
        }

        private void EnterAdminMode()
        {
            Console.Write("Введите пароль администратора: ");
            var password = Console.ReadLine();

            if (password == adminPassword)
            {
                isAdminMode = true;
                Console.WriteLine("Режим администратора активирован.");
            }
            else
            {
                Console.WriteLine("Неверный пароль!");
            }
        }

        private void RestockProduct()
        {
            DisplayProducts();
            Console.Write("Введите код товара для пополнения: ");
            var code = Console.ReadLine().ToUpper();

            var product = products.FirstOrDefault(p => p.Code == code);
            if (product == null)
            {
                Console.WriteLine("Товар не найден!");
                return;
            }

            Console.Write($"Введите количество для добавления к '{product.Name}': ");
            if (int.TryParse(Console.ReadLine(), out int quantity) && quantity > 0)
            {
                product.Quantity += quantity;
                Console.WriteLine($"Товар пополнен. Новое количество: {product.Quantity}");
            }
            else
            {
                Console.WriteLine("Неверное количество!");
            }
        }

        private void AddNewProduct()
        {
            Console.Write("Введите код нового товара: ");
            var code = Console.ReadLine().ToUpper();

            if (products.Any(p => p.Code == code))
            {
                Console.WriteLine("Товар с таким кодом уже существует!");
                return;
            }

            Console.Write("Введите название товара: ");
            var name = Console.ReadLine();

            Console.Write("Введите цену товара: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price <= 0)
            {
                Console.WriteLine("Неверная цена!");
                return;
            }

            Console.Write("Введите количество товара: ");
            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity < 0)
            {
                Console.WriteLine("Неверное количество!");
                return;
            }

            products.Add(new Product(code, name, price, quantity));
            Console.WriteLine("Новый товар добавлен!");
        }

        private void DisplayCoins()
        {
            Console.WriteLine("\n=== ИНФОРМАЦИЯ О МОНЕТАХ ===");
            decimal totalMoney = 0;
            
            foreach (var coin in coins.OrderByDescending(c => c.Value))
            {
                decimal coinTotal = coin.Value * coin.Count;
                totalMoney += coinTotal;
                Console.WriteLine($"{coin.Value} руб.: {coin.Count} шт. (всего: {coinTotal} руб.)");
            }
            
            Console.WriteLine($"Общая сумма в автомате: {totalMoney} руб.");
        }

        private void CollectMoney()
        {
            decimal totalCollected = 0;
            
            foreach (var coin in coins)
            {
                decimal coinTotal = coin.Value * coin.Count;
                totalCollected += coinTotal;
                coin.Count = 0;
            }

            Console.WriteLine($"Собрано денег: {totalCollected} руб.");
            Console.WriteLine("Все монеты обнулены. Не забудьте пополнить монеты для сдачи!");
        }

        private void RestockCoins()
        {
            DisplayCoins();
            Console.Write("Введите номинал монеты для пополнения: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal coinValue))
            {
                var coin = coins.FirstOrDefault(c => c.Value == coinValue);
                if (coin != null)
                {
                    Console.Write($"Введите количество монет номиналом {coinValue} руб.: ");
                    if (int.TryParse(Console.ReadLine(), out int count) && count > 0)
                    {
                        coin.Count += count;
                        Console.WriteLine($"Монеты пополнены. Новое количество: {coin.Count}");
                    }
                    else
                    {
                        Console.WriteLine("Неверное количество!");
                    }
                }
                else
                {
                    Console.WriteLine("Монета с таким номиналом не найдена!");
                }
            }
            else
            {
                Console.WriteLine("Неверный формат номинала!");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            VendingMachine vendingMachine = new VendingMachine();
            vendingMachine.Run();
        }
    }
}
