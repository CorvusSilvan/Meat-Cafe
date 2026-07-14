using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MeatCafe
{
    class Program
    {
        static string[] meatItems = { "Steak", "Ribs", "Wings", "Burger", "Pork Chop", "Beef Cutlet", "Lamb Rack", "Meatball", "Sausage" };
        static double[] meatPrices = { 25.50, 18.00, 12.00, 13.95, 15.00, 14.50, 22.00, 10.00, 9.50 };

        static string[] drinkItems = { "Cola", "Water", "Coffee", "Tea", "Juice", "Lemonade", "Beer", "Wine", "Milkshake" };
        static double[] drinkPrices = { 3.00, 1.50, 4.00, 2.50, 3.50, 3.00, 6.00, 8.00, 5.00 };

        static List<string> orderNames = new List<string>();
        static List<double> orderPrices = new List<double>();
        static List<int> orderQuantities = new List<int>();

        static string currentOrderNumber = "";

        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Meat Cafe!");
            currentOrderNumber = GetInput("Enter your order number (or 0 to exit): ", true);
            if (currentOrderNumber == "0") Environment.Exit(0);

            while (true)
            {
                Console.WriteLine("\n--- Main Menu ---");
                Console.WriteLine("1. Food Menu\n2. Drink Menu\n3. View Order\n4. Remove Item\n5. Clear All\n6. Save to file\n7. Load from file(Unable until you save file)\n8. Place Order\n0. Exit");
                string choice = GetInput("Enter your choice: ", false);

                switch (choice)
                {
                    case "1": ProcessMenu(meatItems, meatPrices); break;
                    case "2": ProcessMenu(drinkItems, drinkPrices); break;
                    case "3": ViewOrderAction(); break;
                    case "4": RemoveItem(); break;
                    case "5": ClearOrder(); break;
                    case "6": SaveToFile(); break;
                    case "7": LoadFromFile(); break;
                    case "8": PlaceOrder(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid option."); break;
                }
            }
        }

        static void ProcessMenu(string[] items, double[] prices)
        {
            while (true)
            {
                Console.WriteLine("\n--- Menu ---");
                for (int i = 0; i < items.Length; i++) Console.WriteLine($"{i + 1}. {items[i]} - {prices[i]:F2}$");
                Console.WriteLine("0. Back to Main Menu");

                string choice = GetInput("Enter item number to add (or 0 to back): ", false);
                if (choice == "0") break;

                if (int.TryParse(choice, out int idx) && idx > 0 && idx <= items.Length)
                {
                    AddItem(items[idx - 1], prices[idx - 1]);
                }
                else Console.WriteLine("Error: Item does not exist. Please try again.");
            }
        }

        static void AddItem(string name, double price)
        {
            int index = orderNames.IndexOf(name);
            if (index != -1) orderQuantities[index]++;
            else { orderNames.Add(name); orderPrices.Add(price); orderQuantities.Add(1); }
            Console.WriteLine($"{name} added successfully.");
        }

        static void ViewOrderAction()
        {
            DisplayOrder();
            Console.WriteLine("\nPress 0 to return to Main Menu.");
            while (GetInput("", false) != "0") { }
        }

        static void DisplayOrder()
        {
            if (orderNames.Count == 0) { Console.WriteLine("Order is empty."); return; }
            Console.WriteLine("\n--- Current Order ---");
            for (int i = 0; i < orderNames.Count; i++)
                Console.WriteLine($"{i + 1}. {orderNames[i],-15} ({orderQuantities[i]}) {orderPrices[i] * orderQuantities[i],8:F2}$");
        }

        static void RemoveItem()
        {
            if (orderNames.Count == 0) { Console.WriteLine("Order is empty, nothing to remove."); return; }
            DisplayOrder();
            string choice = GetInput("Enter item number to remove (or 0 to back): ", false);
            if (choice == "0") return;
            if (int.TryParse(choice, out int idx) && idx > 0 && idx <= orderNames.Count)
            {
                if (orderQuantities[idx - 1] > 1) orderQuantities[idx - 1]--;
                else { orderNames.RemoveAt(idx - 1); orderPrices.RemoveAt(idx - 1); orderQuantities.RemoveAt(idx - 1); }
                Console.WriteLine("Item updated.");
            }
            else Console.WriteLine("Invalid index.");
        }

        static void ClearOrder()
        {
            if (orderNames.Count == 0) { Console.WriteLine("Error: Order is already empty."); return; }
            orderNames.Clear(); orderPrices.Clear(); orderQuantities.Clear();
            Console.WriteLine("Order cleared successfully.");
        }

        static void PlaceOrder()
        {
            if (orderNames.Count == 0) { Console.WriteLine("Error: Cannot place empty order."); return; }

            // Показываем заказ ДО вопроса о чаевых
            DisplayOrder();

            double netTotal = 0;
            for (int i = 0; i < orderNames.Count; i++) netTotal += orderPrices[i] * orderQuantities[i];

            double tip = 0;
            bool validTip = false;

            while (!validTip)
            {
                Console.Write($"\nNet Total: {netTotal:F2}$. Leave tip? (1 - Yes, 0 - No): ");
                string tipResponse = Console.ReadLine();

                if (tipResponse == "1")
                {
                    Console.Write("1 - Percent, 2 - Fixed amount: ");
                    string tipType = Console.ReadLine();

                    if (tipType != "1" && tipType != "2")
                    {
                        Console.WriteLine("Error: Invalid input. Please enter 1 for percent or 2 for fixed amount.");
                        continue;
                    }

                    Console.Write("Enter value: ");
                    string tipInput = Console.ReadLine();

                    if (!double.TryParse(tipInput, out double val) || val <= 0)
                    {
                        Console.WriteLine("Error: Invalid input. Tip must be a positive number greater than zero.");
                        continue;
                    }

                    tip = (tipType == "1") ? netTotal * (val / 100) : val;
                    validTip = true;
                }
                else if (tipResponse == "0")
                {
                    tip = 0;
                    validTip = true;
                }
                else
                {
                    Console.WriteLine("Error: Invalid input. Please enter 1 for Yes or 0 for No.");
                }
            }

            double gst = netTotal * 0.05;

            // Финальный счет с заказом
            Console.WriteLine("\n--- Final Bill ---");

            // Снова показываем все пункты заказа
            for (int i = 0; i < orderNames.Count; i++)
                Console.WriteLine($"{orderNames[i],-15} ({orderQuantities[i]}) {orderPrices[i] * orderQuantities[i],8:F2}$");

            Console.WriteLine(new string('-', 40));

            // итоги
            Console.WriteLine($"Net: {netTotal,33:F2}$");
            Console.WriteLine($"Tip: {tip,34:F2}$");
            Console.WriteLine($"GST: {gst,33:F2}$");
            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"Total: {netTotal + tip + gst,32:F2}$");

            bool validMode = false;
            while (!validMode)
            {
                Console.WriteLine("\n1. Takeaway\n2. Dine-in");
                Console.Write("Choose mode (1 or 2): ");
                string mode = Console.ReadLine();

                if (mode == "1" || mode == "2")
                {
                    validMode = true;
                }
                else
                {
                    Console.WriteLine("Error: Invalid input. Please enter 1 for Takeaway or 2 for Dine-in.");
                }
            }
            Console.WriteLine($"------------------------------------------------");
            Console.WriteLine($"Thank you for your order! Wait time: {orderNames.Count * 5} minutes.");
        }

        static void SaveToFile()
        {
            if (orderNames.Count == 0) { Console.WriteLine("Error: Cannot save empty order."); return; }
            File.WriteAllLines($"Menu-{currentOrderNumber}.txt", orderNames.Select((n, i) => $"{n}|{orderQuantities[i]}|{orderPrices[i]}"));
            Console.WriteLine($"Saved to Menu-{currentOrderNumber}.txt");
        }

        static void LoadFromFile()
        {
            string num = GetInput("Enter order number to load: ", true);
            string filename = $"Menu-{num}.txt";
            if (File.Exists(filename))
            {
                orderNames.Clear(); orderPrices.Clear(); orderQuantities.Clear();
                var lines = File.ReadAllLines(filename);
                foreach (var line in lines)
                {
                    var parts = line.Split('|');
                    orderNames.Add(parts[0]);
                    orderQuantities.Add(int.Parse(parts[1]));
                    orderPrices.Add(double.Parse(parts[2]));
                }
                Console.WriteLine("\nFile loaded successfully:");
                DisplayOrder();
            }
            else Console.WriteLine("Error: File not found. You haven't saved that order yet.");
        }

        static string GetInput(string prompt, bool isOrderNum)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (isOrderNum && (string.IsNullOrEmpty(input) || input.Length > 10 || !input.All(char.IsDigit)))
                {
                    Console.WriteLine("Invalid input. Use digits only (max 10).");
                    continue;
                }
                return input;
            }
        }
    }
}