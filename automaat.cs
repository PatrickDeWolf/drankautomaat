using System;
using System.Collections.Generic;

namespace SnackAutomaat
{
    // We maken een klasse om een product te beschrijven
    class Product
    {
        public string Naam { get; set; }
        public double Prijs { get; set; }
        public int Voorraad { get; set; }

        public Product(string naam, double prijs, int voorraad)
        {
            Naam = naam;
            Prijs = prijs;
            Voorraad = voorraad;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 1. Lijst met producten aanmaken
            List<Product> assortiment = new List<Product>
            {
                new Product("Snickers", 1.50, 5),
                new Product("Mars", 1.50, 3),
                new Product("Cola", 2.00, 0), // Uitverkocht test
                new Product("Wafels", 1.20, 8),
                new Product("Water", 1.00, 10)
            };

            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- WELKOM BIJ DE SNACK-O-MATIC ---");
                
                // 2. Toon het menu
                for (int i = 0; i < assortiment.Count; i++)
                {
                    string status = assortiment[i].Voorraad > 0 
                        ? $"€{assortiment[i].Prijs:F2} ({assortiment[i].Voorraad} op voorraad)" 
                        : "UITVERKOCHT";
                    
                    Console.WriteLine($"{i + 1}. {assortiment[i].Naam} - {status}");
                }

                // 3. Keuze maken
                Console.Write("\nMaak uw keuze (nummer) of 0 om te stoppen: ");
                int keuze;
                if (!int.TryParse(Console.ReadLine(), out keuze) || keuze < 0 || keuze > assortiment.Count)
                {
                    Console.WriteLine("Ongeldige invoer. Druk op een toets.");
                    Console.ReadKey();
                    continue;
                }

                if (keuze == 0) break; // Stop het programma

                Product gekozenProduct = assortiment[keuze - 1];

                // 4. Controleer voorraad
                if (gekozenProduct.Voorraad <= 0)
                {
                    Console.WriteLine("Helaas, dit product is uitverkocht!");
                    Console.ReadKey();
                    continue;
                }

                // 5. Betaling
                Console.WriteLine($"Gekozen: {gekozenProduct.Naam}. Prijs: €{gekozenProduct.Prijs:F2}");
                Console.Write("Werp geld in: ");
                
                double inworp;
                if (!double.TryParse(Console.ReadLine(), out inworp))
                {
                    Console.WriteLine("Ongeldig bedrag.");
                    Console.ReadKey();
                    continue;
                }

                if (inworp < gekozenProduct.Prijs)
                {
                    Console.WriteLine($"Te weinig geld! Je komt nog €{(gekozenProduct.Prijs - inworp):F2} tekort.");
                }
                else
                {
                    // 6. Transactie voltooien
                    double wisselgeld = inworp - gekozenProduct.Prijs;
                    gekozenProduct.Voorraad--; // Voorraad verminderen

                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine($"Geniet van je {gekozenProduct.Naam}!");
                    if (wisselgeld > 0)
                    {
                        Console.WriteLine($"Je wisselgeld is: €{wisselgeld:F2}");
                    }
                }

                Console.WriteLine("\nDruk op een toets voor de volgende klant...");
                Console.ReadKey();
            } // afsluiter while lus
			
			
			
        }
    }
}



