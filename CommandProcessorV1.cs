using System;

class CommandProcessorV1
{
    // Project Scaffold & Main Command Router
   // What to build: Set up CommandProcessorV1.cs, initialize the parallel arrays (capacity = 20) and 
   // itemCount = 0, write PrintMenu(), and build the do-while or while loop with a switch (command) router that prints 
   // placeholder messages ("ADD selected", etc.) and handles EXIT and default (invalid command).
    const int capacity = 20;
    const decimal discountPercent = 8.50m;
    const decimal taxRate = 14.50m;
    static string[] names = new string[capacity];
    static decimal[] prices = new decimal[capacity];
    static int[] quantities = new int[capacity];
    static int itemCount = 0;

    static void Main()
    {
        string command;

        do
        {
            PrintMenu();
            Console.Write("Enter a command: ");
            command = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();

            switch (command)
            {
                case "ADD":
                    AddProduct(names, prices, quantities, ref itemCount);
                    break;

                case "LIST":
                    ListProducts(names, prices, quantities, itemCount);
                    break;

                case "FIND":
                    Console.Write("Enter product name to find: ");
                    string searchName = Console.ReadLine() ?? string.Empty;
                    int foundIndex = FindProduct(names, itemCount, searchName);
                    if (foundIndex == -1)
                    {
                        Console.WriteLine("Product not found");
                    }
                    else
                    {
                        Console.WriteLine("{0,-20} {1,6} {2,10:F2}", names[foundIndex], quantities[foundIndex], prices[foundIndex]);
                    }
                    break;

                case "REMOVE":
                    Console.Write("Enter product name to remove: ");
                    string removeName = Console.ReadLine() ?? string.Empty;
                    if (RemoveProduct(names, prices, quantities, ref itemCount, removeName))
                    {
                        Console.WriteLine("Product removed successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Product not found");
                    }
                    break;

                case "CONVERT":
                    ConvertNumber();
                    break;

                case "TOTAL":
                    PrintOrderTotal(names, prices, quantities, itemCount);
                    break;

                case "UPDATE":
                    UpdateProduct(names, prices, quantities, itemCount);
                    break;

                case "EXIT":
                    Console.WriteLine("Exiting program.");
                    break;

                default:
                    Console.WriteLine("Invalid command. Please try again.");
                    break;
            }

            Console.WriteLine();
        }
        while (command != "EXIT");
    }

