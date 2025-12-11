using NLog;
using System.Linq;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using FinalProject.Model;
using System.ComponentModel.DataAnnotations;
string path = Directory.GetCurrentDirectory() + "//nlog.config";

// create instance of Logger
var logger = LogManager.Setup().LoadConfigurationFromFile(path).GetCurrentClassLogger();

Console.Clear();
logger.Info("Program started");

do
{
    // gather user input
    Console.WriteLine("1) Display products");
    Console.WriteLine("2) Add product");
    Console.WriteLine("3) Edit product");
    string? choice = Console.ReadLine();

    logger.Info("Option {choice} selected", choice);

    if (choice == "1")
    {
        //display all products
        var configuration = new ConfigurationBuilder()
                .AddJsonFile($"appsettings.json");

        var config = configuration.Build();

        // gather user input
        Console.WriteLine("1) Show products");
        Console.WriteLine("2) Find individual product");
        string? localChoice = Console.ReadLine();

        logger.Info("Option {localChoice} selected", localChoice);

        // Mass display products
        if(localChoice == "1")
        {
            // gather user input
            Console.WriteLine("1) All products");
            Console.WriteLine("2) Active products");
            Console.WriteLine("3) Discontinued products");
            localChoice = Console.ReadLine();

            logger.Info("Option {localChoice} selected", localChoice);

            if (localChoice == "1")
            {
                // Create database and an active + discontinued product queries
                var db = new DataContext();
                var active = db.Products.Where(p => p.Discontinued == false);
                var discontinued = db.Products.Where(p => p.Discontinued);

                // Display both queries separated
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
            else if (localChoice == "2")
            {

                // Create database and an active product query
                var db = new DataContext();
                var active = db.Products.Where(p => p.Discontinued == false);

                // Display active products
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
            else if (localChoice == "3")
            {
                // Create database and a discontinued product query
                var db = new DataContext();
                var discontinued = db.Products.Where(p => p.Discontinued);

                // Display disconinued products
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
       
        // Find individual product
        else if (localChoice == "2")
        {

            // Gather user input
            Console.WriteLine("Enter product (name or ID): ");
            string? input = Console.ReadLine();

            logger.Info("Product {input} selected for display", input);

            // Check if name or ID
            if (int.TryParse(input, out int numEntry))
            {
                // Create database and search for product ID
                var db = new DataContext();
                var productQuery = db.Products.Where(p => p.ProductId == numEntry);

                // Display all details of the product
                Console.WriteLine(productQuery.Count() + " product(s) returned");
                foreach (var item in productQuery)
                {
                    Console.WriteLine("ProductID: " + item.ProductId + "\nProduct: " + item.ProductName + "\nSupplier ID: " + item.SupplierId + "\nCategory ID: " + item.CategoryId + "\nQuantity Per Unit: " + item.QuantityPerUnit + "\nUnit Price: " + item.UnitPrice + "\nUnits In Stock: " + item.UnitsInStock + "\nUnits On Order: " + item.UnitsOnOrder + "\nReorder Level: " + item.ReorderLevel + "\nDiscontinued: " + item.Discontinued);
                }
            }
            else
            {
                // Create database and search for product name
                var db = new DataContext();
                var productQuery = db.Products.Where(p => p.ProductName == input);

                // Display all details of the product
                Console.WriteLine(productQuery.Count() + " product(s) returned");
                foreach (var item in productQuery)
                {
                    Console.WriteLine("ProductID: " + item.ProductId + "\nProduct: " + item.ProductName + "\nSupplier ID: " + item.SupplierId + "\nCategory ID: " + item.CategoryId  + "\nQuantity Per Unit: " + item.QuantityPerUnit + "\nUnit Price: " + item.UnitPrice + "\nUnits In Stock: " + item.UnitsInStock + "\nUnits On Order: " + item.UnitsOnOrder + "\nReorder Level: " + item.ReorderLevel + "\nDiscontinued: " + item.Discontinued);
                }
            }
        }

        
    }

    else if (choice == "2")
    {
        // add product to database
        var db = new DataContext();

        // Create product
        Product product = new();

        // Gather product name
        Console.WriteLine("Enter Product Name:");
        product.ProductName = Console.ReadLine()!;

        // Gather product category name
        Console.WriteLine("Enter the category the product falls under: ");
        string? input = Console.ReadLine();
        // Find matching category
        product.Category = db.Categories.First(s => s.CategoryName == input);
        product.CategoryId = product.Category.CategoryId;

        // Gather product supplier company name
        Console.WriteLine("Enter the Supplier of the product: ");
        input = Console.ReadLine();
        // Find matching supplier
        product.Supplier = db.Suppliers.First(s => s.CompanyName == input);
        product.SupplierId = product.Supplier.SupplierId;

        // Gather product unit price
        Console.WriteLine("Enter the price of the product (decimal): ");
        input = Console.ReadLine();
        if (Decimal.TryParse(input, out decimal decInput))
        {
            product.UnitPrice = decInput;
        }
        else
        {
            decimal price = 0.00M;
            product.UnitPrice = price;
        }

        // Check if product is discontinued
        Console.WriteLine("Is this product discontinued? (Y/N)");
        string? response = Console.ReadLine();
        if(response.ToUpper() == "Y")
        {
            product.Discontinued = true;
        }
        else
        {
            product.Discontinued = false;
        }

        // Gather quantity per unit
        Console.WriteLine("Enter Quantity Per Unit: ");
        product.QuantityPerUnit = Console.ReadLine();

        // Gather units in stock
        Console.WriteLine("Enter units in stock: ");
        input = Console.ReadLine();
        if (short.TryParse(input, out short numInput))
        {
            product.UnitsInStock = numInput;
        }
        else
        {
            product.UnitsInStock = (short)0;
        }

        // Gather units on order
        Console.WriteLine("Enter units on order: ");
        input = Console.ReadLine();
        if (short.TryParse(input, out numInput))
        {
            product.UnitsOnOrder = numInput;
        }
        else
        {
            product.UnitsOnOrder = (short)0;
        }

        // Gather reorder level
        Console.WriteLine("Enter the reorder level: ");
        input = Console.ReadLine();
        if (short.TryParse(input, out numInput))
        {
            product.ReorderLevel = numInput;
        }
        else
        {
            product.ReorderLevel = (short)0;
        }

        // Add product to database
        db.AddProduct(product);
        logger.Info("{product.ProductName} ({product.ProductId}) successfully added to database", product.ProductName, product.ProductId);
    }

    else if (choice == "3")
    {
        // edit product
        Console.WriteLine("Enter the ID of the product you'd like to edit: ");
        string? input = Console.ReadLine();

        logger.Info("Product {input} selected for editing", input);

        // check if user input is a valid number
        if(int.TryParse(input, out int numInput))
        {
            // create database and find product with matching id
            var db = new DataContext();
            var productToEdit = db.Products.First(p => p.ProductId == numInput);

            // user walks through every step of the adding process with the option to skip fields if desired
            Console.WriteLine("Enter Product Name (enter to skip):");
            input = Console.ReadLine();
            if (!String.IsNullOrEmpty(input))
            {
                productToEdit.ProductName = input;
            }
            else
            {
                logger.Info("User skipped over field");
            }
           
            Console.WriteLine("Enter the category the product falls under (enter to skip): ");
            input = Console.ReadLine();
            if (!String.IsNullOrEmpty(input))
            {
                productToEdit.Category = db.Categories.First(s => s.CategoryName == input);
                productToEdit.CategoryId = productToEdit.Category.CategoryId;
            }
            else
            {
                logger.Info("User skipped over field");
            }

            Console.WriteLine("Enter the Supplier of the product (enter to skip): ");
            input = Console.ReadLine();
            if (!String.IsNullOrEmpty(input))
            {
                productToEdit.Supplier = db.Suppliers.First(s => s.CompanyName == input);
                productToEdit.SupplierId = productToEdit.Supplier.SupplierId;
            }
            else
            {
                logger.Info("User skipped over field");
            }

            Console.WriteLine("Enter the price of the product (decimal)(enter to skip): ");
            input = Console.ReadLine();
            if (!String.IsNullOrEmpty(input))
            {
                if (Decimal.TryParse(input, out decimal decInput))
                {
                    productToEdit.UnitPrice = decInput;
                }
                else
                {
                    decimal price = 0.00M;
                    productToEdit.UnitPrice = price;
                }
            }
            else
            {
                logger.Info("User skipped over field");
            }

            Console.WriteLine("Is this product discontinued? (Y/N)(enter to skip)");
            string? response = Console.ReadLine();
            if (!String.IsNullOrEmpty(response))
            {
                if(response.ToUpper() == "Y")
                {
                    productToEdit.Discontinued = true;
                }
                else
                {
                    productToEdit.Discontinued = false;
                }
            }
            else
            {
                logger.Info("User skipped over field");
            }

            Console.WriteLine("Enter Quantity Per Unit (enter to skip): ");
            input = Console.ReadLine();
            if (!String.IsNullOrEmpty(input))
            {
                productToEdit.QuantityPerUnit = input;
            }
            else
            {
                logger.Info("User skipped over field");
            }

            Console.WriteLine("Enter units in stock (enter to skip): ");
            input = Console.ReadLine();
            if (!String.IsNullOrEmpty(input))
            {
                if (short.TryParse(input, out short shortInput))
                {
                    productToEdit.UnitsInStock = shortInput;
                }
                else
                {
                    productToEdit.UnitsInStock = (short)0;
                }
            }
            else
            {
                logger.Info("User skipped over field");
            }
            

            Console.WriteLine("Enter units on order (enter to skip): ");
            input = Console.ReadLine();
            if (!String.IsNullOrEmpty(input))
            {
                if (short.TryParse(input, out short shortInput))
                {
                    productToEdit.UnitsOnOrder = shortInput;
                }
                else
                {
                    productToEdit.UnitsOnOrder = (short)0;
                }
            }
            else
            {
                logger.Info("User skipped over field");
            }
            

            Console.WriteLine("Enter the reorder level (enter to skip): ");
            input = Console.ReadLine();
            if (!String.IsNullOrEmpty(input))
            {
                if (short.TryParse(input, out short shortInput))
                {
                    productToEdit.ReorderLevel = shortInput;
                }
                else
                {
                    productToEdit.ReorderLevel = (short)0;
                }
            }
            else
            {
                logger.Info("User skipped over field");
            }
            
            // save edits
            db.SaveChanges();
            logger.Info("Product {productToEdit.ProductName} ({productToEdit.ProductId}) successfully edited in database", productToEdit.ProductName, productToEdit.ProductId);
        }
    }

    else if (String.IsNullOrEmpty(choice))
    {
        break;
    }
}
while(true);

logger.Info("Program ended");