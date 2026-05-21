using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sample
{
    internal class InventoryManager
    {
        // 1. These lists store the data in your computer's RAM while the app is running
        public List<Sale> Sales { get; set; } = new List<Sale>();
        public List<Product> Products { get; set; } = new List<Product>();

        // 2. This method reads your .txt files and fills the lists above
        public void LoadData()
        {
            try
            {
                Sales.Clear();
                Products.Clear();

                // Load Sales (Format: Date, CustomerName, ProductName, TotalPrice)
                if (File.Exists("AGRISALES_sales.txt"))
                {
                    var salesLines = File.ReadAllLines("AGRISALES_sales.txt");
                    foreach (var line in salesLines)
                    {
                        var parts = line.Split(',');
                        if (parts.Length >= 4)
                        {
                            Sales.Add(new Sale
                            {
                                Date = DateTime.Parse(parts[0]),
                                CustomerName = parts[1],
                                ProductName = parts[2],
                                TotalPrice = double.Parse(parts[3])
                            });
                        }
                    }
                }

                // Load Products (Format: Name, Quantity, Price)
                if (File.Exists("AGRISALES_inventory.txt"))
                {
                    var productLines = File.ReadAllLines("AGRISALES_inventory.txt");
                    foreach (var line in productLines)
                    {
                        var parts = line.Split(',');
                        if (parts.Length >= 3)
                        {
                            Products.Add(new Product
                            {
                                Name = parts[0],
                                Quantity = int.Parse(parts[1]),
                                Price = double.Parse(parts[2])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // If there's an error reading files, this prevents the app from crashing
                Console.WriteLine("Data Load Error: " + ex.Message);
            }
        }
    }

    // 3. These "Models" define what a Sale and a Product look like
    public class Sale
    {
        public DateTime Date { get; set; }
        public string CustomerName { get; set; }
        public string ProductName { get; set; }
        public double TotalPrice { get; set; }
    }

    public class Product
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
    }
}

