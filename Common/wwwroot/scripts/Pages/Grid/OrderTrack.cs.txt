using System;
using System.Collections.ObjectModel;

namespace BlazorDemos.Pages.Grid
{
    public class OrderTrack
    {
        public string? OrderID { get; set; }
        public string? CustomerName { get; set; }
        public string? Product { get; set; }
        public string? Status { get; set; }
        public DateTime? OrderDate { get; set; }
        public double? Amount { get; set; }

        public static Collection<OrderTrack> GetAllRecords()
        {
            string[] customers = { "Eve Green", "Jack Black", "David Brown", "Olivia Purple", "Alice Johnson", "Grace Lee", "Noah Green", "Henry Taylor", "Kelly Adams", "Liam Carter", "Sophia Turner", "Mason Reed", "Emma Wilson", "Lucas Young", "Mia Hall" };
            string[] products = { "Laptop", "Bag", "Shoe", "Headphone", "Tablet", "Phone", "Watch", "Camera", "Shirt", "Book" };
            string[] statuses = { "Pending", "Shipped", "Delivered", "Ready To Ship", "In Transit", "Out For Delivery", "Canceled" };
            int[] statusPattern = { 0, 1, 6, 4, 0, 2, 3, 1, 5, 0 };

            var orders = new Collection<OrderTrack>();
            for (int i = 1; i <= 50; i++)
            {
                orders.Add(new OrderTrack
                {
                    OrderID = "ORD" + (1000 + i),
                    CustomerName = customers[(i - 1) % customers.Length],
                    Product = products[(i - 1) % products.Length],
                    Status = statuses[statusPattern[((i - 1) * 7) % statusPattern.Length]],
                    OrderDate = new DateTime(2025, 1, 1).AddDays((i * 37) % 330),
                    Amount = Math.Round(12 + ((i * 7919) % 986000) / 1000.0, 2)
                });
            }
            return orders;
        }
    }
    }
