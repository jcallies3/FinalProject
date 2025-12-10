using NLog;
using System.Linq;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using NorthwindConsole.Model;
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

    }

    if (choice == "2")
    {
        //TODO: add product

    }

    if (choice == "3")
    {
        //TODO: edit product
    }

}
while(true);

logger.Info("Program ended");