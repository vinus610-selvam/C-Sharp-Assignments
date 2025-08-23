using System;

using System.Collections.Generic;

using System.IO;

namespace StocksManagement

{

    class Stock

    {

        public string Symbol { get; set; }

        public string CompanyName { get; set; }

        public int Quantity { get; set; }

        public double PricePerShare { get; set; }

        public Stock() { }

        public Stock(string symbol, string companyName, int quantity, double pricePerShare)

        {

            Symbol = symbol;

            CompanyName = companyName;

            Quantity = quantity;

            PricePerShare = pricePerShare;

        }

        public double CalculateValue()

        {

            return Quantity * PricePerShare;

        }

        public override string ToString()

        {

            return $"Symbol: {Symbol} | Name: {CompanyName} | Quantity: {Quantity} | PPS: {PricePerShare} | Total Value: {CalculateValue()}";

        }

    }

    internal class Program

    {

        List<Stock> stocks = new List<Stock>();

        const string filePath = @"../../../stocks.csv";

        void LoadStocksFromFile()

        {

            if (!File.Exists(filePath)) return;

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)

            {

                string[] parts = line.Split(',');

                if (parts.Length == 4)

                {

                    string symbol = parts[0];

                    string companyName = parts[1];

                    int quantity = int.Parse(parts[2]);

                    double pricePerShare = double.Parse(parts[3]);

                    stocks.Add(new Stock(symbol, companyName, quantity, pricePerShare));

                }

            }

        }

        void SaveStocksToFile()

        {

            using (StreamWriter writer = new StreamWriter(filePath, false))

            {

                foreach (Stock stock in stocks)

                {

                    writer.WriteLine($"{stock.Symbol},{stock.CompanyName},{stock.Quantity},{stock.PricePerShare}");

                }

            }

        }

        void AddNewStock()

        {

            Console.Write("Enter symbol: ");

            string symbol = Console.ReadLine();

            Console.Write("Enter company name: ");

            string companyName = Console.ReadLine();

            Console.Write("Enter quantity: ");

            int quantity = int.Parse(Console.ReadLine());

            Console.Write("Enter price per share: ");

            double pricePerShare = double.Parse(Console.ReadLine());

            stocks.Add(new Stock(symbol, companyName, quantity, pricePerShare));

            SaveStocksToFile();

            Console.WriteLine($"\n{companyName} Stock added successfully!");

        }

        void ViewAllStocks()

        {

            Console.WriteLine("\n----------Owned Stocks----------\n");

            if (stocks.Count == 0)

            {

                Console.WriteLine("No stocks found.");

                Console.WriteLine("-------------------------");

                return;

            }

            foreach (Stock stock in stocks)

            {

                Console.WriteLine(stock);

                Console.WriteLine("-------------------------");

            }

        }

        void UpdateStock()

        {

            Console.Write("\nEnter symbol to edit: ");

            string symbol = Console.ReadLine();

            Stock stock = stocks.Find(s => s.Symbol.Equals(symbol, StringComparison.OrdinalIgnoreCase));

            if (stock == null)

            {

                Console.WriteLine("Stock not found!");

                return;

            }

            Console.Write("Enter new quantity (leave blank to keep current): ");

            string qtyInput = Console.ReadLine();

            if (!string.IsNullOrEmpty(qtyInput))

                stock.Quantity = int.Parse(qtyInput);

            Console.Write("Enter new price per share (leave blank to keep current): ");

            string priceInput = Console.ReadLine();

            if (!string.IsNullOrEmpty(priceInput))

                stock.PricePerShare = double.Parse(priceInput);

            SaveStocksToFile();

            Console.WriteLine("Stock updated successfully!");

        }

        void DeleteStock()

        {

            Console.Write("\nEnter symbol to delete: ");

            string symbol = Console.ReadLine();

            Stock stock = stocks.Find(s => s.Symbol.Equals(symbol, StringComparison.OrdinalIgnoreCase));

            if (stock == null)

            {

                Console.WriteLine("Stock not found!");

                return;

            }

            stocks.Remove(stock);

            SaveStocksToFile();

            Console.WriteLine("Stock deleted successfully!");

        }

        void DisplaySummary()

        {

            if (stocks.Count == 0)

            {

                Console.WriteLine("\nNo stocks in portfolio.");

                return;

            }

            double totalInvestment = 0;

            Stock highest = stocks[0];

            Stock lowest = stocks[0];

            foreach (var stock in stocks)

            {

                double value = stock.CalculateValue();

                totalInvestment += value;

                if (value > highest.CalculateValue())

                    highest = stock;

                if (value < lowest.CalculateValue())

                    lowest = stock;

            }

            Console.WriteLine("\n----- Portfolio Summary -----");

            Console.WriteLine($"Total Investment Value: {totalInvestment}");

            Console.WriteLine($"Stock with Highest Value: {highest.Symbol} ({highest.CalculateValue()})");

            Console.WriteLine($"Stock with Lowest Value: {lowest.Symbol} ({lowest.CalculateValue()})");

        }

        void Run()

        {

            LoadStocksFromFile();

            while (true)

            {

                Console.WriteLine("\nStock Management System");

                Console.WriteLine("--------------------------------");

                Console.WriteLine("1. Add New Stock");

                Console.WriteLine("2. View All Stocks");

                Console.WriteLine("3. Update Stock Quantity/Price");

                Console.WriteLine("4. Delete a Stock");

                Console.WriteLine("5. Portfolio Summary Report");

                Console.WriteLine("6. Exit");

                Console.Write("\nChoose your option: ");

                string choice = Console.ReadLine();

                switch (choice)

                {

                    case "1": AddNewStock(); break;

                    case "2": ViewAllStocks(); break;

                    case "3": UpdateStock(); break;

                    case "4": DeleteStock(); break;

                    case "5": DisplaySummary(); break;

                    case "6": Console.WriteLine("Exiting..."); return;

                    default: Console.WriteLine("Invalid choice! Try again."); break;

                }

            }

        }

        static void Main(string[] args)

        {

            Program program = new Program();

            program.Run();

        }

    }

}



















































































