using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        CultureInfo invariantCulture = CultureInfo.InvariantCulture;

        Console.WriteLine(" ====================================");
        Console.WriteLine("           SALES SUMMARY PROGRAM");
        Console.WriteLine(" ====================================");
        Console.Write(" Enter sales: ");

        string input = Console.ReadLine() ?? string.Empty;
        string[] parts = input.Split(',');

        List<decimal> sales = new List<decimal>();
        int invalidRecords = 0;

        for (int i = 0; i < parts.Length; i++)
        {
            string text = parts[i].Trim();
            decimal amount;

            if (decimal.TryParse(text, NumberStyles.Number, invariantCulture, out amount)
                && amount > 0)
            {
                sales.Add(amount);
            }
            else
            {
                invalidRecords++;
                Console.WriteLine(" Invalid data: " + text);
            }
        }

        if (sales.Count == 0)
        {
            Console.WriteLine(" No valid sales records.");
            Console.WriteLine(" ====================================");
            return;
        }

        decimal total = 0;
        decimal maximum = sales[0];
        decimal minimum = sales[0];

        for (int i = 0; i < sales.Count; i++)
        {
            decimal amount = sales[i];
            total += amount;

            if (amount > maximum)
            {
                maximum = amount;
            }

            if (amount < minimum)
            {
                minimum = amount;
            }
        }

        decimal average = total / sales.Count;

        Console.WriteLine(" ------------ SALES SUMMARY ---------");
        Console.WriteLine(" Valid records   : " + sales.Count);
        Console.WriteLine(" Invalid records : " + invalidRecords);
        Console.WriteLine(" Total sales     : " + total.ToString("F2", invariantCulture));
        Console.WriteLine(" Average sales   : " + average.ToString("F2", invariantCulture));
        Console.WriteLine(" Maximum sales   : " + maximum.ToString("F2", invariantCulture));
        Console.WriteLine(" Minimum sales   : " + minimum.ToString("F2", invariantCulture));

        decimal[] originalSales = sales.ToArray();

        Console.WriteLine(" Original sales:");
        for (int i = 0; i < originalSales.Length; i++)
        {
            if (i > 0)
            {
                Console.Write(", ");
            }
            Console.Write(originalSales[i].ToString("F2", invariantCulture));
        }
        Console.WriteLine();

        decimal[] sortedSales = new decimal[originalSales.Length];
        Array.Copy(originalSales, sortedSales, originalSales.Length);
        Array.Sort(sortedSales);
        Array.Reverse(sortedSales);

        Console.WriteLine(" Sorted sales (Descending):");
        for (int i = 0; i < sortedSales.Length; i++)
        {
            if (i > 0)
            {
                Console.Write(", ");
            }
            Console.Write(sortedSales[i].ToString("F2", invariantCulture));
        }
        Console.WriteLine();

        Console.Write(" Enter amount to search: ");
        string searchText = Console.ReadLine() ?? string.Empty;
        decimal searchAmount;

        int found = 0;
        if (decimal.TryParse(searchText.Trim(), NumberStyles.Number, invariantCulture, out searchAmount))
        {
            for (int i = 0; i < originalSales.Length; i++)
            {
                if (originalSales[i] == searchAmount)
                {
                    found++;
                }
            }
        }

        Console.WriteLine(" Found: " + found + " record(s)");
        Console.WriteLine(" ====================================");
    }
}
