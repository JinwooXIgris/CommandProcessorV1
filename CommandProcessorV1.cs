using System;

class CommandProcessorV1
{
    // Product inventory settings
    const int capacity = 20;
    const decimal discountPercent = 8.50m;
    const decimal taxRate = 14.50m;

    // Parallel arrays for storing product details
    static string[] names = new string[capacity];
    static decimal[] prices = new decimal[capacity];
    static int[] quantities = new int[capacity];
    static int itemCount = 0;

    static void Main()
    {
        // Main command router
        string command;

        do
        {
            // Menu and command input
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
                    // Prompt for the product name and search the inventory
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
                    // Prompt for the product name and remove it if found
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
        // Check whether the inventory is full
        if (count >= names.Length)
        {
            Console.WriteLine("Capacity is full. Cannot add another product.");
            return;
        }

        Console.Write("Enter product name: ");
        string name = Console.ReadLine() ?? string.Empty;

        // Prevent duplicate product entries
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

        // Store the product in the parallel arrays
        names[count] = name;
        prices[count] = price;
        quantities[count] = quantity;
        count++;

        Console.WriteLine("Product added successfully.");
    }

    static void ListProducts(string[] names, decimal[] prices, int[] quantities, int count)
    {
        // Handle an empty inventory
        if (count == 0)
        {
            Console.WriteLine("No products to display.");
            return;
        }

        // Header row: Name (left 20), Quantity (right 6), Price (right 10)
        Console.WriteLine("{0,-20} {1,6} {2,10}", "Name", "Quantity", "Price");

        // Loop through each product and display its details
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine("{0,-20} {1,6} {2,10:F2}", names[i], quantities[i], prices[i]);
        }
    }

    static int FindProduct(string[] names, int count, string searchName)
    {
        // Search for a product by name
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

        // Update the existing array entries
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

        // Shift each following array element one position to the left
        for (int i = foundIndex; i < count - 1; i++)
        {
            names[i] = names[i + 1];
            prices[i] = prices[i + 1];
            quantities[i] = quantities[i + 1];
        }

        // Clear the trailing slot and update the item count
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

        // Built-in numeral conversion
        Console.WriteLine("Binary: {0}", Convert.ToString(number, 2));
        Console.WriteLine("Hexadecimal: {0}", Convert.ToString(number, 16).ToUpperInvariant());

        // Manual binary conversion using remainders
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
        // Calculate the subtotal before discount and tax
        subtotal = 0m;
        for (int i = 0; i < count; i++)
        {
            subtotal += prices[i] * quantities[i];
        }

        // Dealing with the discount
        discountAmount = subtotal * (discountPercent / 100m);
        decimal discountedSubtotal = subtotal - discountAmount;

        // Tax rate and final amount
        taxAmount = discountedSubtotal * (taxRate / 100m);
        return discountedSubtotal + taxAmount;
    }

    static void PrintOrderTotal(string[] names, decimal[] prices, int[] quantities, int count)
    {
        // Print the receipt header
        Console.WriteLine("              ORDER RECEIPT                ");
        Console.WriteLine("{0,-20} {1,6} {2,10} {3,12}", "Item", "Qty", "Price", "Total");
        Console.WriteLine("----------------------------------------------------");

        // List each product and calculate its line total
        for (int i = 0; i < count; i++)
        {
            decimal lineTotal = prices[i] * quantities[i];
            Console.WriteLine("{0,-20} {1,6} {2,10:C2} {3,12:C2}",
                names[i], quantities[i], prices[i], lineTotal);
        }

        decimal finalTotal = CalculateOrderTotal(prices, quantities, count,
            out decimal subtotal, out decimal discountAmount, out decimal taxAmount);

        Console.WriteLine("----------------------------------------------------");

        // Summary rows: Label takes 38 chars and amount takes right-aligned 12 chars
        Console.WriteLine("{0,-38} {1,12:C2}", "Subtotal:", subtotal);
        Console.WriteLine("{0,-38} {1,12:C2}", string.Format("Discount ({0}%):", discountPercent), -discountAmount);
        Console.WriteLine("{0,-38} {1,12:C2}", string.Format("Tax ({0}%):", taxRate), taxAmount);
        Console.WriteLine("====================================================");
        Console.WriteLine("{0,-38} {1,12:C2}", "FINAL TOTAL:", finalTotal);
        Console.WriteLine("====================================================");
    }

    static void PrintMenu()
    {
        // Command menu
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