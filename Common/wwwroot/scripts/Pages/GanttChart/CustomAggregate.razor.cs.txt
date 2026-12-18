using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Syncfusion.Blazor.Gantt;

namespace BlazorDemos.Pages.GanttChart
{
    public sealed partial class CustomAggregate
    {
        private SfGantt<ProjectTask>? GanttInstance;
        private string SelectedPhase = "Land Acquisition & Approvals";
        private readonly List<string> Phases = new()
        {
            "Land Acquisition & Approvals",
            "Factory Infrastructure Development",
            "Battery Production Facility",
            "Vehicle Assembly Line Setup",
            "Workforce Onboarding"
        };
        private IReadOnlyList<ProjectTask> GanttData { get; set; } = Array.Empty<ProjectTask>();

        // Custom aggregates receive task records, not the values of the configured field.
        private readonly Func<IEnumerable<object>, object> CountCompletedTasks =
            records => records.Count(record => record is ProjectTask task && task.Progress >= 100);

        private decimal SumActualCostForSelectedPhase()
        {
            var phase = GanttData.FirstOrDefault(task => task.ParentID == null &&
                string.Equals(task.TaskName, SelectedPhase, StringComparison.OrdinalIgnoreCase));
            if (phase == null)
            {
                return 0;
            }

            var phaseTasks = GanttData
                .Where(task => task.ParentID == phase.TaskID)
                .ToList();

            return phaseTasks.Count > 0
                ? phaseTasks.Sum(task => task.ActualCost)
                : phase.ActualCost;
        }

        private sealed class ProjectTask
        {
            public int TaskID { get; set; }
            public int? ParentID { get; set; }
            public string TaskName { get; set; } = string.Empty;
            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
            public double Duration { get; set; }
            public double Progress { get; set; }
            public decimal PlannedBudget { get; set; }
            public decimal ActualCost { get; set; }
            public string Predecessor { get; set; } = string.Empty;

            public static List<ProjectTask> GetProjectData()
            {
                return new List<ProjectTask>
                {
                    new() { TaskID = 1, TaskName = "Land acquisition & approvals", StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 1, 15), Duration = 11, Progress = 100, PlannedBudget = 1500000m, ActualCost = 1400000m },
                    new() { TaskID = 2, ParentID = 1, TaskName = "Site survey", StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 1, 3), Duration = 3, Progress = 58, PlannedBudget = 250000m, ActualCost = 220000m },
                    new() { TaskID = 3, ParentID = 1, TaskName = "Environmental clearance", StartDate = new DateTime(2026, 1, 6), EndDate = new DateTime(2026, 1, 10), Duration = 5, Progress = 26, PlannedBudget = 500000m, ActualCost = 480000m, Predecessor = "2FS" },
                    new() { TaskID = 4, ParentID = 1, TaskName = "Land registration", StartDate = new DateTime(2026, 1, 13), EndDate = new DateTime(2026, 1, 15), Duration = 3, Progress = 70, PlannedBudget = 750000m, ActualCost = 700000m, Predecessor = "3FS" },

                    new() { TaskID = 5, TaskName = "Factory infrastructure development", StartDate = new DateTime(2026, 1, 16), EndDate = new DateTime(2026, 2, 17), Duration = 23, Progress = 60, PlannedBudget = 4000000m, ActualCost = 3500000m },
                    new() { TaskID = 6, ParentID = 5, TaskName = "Site preparation", StartDate = new DateTime(2026, 1, 5), EndDate = new DateTime(2026, 1, 20), Duration = 5, Progress = 30, PlannedBudget = 500000m, ActualCost = 450000m },
                    new() { TaskID = 7, ParentID = 5, TaskName = "Foundation construction", StartDate = new DateTime(2026, 1, 21), EndDate = new DateTime(2026, 1, 27), Duration = 5, Progress = 90, PlannedBudget = 950000m, ActualCost = 820000m, Predecessor = "6FS" },
                    new() { TaskID = 8, ParentID = 5, TaskName = "Structural framework", StartDate = new DateTime(2026, 1, 28), EndDate = new DateTime(2026, 2, 3), Duration = 5, Progress = 75, PlannedBudget = 1200000m, ActualCost = 1100000m, Predecessor = "7FS" },
                    new() { TaskID = 9, ParentID = 5, TaskName = "Roofing installation", StartDate = new DateTime(2026, 2, 4), EndDate = new DateTime(2026, 2, 10), Duration = 5, Progress = 60, PlannedBudget = 650000m, ActualCost = 580000m, Predecessor = "8FS" },
                    new() { TaskID = 10, ParentID = 5, TaskName = "Interior utilities setup", StartDate = new DateTime(2026, 2, 11), EndDate = new DateTime(2026, 2, 17), Duration = 5, Progress = 35, PlannedBudget = 700000m, ActualCost = 550000m, Predecessor = "9FS" },

