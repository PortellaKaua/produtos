using System;
using System.Globalization;
using System.Collections.Generic;
using Course.Entities;

namespace Course
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List <Product> list = new List <Product> ();

            Console.Write("enter the number of products: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                Console.Write($"Product # {i} data: ");
                Console.Write("Common, used or imported ( c / u / i ) ?");
                char type = char.Parse(Console.ReadLine());
                Console.Write("Name: ");
                string name = Console.ReadLine();
                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine(),CultureInfo.InvariantCulture);
                if (type == 'c')
                {
                    list.Add(new Product(name, price));
                }

                else if (type == 'u')
                {
                    Console.WriteLine("Manufacture date (dd/MM/yyyy): ");
                    DateTime date = DateTime.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                    list.Add(new UsedProduct(name, price, date));
                
                }

                else
                {
                    Console.WriteLine("Customs fee: ");
                    double customsFee = double.Parse (Console.ReadLine(), CultureInfo.InvariantCulture);
                    list.Add(new ImportedProduct(name, price, customsFee));
                }
         
            }
            Console.WriteLine();
            Console.WriteLine("Price tags: ");
            foreach (Product prod in list)
            {
                Console.WriteLine(prod.PriceTag());
            }

        }
    }
}