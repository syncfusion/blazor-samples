using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlazorDemos.Pages.GanttChart.Data;
using Syncfusion.Blazor.Gantt;

namespace BlazorDemos.Pages.GanttChart
{
    public sealed partial class DefaultAggregate
    {
        private DateTime ProjectStart = new DateTime(2026, 01, 02);
        private DateTime ProjectEnd = new DateTime(2026, 05, 10);
        private List<SalesNode> Data { get; set; } = new();
        
        // Toolbar actions: trigger export
        private SfGantt<SalesNode>? GanttInstance;
        private readonly List<object> toolbarItem = new() { "PdfExport" };
        
        private sealed class SalesNode
        {
            public int Id { get; set; }
            public int? ParentId { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Region { get; set; } = string.Empty;
            public string Store { get; set; } = string.Empty;
            public string Category { get; set; } = string.Empty;
            public string Product { get; set; } = string.Empty;
            public int Units { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal Sales { get; set; }
            public decimal Profit { get; set; }
            public decimal MarginPct => Sales == 0 ? 0 : Profit / Sales;
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public double Duration { get; set; }
            public double Progress { get; set; }
            public string Predecessor { get; set; } = string.Empty;
            public int TotalQuantity { get; set; }
        }

        static class RetailDataFactory
        {
            public static List<SalesNode> CreateFlat()
            {
                var list = new List<SalesNode>
        {
            // North America
            new() { Id = 1, Name = "North america", Region = "North America" },
            new() { Id = 2, ParentId = 1, Name = "Store - seattle", Region = "North America", Store = "Seattle" },
            new() { Id = 4, ParentId = 2, Name = "Category - severages", Region = "North America", Store = "Seattle", Category = "Beverages" },
            new() { Id = 5, ParentId = 4, Name = "Latte", Region = "North America", Store = "Seattle", Category = "Beverages", Product = "Latte", Units = 820, UnitPrice = 4.25m, Sales = 3485m, Profit = 980m },
            new() { Id = 6, ParentId = 4, Name = "Espresso", Region = "North America", Store = "Seattle", Category = "Beverages", Product = "Espresso", Units = 640, UnitPrice = 3.50m, Sales = 2240m, Profit = 620m },
            new() { Id = 7, ParentId = 2, Name = "Category - snacks", Region = "North America", Store = "Seattle", Category = "Snacks" },
            new() { Id = 8, ParentId = 7, Name = "Blueberry muffin", Region = "North America", Store = "Seattle", Category = "Snacks", Product = "Blueberry Muffin", Units = 520, UnitPrice = 2.75m, Sales = 1430m, Profit = 390m },
            new() { Id = 9, ParentId = 7, Name = "Chocolate cookie", Region = "North America", Store = "Seattle", Category = "Snacks", Product = "Chocolate Cookie", Units = 690, UnitPrice = 1.80m, Sales = 1242m, Profit = 330m },
            new() { Id = 3, ParentId = 1, Name = "Store - chicago", Region = "North America", Store = "Chicago" },
            new() { Id = 10, ParentId = 3, Name = "Category - beverages", Region = "North America", Store = "Chicago", Category = "Beverages" },
            new() { Id = 11, ParentId = 10, Name = "Cappuccino", Region = "North America", Store = "Chicago", Category = "Beverages", Product = "Cappuccino", Units = 710, UnitPrice = 4.00m, Sales = 2840m, Profit = 760m },
            new() { Id = 12, ParentId = 10, Name = "Iced coffee", Region = "North America", Store = "Chicago", Category = "Beverages", Product = "Iced Coffee", Units = 560, UnitPrice = 3.00m, Sales = 1680m, Profit = 420m },
            new() { Id = 13, ParentId = 3, Name = "Category - bakery", Region = "North America", Store = "Chicago", Category = "Bakery" },
            new() { Id = 14, ParentId = 13, Name = "Bagel", Region = "North America", Store = "Chicago", Category = "Bakery", Product = "Bagel", Units = 880, UnitPrice = 1.50m, Sales = 1320m, Profit = 210m },
            new() { Id = 15, ParentId = 13, Name = "Croissant", Region = "North America", Store = "Chicago", Category = "Bakery", Product = "Croissant", Units = 450, UnitPrice = 2.20m, Sales = 990m, Profit = 120m },

            // Europe
            new() { Id = 21, Name = "Europe", Region = "Europe" },
            new() { Id = 22, ParentId = 21, Name = "Store - berlin", Region = "Europe", Store = "Berlin" },
            new() { Id = 24, ParentId = 22, Name = "Category - beverages", Region = "Europe", Store = "Berlin", Category = "Beverages" },
            new() { Id = 25, ParentId = 24, Name = "Americano", Region = "Europe", Store = "Berlin", Category = "Beverages", Product = "Americano", Units = 600, UnitPrice = 3.20m, Sales = 1920m, Profit = 480m },
            new() { Id = 26, ParentId = 24, Name = "Mocha", Region = "Europe", Store = "Berlin", Category = "Beverages", Product = "Mocha", Units = 540, UnitPrice = 3.80m, Sales = 2052m, Profit = 500m },
            new() { Id = 27, ParentId = 22, Name = "Category - snacks", Region = "Europe", Store = "Berlin", Category = "Snacks" },
            new() { Id = 28, ParentId = 27, Name = "Pretzel", Region = "Europe", Store = "Berlin", Category = "Snacks", Product = "Pretzel", Units = 700, UnitPrice = 1.60m, Sales = 1120m, Profit = 160m },
            new() { Id = 29, ParentId = 27, Name = "Apple strudel", Region = "Europe", Store = "Berlin", Category = "Snacks", Product = "Apple Strudel", Units = 420, UnitPrice = 2.50m, Sales = 1050m, Profit = 150m },
            new() { Id = 23, ParentId = 21, Name = "Store - madrid", Region = "Europe", Store = "Madrid" },
            new() { Id = 30, ParentId = 23, Name = "Category - beverages", Region = "Europe", Store = "Madrid", Category = "Beverages" },
            new() { Id = 31, ParentId = 30, Name = "Cortado", Region = "Europe", Store = "Madrid", Category = "Beverages", Product = "Cortado", Units = 480, UnitPrice = 3.10m, Sales = 1488m, Profit = 360m },
            new() { Id = 32, ParentId = 30, Name = "Iced latte", Region = "Europe", Store = "Madrid", Category = "Beverages", Product = "Iced Latte", Units = 510, UnitPrice = 3.60m, Sales = 1836m, Profit = 420m },
            new() { Id = 33, ParentId = 23, Name = "Category - bakery", Region = "Europe", Store = "Madrid", Category = "Bakery" },
            new() { Id = 34, ParentId = 33, Name = "Magdalena", Region = "Europe", Store = "Madrid", Category = "Bakery", Product = "Magdalena", Units = 560, UnitPrice = 1.40m, Sales = 784m, Profit = 112m },
            new() { Id = 35, ParentId = 33, Name = "Churros", Region = "Europe", Store = "Madrid", Category = "Bakery", Product = "Churros", Units = 630, UnitPrice = 1.90m, Sales = 1197m, Profit = 160m },

            // Promotions
            new() { Id = 40, Name = "Special - Promotions", Region = "Promotions" },
            new() { Id = 41, ParentId = 40, Name = "Store - clearance", Region = "Promotions", Store = "Clearance" },
            new() { Id = 42, ParentId = 41, Name = "Category - ceasonal", Region = "Promotions", Store = "Clearance", Category = "Seasonal" },
            new() { Id = 43, ParentId = 42, Name = "Discounted beans", Region = "Promotions", Store = "Clearance", Category = "Seasonal", Product = "Discounted Beans", Units = 300, UnitPrice = 2.00m, Sales = 600m, Profit = -150m }
        };

                // Assign schedule data to product tasks.
                var tasks = list
                    .Where(item => !string.IsNullOrWhiteSpace(item.Product))
                    .OrderBy(item => item.Id)
                    .ToList();

                for (int i = 0; i < tasks.Count; i++)
                {
                    tasks[i].StartDate = new DateTime(2026, 1, 5).AddDays(i * 3);
                    tasks[i].Duration = 5;
                    tasks[i].EndDate = tasks[i].StartDate.AddDays(tasks[i].Duration);
                    tasks[i].Progress = (i + 1) * 5;
                    tasks[i].Predecessor = i == 0 ? string.Empty : $"{tasks[i - 1].Id}FS";
                }

                // Aggregate sales and schedule values up the hierarchy.
                var taskCounts = list.ToDictionary(
                    item => item.Id,
                    item => string.IsNullOrWhiteSpace(item.Product) ? 0 : 1);

                var ordered = list
                    .OrderByDescending(item => Depth(item, list))
                    .ToList();

                foreach (var item in ordered)
                {
                    var children = list.Where(child => child.ParentId == item.Id).ToList();
                    if (children.Count == 0)
                    {
                        continue;
                    }

                    item.Units = children.Sum(child => child.Units);
                    item.TotalQuantity = item.Units;
                    item.Sales = children.Sum(child => child.Sales);
                    item.Profit = children.Sum(child => child.Profit);
                    item.UnitPrice = children.Sum(child => child.UnitPrice);

                    var scheduledChildren = children
                        .Where(child => child.StartDate != default && child.EndDate != default)
                        .ToList();

                    if (scheduledChildren.Count > 0)
                    {
                        item.StartDate = scheduledChildren.Min(child => child.StartDate);
                        item.EndDate = scheduledChildren.Max(child => child.EndDate);
                        item.Duration = (item.EndDate - item.StartDate).TotalDays;

                        int descendantTaskCount = children.Sum(child => taskCounts[child.Id]);
                        if (descendantTaskCount > 0)
                        {
                            item.Progress = children.Sum(
                                child => child.Progress * taskCounts[child.Id]) / descendantTaskCount;
                            taskCounts[item.Id] = descendantTaskCount;
                        }
                    }
                }

                return list;
            }

            private static int Depth(SalesNode node, List<SalesNode> all)
            {
                int depth = 0;
                var current = node;

                while (current.ParentId != null)
                {
                    depth++;
                    current = all.First(item => item.Id == current.ParentId);
                }

                return depth;
            }
        }
    }
}
