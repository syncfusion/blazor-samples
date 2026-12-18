using System;
using System.Collections.ObjectModel;
using System.Security.Cryptography;

namespace BlazorDemos.Pages.Grid
{
    public class OrderLineItem
    {
        private static readonly double[] Discounts = { 0.0, 0.05, 0.10, 0.15 };

        public int? OrderID { get; set; }
        public string? ProductID { get; set; }
        public string? ProductName { get; set; }
        public string? Category { get; set; }
        public int? Quantity { get; set; }
        public double? UnitPrice { get; set; }
        public double? Discount { get; set; }
        public DateOnly? ShipDate { get; set; }

        public static Collection<OrderLineItem> GetAllRecords()
        {
            var products = new (string Id, string Name, string Category, double Price)[]
            {
                ("PRD-1001", "Wireless Mouse", "Accessories", 24.99),
                ("PRD-1002", "Mechanical Keyboard", "Accessories", 89.50),
                ("PRD-1003", "27-inch Monitor", "Displays", 249.00),
                ("PRD-1004", "USB-C Docking Station", "Accessories", 129.99),
                ("PRD-1005", "Laptop Stand", "Furniture", 39.90),
                ("PRD-1006", "Noise Cancelling Headset", "Audio", 179.00),
                ("PRD-1007", "Webcam HD", "Video", 59.99),
                ("PRD-1008", "Ergonomic Chair", "Furniture", 319.00),
                ("PRD-1009", "Portable SSD 1TB", "Storage", 109.00),
                ("PRD-1010", "Wi-Fi 6 Router", "Networking", 94.95)
            };

            var items = new Collection<OrderLineItem>();
            for (int order = 5001; order <= 5020; order++)
            {
                int lines = RandomNumberGenerator.GetInt32(2, 5);
                int start = RandomNumberGenerator.GetInt32(products.Length);
                for (int line = 0; line < lines; line++)
                {
                    var product = products[(start + line * 3) % products.Length];
                    items.Add(new OrderLineItem
                    {
                        OrderID = order,
                        ProductID = product.Id,
                        ProductName = product.Name,
                        Category = product.Category,
                        Quantity = RandomNumberGenerator.GetInt32(1, 11),
                        UnitPrice = product.Price,
                        Discount = Discounts[RandomNumberGenerator.GetInt32(Discounts.Length)],
                        ShipDate = new DateOnly(2025, 3, 1).AddDays((order - 5001) * 3 + RandomNumberGenerator.GetInt32(0, 3))
                    });
                }
            }
            return items;
        }
    }
}