                    new() { TaskID = 11, TaskName = "Battery production facility", StartDate = new DateTime(2026, 2, 18), EndDate = new DateTime(2026, 3, 11), Duration = 16, Progress = 100, PlannedBudget = 2500000m, ActualCost = 2100000m },
                    new() { TaskID = 12, ParentID = 11, TaskName = "Cell manufacturing area", StartDate = new DateTime(2026, 1, 9), EndDate = new DateTime(2026, 1, 11), Duration = 3, Progress = 100, PlannedBudget = 700000m, ActualCost = 650000m },
                    new() { TaskID = 13, ParentID = 11, TaskName = "Battery pack assembly line", StartDate = new DateTime(2026, 2, 23), EndDate = new DateTime(2026, 2, 27), Duration = 5, Progress = 100, PlannedBudget = 800000m, ActualCost = 700000m, Predecessor = "12FS" },
                    new() { TaskID = 14, ParentID = 11, TaskName = "Thermal testing lab", StartDate = new DateTime(2026, 2, 28), EndDate = new DateTime(2026, 3, 4), Duration = 3, Progress = 100, PlannedBudget = 500000m, ActualCost = 380000m, Predecessor = "13FS" },
                    new() { TaskID = 15, ParentID = 11, TaskName = "Quality validation center", StartDate = new DateTime(2026, 3, 5), EndDate = new DateTime(2026, 3, 11), Duration = 5, Progress = 100, PlannedBudget = 500000m, ActualCost = 370000m, Predecessor = "14FS" },

                    new() { TaskID = 16, TaskName = "Vehicle assembly line setup", StartDate = new DateTime(2026, 3, 12), EndDate = new DateTime(2026, 4, 1), Duration = 15, Progress = 45, PlannedBudget = 2800000m, ActualCost = 2300000m },
                    new() { TaskID = 17, ParentID = 16, TaskName = "Equipment procurement", StartDate = new DateTime(2026, 1, 19), EndDate = new DateTime(2026, 1, 21), Duration = 3, Progress = 100, PlannedBudget = 750000m, ActualCost = 700000m },
                    new() { TaskID = 18, ParentID = 16, TaskName = "Robotic arm installation", StartDate = new DateTime(2026, 3, 17), EndDate = new DateTime(2026, 3, 21), Duration = 5, Progress = 70, PlannedBudget = 650000m, ActualCost = 550000m, Predecessor = "17FS" },
                    new() { TaskID = 19, ParentID = 16, TaskName = "Conveyor system integration", StartDate = new DateTime(2026, 3, 22), EndDate = new DateTime(2026, 3, 26), Duration = 5, Progress = 50, PlannedBudget = 500000m, ActualCost = 420000m, Predecessor = "18FS" },
                    new() { TaskID = 20, ParentID = 16, TaskName = "Paint shop setup", StartDate = new DateTime(2026, 3, 27), EndDate = new DateTime(2026, 3, 29), Duration = 3, Progress = 20, PlannedBudget = 450000m, ActualCost = 300000m, Predecessor = "19FS" },
                    new() { TaskID = 21, ParentID = 16, TaskName = "Calibration & dry run", StartDate = new DateTime(2026, 3, 30), EndDate = new DateTime(2026, 4, 1), Duration = 3, Progress = 10, PlannedBudget = 450000m, ActualCost = 330000m, Predecessor = "20FS" },

                    new() { TaskID = 22, TaskName = "Workforce onboarding", StartDate = new DateTime(2026, 4, 2), EndDate = new DateTime(2026, 4, 22), Duration = 15, Progress = 60, PlannedBudget = 700000m, ActualCost = 600000m },
                    new() { TaskID = 23, ParentID = 22, TaskName = "Recruitment & technical training", StartDate = new DateTime(2026, 1, 28), EndDate = new DateTime(2026, 2, 5), Duration = 7, Progress = 70, PlannedBudget = 400000m, ActualCost = 340000m },
                    new() { TaskID = 24, ParentID = 22, TaskName = "Production line certification", StartDate = new DateTime(2026, 4, 13), EndDate = new DateTime(2026, 4, 22), Duration = 8, Progress = 50, PlannedBudget = 300000m, ActualCost = 260000m, Predecessor = "23FS" }
                };
            }
        }
    }
}
 