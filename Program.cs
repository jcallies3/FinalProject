using NLog;
using System.Linq;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using FinalProject.Model;
using System.ComponentModel.DataAnnotations;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

logger.Info("Program started");

do
{
    Console.WriteLine("1) Display products");
    Console.WriteLine("2) Add product");
    Console.WriteLine("3) Edit product");
    string? choice = Console.ReadLine();

    if (choice == "1")
    {
        //TODO: display all products
        // display categories
        var configuration = new ConfigurationBuilder()
                .AddJsonFile($"appsettings.json");

        var config = configuration.Build();

        Console.WriteLine("1) Show products");
        Console.WriteLine("2) Find individual product");
        choice = Console.ReadLine();

        if(choice == "1")
        {
            Console.WriteLine("1) All products");
            Console.WriteLine("2) Active products");
            Console.WriteLine("3) Discontinued products");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                var db = new DataContext();
                var active = db.Products.Where(p => p.Discontinued == false);
                var discontinued = db.Products.Where(p => p.Discontinued);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{active.Count() + discontinued.Count()} records returned");
                Console.WriteLine("-- Active products --");
                Console.ForegroundColor = ConsoleColor.Magenta;
                int count = 1;
                foreach (var item in active)
                {
                    Console.WriteLine($"{count}: {item.ProductName} ({item.ProductId})");
                    count++;
                }
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("-- Discontinued products --");
                Console.ForegroundColor = ConsoleColor.Magenta;
                count = 1;
                foreach (var item in discontinued)
                {
                    Console.WriteLine($"{count}: {item.ProductName} ({item.ProductId})");
                    count++;
                }
                Console.ForegroundColor = ConsoleColor.White;
            }
            else if (choice == "2")
            {
                var db = new DataContext();
                var active = db.Products.Where(p => p.Discontinued == false);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{active.Count()} records returned");
                Console.ForegroundColor = ConsoleColor.Magenta;
                int count = 1;
                foreach (var item in active)
                {
                    Console.WriteLine($"{count}: {item.ProductName} ({item.ProductId})");
                    count++;
                }
                Console.ForegroundColor = ConsoleColor.White;
            }
            else if (choice == "3")
            {
                var db = new DataContext();
                var discontinued = db.Products.Where(p => p.Discontinued);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{discontinued.Count()} records returned");
                Console.ForegroundColor = ConsoleColor.Magenta;
                int count = 1;
                foreach (var item in discontinued)
                {
                    Console.WriteLine($"{count}: {item.ProductName} ({item.ProductId})");
                    count++;
                }
                Console.ForegroundColor = ConsoleColor.White;
            }
        }
       
        else if (choice == "2")
        {
            //TODO: Find individual product
        }

        
    }

    if (choice == "2")
    {
        //TODO: add product

    }

    if (choice == "3")
    {
        //TODO: edit product
    }

    else if (String.IsNullOrEmpty(choice))
    {
        break;
    }
}
while(true);

logger.Info("Program ended");