    static void AddProduct(string[] names, decimal[] prices, int[] quantities, ref int count)
    {
        if (count >= names.Length)
        {
            Console.WriteLine("Capacity is full. Cannot add another product.");
            return;
        }

        Console.Write("Enter product name: ");
        string name = Console.ReadLine() ?? string.Empty;
        if (FindProduct(names, count, name) != -1)
        {
            Console.WriteLine("Product already exists. Use UPDATE to modify it.");
            return;
        }

        Console.Write("Enter product price: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal price))
        {
            Console.WriteLine("Invalid price.");
            return;
        }

        Console.Write("Enter product quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int quantity))
        {
            Console.WriteLine("Invalid quantity.");
            return;
        }

        names[count] = name;
        prices[count] = price;
        quantities[count] = quantity;
        count++;

        Console.WriteLine("Product added successfully.");
    }

    static void ListProducts(string[] names, decimal[] prices, int[] quantities, int count)
    {
        if (count == 0)
        {
            Console.WriteLine("No products to display.");
            return;
        }

        Console.WriteLine("{0,-20} {1,6} {2,10}", "Name", "Quantity", "Price");
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine("{0,-20} {1,6} {2,10:F2}", names[i], quantities[i], prices[i]);
        }
    }

    static int FindProduct(string[] names, int count, string searchName)
    {
        for (int i = 0; i < count; i++)
        {
            if (string.Equals(names[i], searchName, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    static void UpdateProduct(string[] names, decimal[] prices, int[] quantities, int count)
    {
        Console.Write("Enter product name to update: ");
        string searchTerm = Console.ReadLine() ?? string.Empty;
        int foundIndex = FindProduct(names, count, searchTerm);

        if (foundIndex == -1)
        {
            Console.WriteLine("Product not found");
            return;
        }

        Console.Write("Enter new product price: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal updatedPrice))
        {
            Console.WriteLine("Invalid price.");
            return;
        }

        Console.Write("Enter new product quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int updatedQuantity))
        {
            Console.WriteLine("Invalid quantity.");
            return;
        }

        prices[foundIndex] = updatedPrice;
        quantities[foundIndex] = updatedQuantity;
        Console.WriteLine("Product updated successfully.");
    }

    static bool RemoveProduct(string[] names, decimal[] prices, int[] quantities, ref int count, string searchName)
    {
        int foundIndex = FindProduct(names, count, searchName);
        if (foundIndex == -1)
        {
            return false;
        }

        for (int i = foundIndex; i < count - 1; i++)
        {
            names[i] = names[i + 1];
            prices[i] = prices[i + 1];
            quantities[i] = quantities[i + 1];
        }

        count--;
        names[count] = string.Empty;
        prices[count] = 0;
        quantities[count] = 0;
        return true;
    }

    static void ConvertNumber()
    {
        Console.Write("Enter a non-negative decimal integer: ");
        if (!int.TryParse(Console.ReadLine(), out int number) || number < 0)
        {
            Console.WriteLine("Invalid input. Enter a non-negative integer.");
            return;
        }

        Console.WriteLine("Binary: {0}", Convert.ToString(number, 2));
        Console.WriteLine("Hexadecimal: {0}", Convert.ToString(number, 16).ToUpperInvariant());

        if (number == 0)
        {
            Console.WriteLine("Binary (manual): 0");
            return;
        }

        int n = number;
        string manualBinary = string.Empty;
        while (n > 0)
        {
            manualBinary = (n % 2) + manualBinary;
            n /= 2;
        }

        Console.WriteLine("Binary (manual): {0}", manualBinary);
    }

    static decimal CalculateOrderTotal(decimal[] prices, int[] quantities, int count,
        out decimal subtotal, out decimal discountAmount, out decimal taxAmount)
    {
        subtotal = 0m;
        for (int i = 0; i < count; i++)
        {
            subtotal += prices[i] * quantities[i];
        }

        discountAmount = subtotal * (discountPercent / 100m);
        decimal discountedSubtotal = subtotal - discountAmount;
        taxAmount = discountedSubtotal * (taxRate / 100m);
        return discountedSubtotal + taxAmount;
    }

    static void PrintOrderTotal(string[] names, decimal[] prices, int[] quantities, int count)
    {
        Console.WriteLine("              ORDER RECEIPT                ");
        Console.WriteLine("{0,-20} {1,6} {2,10} {3,12}", "Item", "Qty", "Price", "Total");
        Console.WriteLine("----------------------------------------------------");

        for (int i = 0; i < count; i++)
        {
            decimal lineTotal = prices[i] * quantities[i];
            Console.WriteLine("{0,-20} {1,6} {2,10:C2} {3,12:C2}",
                names[i], quantities[i], prices[i], lineTotal);
        }

        decimal finalTotal = CalculateOrderTotal(prices, quantities, count,
            out decimal subtotal, out decimal discountAmount, out decimal taxAmount);

        Console.WriteLine("----------------------------------------------------");
        Console.WriteLine("{0,-38} {1,12:C2}", "Subtotal:", subtotal);
        Console.WriteLine("{0,-38} {1,12:C2}", string.Format("Discount ({0}%):", discountPercent), -discountAmount);
        Console.WriteLine("{0,-38} {1,12:C2}", string.Format("Tax ({0}%):", taxRate), taxAmount);
        Console.WriteLine("====================================================");
        Console.WriteLine("{0,-38} {1,12:C2}", "FINAL TOTAL:", finalTotal);
        Console.WriteLine("====================================================");
    }

    static void PrintMenu()
    {
        Console.WriteLine("=== Command Menu ===");
        Console.WriteLine("ADD    - Add an item");
        Console.WriteLine("LIST   - List items");
        Console.WriteLine("FIND   - Find an item");
        Console.WriteLine("UPDATE - Update an item");
        Console.WriteLine("REMOVE - Remove an item");
        Console.WriteLine("CONVERT - Convert decimal to binary and hexadecimal");
        Console.WriteLine("TOTAL  - Print order receipt and total");
        Console.WriteLine("EXIT   - Exit the program");
    }
}