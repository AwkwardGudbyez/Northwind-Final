﻿using NLog;
using Microsoft.EntityFrameworkCore;
using NorthwindConsole.Model;
using System.ComponentModel.DataAnnotations;

string path = Directory.GetCurrentDirectory() + "//nlog.config";

var logger = LogManager.Setup()
    .LoadConfigurationFromFile(path)
    .GetCurrentClassLogger();

logger.Info("Program started");

void PrintProduct(Product p)
{
    if (p.Discontinued)
        Console.ForegroundColor = ConsoleColor.Red;
    else
        Console.ForegroundColor = ConsoleColor.Green;

    Console.WriteLine($"\t{p.ProductName}");

    Console.ForegroundColor = ConsoleColor.White;
}

do
{
    Console.WriteLine("===== DISPLAY OPTIONS =====");
    Console.WriteLine("1) Display categories");
    Console.WriteLine("2) Display all categories and their related products");
    Console.WriteLine("3) Display category and related products");
    Console.WriteLine("4) Display a specific product");
    Console.WriteLine("5) Display products");

    Console.WriteLine("\n===== MAINTENANCE OPTIONS =====");
    Console.WriteLine("6) Add category");
    Console.WriteLine("7) Add product to a category");
    Console.WriteLine("8) Edit a product");
    Console.WriteLine("9) Edit a category");
    Console.WriteLine("10) Display all categories and their active products");

    Console.WriteLine("\nPress Enter to quit");

    string? choice = Console.ReadLine();
    Console.Clear();

    logger.Info("Option {choice} selected", choice);

    var db = new DataContext();

    if (choice == "1")
    {
        var query = db.Categories.OrderBy(p => p.CategoryName);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"{query.Count()} records returned");
        Console.ForegroundColor = ConsoleColor.Magenta;

        foreach (var item in query)
        {
            Console.WriteLine($"{item.CategoryName} - {item.Description}");
        }

        Console.ForegroundColor = ConsoleColor.White;
    }

    else if (choice == "2")
    {
        var query = db.Categories
            .Include(c => c.Products)
            .OrderBy(p => p.CategoryId);

        foreach (var item in query)
        {
            Console.WriteLine($"{item.CategoryName}");

            foreach (Product p in item.Products)
            {
                PrintProduct(p);
            }
        }
    }

    else if (choice == "3")
    {
        var query = db.Categories.OrderBy(p => p.CategoryId);

        Console.WriteLine("Select category:");
        foreach (var item in query)
        {
            Console.WriteLine($"{item.CategoryId}) {item.CategoryName}");
        }

        int id = int.Parse(Console.ReadLine()!);
        Console.Clear();

        Category? category = db.Categories
            .Include(c => c.Products.Where(p => !p.Discontinued))
            .FirstOrDefault(c => c.CategoryId == id);

        if (category == null)
        {
            Console.WriteLine("Category not found!");
            continue;
        }

        Console.WriteLine($"{category.CategoryName}");

        foreach (Product p in category.Products)
        {
            Console.WriteLine($"\t{p.ProductName}");
        }
    }

    else if (choice == "6")
    {
        Category category = new();

        Console.WriteLine("Enter Category Name:");
        category.CategoryName = Console.ReadLine()!;

        Console.WriteLine("Enter Description:");
        category.Description = Console.ReadLine();

        ValidationContext context = new ValidationContext(category);
        List<ValidationResult> results = new();

        var isValid = Validator.TryValidateObject(category, context, results, true);

        if (isValid)
        {
            if (db.Categories.Any(c => c.CategoryName == category.CategoryName))
            {
                isValid = false;
                results.Add(new ValidationResult("Name exists", new[] { "CategoryName" }));
            }
            else
            {
                db.Categories.Add(category);
                db.SaveChanges();

                Console.WriteLine("Category added!");
            }
        }

        if (!isValid)
        {
            foreach (var r in results)
            {
                logger.Error($"{r.MemberNames.FirstOrDefault()} : {r.ErrorMessage}");
            }
        }
    }

    else if (choice == "7")
    {
        var categories = db.Categories.OrderBy(c => c.CategoryId);

        Console.WriteLine("Select category:");
        foreach (var item in categories)
        {
            Console.WriteLine($"{item.CategoryId}) {item.CategoryName}");
        }

        int id = int.Parse(Console.ReadLine()!);
        Console.Clear();

        Category? category = db.Categories.FirstOrDefault(c => c.CategoryId == id);

        if (category == null)
        {
            Console.WriteLine("Category not found!");
            continue;
        }

        Console.WriteLine("Product name:");
        string name = Console.ReadLine()!;

        Console.WriteLine("SupplierId:");
        int supplierId = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Quantity per unit:");
        string quantity = Console.ReadLine()!;

        Console.WriteLine("Unit price:");
        decimal price = decimal.Parse(Console.ReadLine()!);

        Console.WriteLine("Units in stock:");
        short stock = short.Parse(Console.ReadLine()!);

        Console.WriteLine("Units on order:");
        short order = short.Parse(Console.ReadLine()!);

        Console.WriteLine("Reorder level:");
        short reorder = short.Parse(Console.ReadLine()!);

        Console.WriteLine("Discontinued (y/n):");
        bool discontinued = Console.ReadLine()!.ToLower() == "y";

        Product product = new()
        {
            ProductName = name,
            SupplierId = supplierId,
            CategoryId = category.CategoryId,
            QuantityPerUnit = quantity,
            UnitPrice = price,
            UnitsInStock = stock,
            UnitsOnOrder = order,
            ReorderLevel = reorder,
            Discontinued = discontinued
        };

        ValidationContext context = new(product);
        List<ValidationResult> results = new();

        var isValid = Validator.TryValidateObject(product, context, results, true);

        if (isValid)
        {
            db.Products.Add(product);
            db.SaveChanges();

            Console.WriteLine("Product added!");
        }
        else
        {
            foreach (var r in results)
            {
                logger.Error($"{r.MemberNames.FirstOrDefault()} : {r.ErrorMessage}");
            }
        }
    }

    else if (choice == "8")
    {
        Console.WriteLine("Select product:");

        var products = db.Products.OrderBy(p => p.ProductId);

        foreach (var item in products)
        {
            Console.WriteLine($"{item.ProductId}) {item.ProductName}");
        }

        int id = int.Parse(Console.ReadLine()!);
        Console.Clear();

        Product? product = db.Products.FirstOrDefault(p => p.ProductId == id);

        if (product == null)
        {
            Console.WriteLine("Not found!");
            continue;
        }

        Console.WriteLine("New name (enter to skip):");
        string name = Console.ReadLine()!;
        if (!string.IsNullOrWhiteSpace(name))
            product.ProductName = name;

        Console.WriteLine("New price (enter to skip):");
        string price = Console.ReadLine()!;
        if (!string.IsNullOrWhiteSpace(price))
            product.UnitPrice = decimal.Parse(price);

        Console.WriteLine("New stock (enter to skip):");
        string stock = Console.ReadLine()!;
        if (!string.IsNullOrWhiteSpace(stock))
            product.UnitsInStock = short.Parse(stock);

        db.SaveChanges();

        Console.WriteLine("Updated!");
    }

    else if (choice == "9")
    {
        var categories = db.Categories.OrderBy(c => c.CategoryId);

        Console.WriteLine("Select category:");
        foreach (var item in categories)
        {
            Console.WriteLine($"{item.CategoryId}) {item.CategoryName}");
        }

        int id = int.Parse(Console.ReadLine()!);
        Console.Clear();

        Category? category = db.Categories.FirstOrDefault(c => c.CategoryId == id);

        if (category == null)
        {
            Console.WriteLine("Category not found!");
            continue;
        }

        Console.WriteLine("New name (enter to skip):");
        string name = Console.ReadLine()!;
        if (!string.IsNullOrWhiteSpace(name))
            category.CategoryName = name;

        Console.WriteLine("New description (enter to skip):");
        string desc = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(desc))
            category.Description = desc;

        db.SaveChanges();

        Console.WriteLine("Updated!");
    }

    else if (choice == "10")
    {
        var query = db.Categories
            .Include(c => c.Products.Where(p => !p.Discontinued))
            .OrderBy(c => c.CategoryId);

        foreach (var item in query)
        {
            Console.WriteLine($"{item.CategoryName}");

            foreach (Product p in item.Products)
            {
                Console.WriteLine($"\t{p.ProductName}");
            }
        }
    }

    else if (choice == "4")
    {
        var products = db.Products.OrderBy(p => p.ProductId);

        Console.WriteLine("Select product:");

        foreach (var item in products)
        {
            Console.WriteLine($"{item.ProductId}) {item.ProductName}");
        }

        int id = int.Parse(Console.ReadLine()!);
        Console.Clear();

        Product? product = db.Products.FirstOrDefault(p => p.ProductId == id);

        if (product == null)
        {
            Console.WriteLine("Not found!");
            continue;
        }

        Console.WriteLine("===== PRODUCT DETAILS =====");

        Console.ForegroundColor = product.Discontinued
            ? ConsoleColor.Red
            : ConsoleColor.Green;

        Console.WriteLine($"Status: {(product.Discontinued ? "DISCONTINUED" : "ACTIVE")}");

        Console.ForegroundColor = ConsoleColor.White;

        Console.WriteLine($"ID: {product.ProductId}");
        Console.WriteLine($"Name: {product.ProductName}");
        Console.WriteLine($"Supplier: {product.SupplierId}");
        Console.WriteLine($"Category: {product.CategoryId}");
        Console.WriteLine($"Qty/Unit: {product.QuantityPerUnit}");
        Console.WriteLine($"Price: {product.UnitPrice}");
        Console.WriteLine($"Stock: {product.UnitsInStock}");
        Console.WriteLine($"On Order: {product.UnitsOnOrder}");
        Console.WriteLine($"Reorder Level: {product.ReorderLevel}");
    }
    else if (choice == "5")
    {
        Console.WriteLine("Select Product Filter:");
        Console.WriteLine("1) All products");
        Console.WriteLine("2) Discontinued Products");
        Console.WriteLine("3) Active Prdocuts");

        string? filter = Console.ReadLine();

        var query = db.Products.AsQueryable();

        if (filter == "2")
        {
            query = query.Where(p => p.Discontinued);
        }
        else if (filter == "3")
        {
            query = query.Where(p => !p.Discontinued);
        }

        var products = query.OrderBy(p => p.ProductId);

        foreach (var item in products)
        {
            PrintProduct(item);
            
        }
    }
    else if (string.IsNullOrEmpty(choice))
    {
        break;
    }

    Console.WriteLine();

} while (true);

logger.Info("Program ended");