using System;
using System.Collections.Generic;

namespace BlazorDemos.Pages.GanttChart.Data
{
    internal sealed class SerialNumberColumnData
    {
        public sealed class TaskData
        {
            public int TaskId { get; set; }
            public string? TaskName { get; set; }
            public DateTime StartDate { get; set; }
            public DateTime? EndDate { get; set; }
            public string? Duration { get; set; }
            public int Progress { get; set; }
            public int? ParentId { get; set; }
            public string? Predecessor { get; set; }
        }

        /// <summary>
        /// Generates and returns a collection of hierarchical Gantt task data.
        /// </summary>
        public static List<TaskData> SerialNumberColumnRecord()
        {
            return new List<TaskData>()
            {
                new TaskData { TaskId = 1137, TaskName = "Pre-joining activities" },
                new TaskData { TaskId = 1148, TaskName = "Offer acceptance", StartDate = new DateTime(2025, 4, 1), Duration = "3", Progress = 100, ParentId = 1137 },
                new TaskData { TaskId = 1159, TaskName = "Background verification", StartDate = new DateTime(2025, 4, 4), Duration = "2", Progress = 100, ParentId = 1137, Predecessor = "1148FS" },
                new TaskData { TaskId = 1170, TaskName = "Document collection", StartDate = new DateTime(2025, 4, 8), Duration = "3", Progress = 100, ParentId = 1137, Predecessor = "1159FS" },
                new TaskData { TaskId = 1181, TaskName = "Joining confirmation", StartDate = new DateTime(2025, 4, 11), Duration = "2", Progress = 100, ParentId = 1137, Predecessor = "1170FS" },
                new TaskData { TaskId = 1822, TaskName = "IT and workspace setup" },
                new TaskData { TaskId = 1833, TaskName = "Create employee account", StartDate = new DateTime(2025, 4, 15), Duration = "3", Progress = 100, ParentId = 1822, Predecessor = "1181FS" },
                new TaskData { TaskId = 1844, TaskName = "Configure email access", StartDate = new DateTime(2025, 4, 18), Duration = "2", Progress = 100, ParentId = 1822, Predecessor = "1833FS" },
                new TaskData { TaskId = 1855, TaskName = "Provision development tools", StartDate = new DateTime(2025, 4, 22), Duration = "3", Progress = 80, ParentId = 1822, Predecessor = "1844FS" },
                new TaskData { TaskId = 1866, TaskName = "Allocate laptop", StartDate = new DateTime(2025, 4, 25), Duration = "2", Progress = 100, ParentId = 1822, Predecessor = "1855FS" },
                new TaskData { TaskId = 1877, TaskName = "Workspace preparation", StartDate = new DateTime(2025, 4, 29), Duration = "3", Progress = 60, ParentId = 1822, Predecessor = "1866FS" },
                new TaskData { TaskId = 2644, TaskName = "Orientation program" },
                new TaskData { TaskId = 2655, TaskName = "HR orientation", StartDate = new DateTime(2025, 5, 2), Duration = "3", Progress = 100, ParentId = 2644, Predecessor = "1877FS" },
                new TaskData { TaskId = 2666, TaskName = "Company policy review", StartDate = new DateTime(2025, 5, 7), Duration = "2", Progress = 90, ParentId = 2644, Predecessor = "2655FS" },
                new TaskData { TaskId = 2677, TaskName = "Security awareness training", StartDate = new DateTime(2025, 5, 9), Duration = "3", Progress = 75, ParentId = 2644, Predecessor = "2666FS" },
                new TaskData { TaskId = 2688, TaskName = "Benefits enrollment", StartDate = new DateTime(2025, 5, 14), Duration = "2", Progress = 65, ParentId = 2644, Predecessor = "2677FS" },
                new TaskData { TaskId = 3329, TaskName = "Team integration" },
                new TaskData { TaskId = 3340, TaskName = "Manager introduction", StartDate = new DateTime(2025, 5, 16), Duration = "3", Progress = 50, ParentId = 3329, Predecessor = "2688FS" },
                new TaskData { TaskId = 3351, TaskName = "Team introduction", StartDate = new DateTime(2025, 5, 21), Duration = "2", Progress = 70, ParentId = 3329, Predecessor = "3340FS" },
                new TaskData { TaskId = 3362, TaskName = "Project overview session", StartDate = new DateTime(2025, 5, 23), Duration = "3", Progress = 40, ParentId = 3329, Predecessor = "3351FS" },
                new TaskData { TaskId = 3373, TaskName = "Role expectations discussion", StartDate = new DateTime(2025, 5, 28), Duration = "2", Progress = 30, ParentId = 3329, Predecessor = "3362FS" },
                new TaskData { TaskId = 4014, TaskName = "Job training" },
                new TaskData { TaskId = 4025, TaskName = "Product training", StartDate = new DateTime(2025, 5, 30), Duration = "3", Progress = 25, ParentId = 4014, Predecessor = "3373FS" },
                new TaskData { TaskId = 4036, TaskName = "Application access training", StartDate = new DateTime(2025, 6, 4), Duration = "2", Progress = 15, ParentId = 4014, Predecessor = "4025FS" },
                new TaskData { TaskId = 4047, TaskName = "Process training", StartDate = new DateTime(2025, 6, 6), Duration = "3", Progress = 10, ParentId = 4014, Predecessor = "4036FS" },
                new TaskData { TaskId = 4058, TaskName = "Initial task assignment", StartDate = new DateTime(2025, 6, 11), Duration = "2", Progress = 0, ParentId = 4014, Predecessor = "4047FS" },
                new TaskData { TaskId = 4699, TaskName = "Completion and review" },
                new TaskData { TaskId = 4710, TaskName = "First week feedback", StartDate = new DateTime(2025, 6, 13), Duration = "3", Progress = 0, ParentId = 4699, Predecessor = "4058FS" },
                new TaskData { TaskId = 4721, TaskName = "Training completion review", StartDate = new DateTime(2025, 6, 18), Duration = "2", Progress = 0, ParentId = 4699, Predecessor = "4710FS" },
                new TaskData { TaskId = 4732, TaskName = "Probation goal setup", StartDate = new DateTime(2025, 6, 20), Duration = "3", Progress = 0, ParentId = 4699, Predecessor = "4721FS" },
                new TaskData { TaskId = 4743, TaskName = "Onboarding closure", StartDate = new DateTime(2025, 6, 25), Duration = "2", Progress = 0, ParentId = 4699, Predecessor = "4732FS" },
            };
        }
    }
}
