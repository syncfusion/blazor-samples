using System;
using System.Collections.Generic;

namespace BlazorDemos.Pages.GanttChart.Data
{
    internal static class AdvancedSchedulingData
    {
        internal sealed class TaskData
        {
            public int TaskId { get; set; }
            public string TaskName { get; set; } = string.Empty;
            public string CalendarProfile { get; set; } = string.Empty;
            public DateTime StartDate { get; set; }
            public string Duration { get; set; } = string.Empty;
            public string Predecessor { get; set; } = string.Empty;
            public int? ParentId { get; set; }
            public int Progress { get; set; }
        }

        internal static List<TaskData> GetRecords()
        {
            return new List<TaskData>
            {
                new TaskData { TaskId = 1, TaskName = "PLO Kickoff", StartDate = new DateTime(2026, 7, 5), Duration = "7", Progress = 80 },
                new TaskData { TaskId = 2, TaskName = "PLO Charter sign-off", StartDate = new DateTime(2026, 7, 5), Duration = "4", ParentId = 1, Progress = 100 },
                new TaskData { TaskId = 3, TaskName = "Stakeholder mapping", CalendarProfile = "Steering-committee", StartDate = new DateTime(2026, 7, 5), Duration = "4", ParentId = 1, Progress = 80 },
                new TaskData { TaskId = 4, TaskName = "Initial risk register", CalendarProfile = "Compliance-audit", StartDate = new DateTime(2026, 7, 6), Duration = "4", ParentId = 1, Progress = 60 },
                new TaskData { TaskId = 5, TaskName = "Architecture Review", StartDate = new DateTime(2026, 7, 13), Duration = "8", Progress = 52 },
                new TaskData { TaskId = 6, TaskName = "Solution architecture draft", CalendarProfile = "Tech-review", StartDate = new DateTime(2026, 7, 13), Duration = "3", ParentId = 5, Progress = 70 },
                new TaskData { TaskId = 7, TaskName = "Technical review board", CalendarProfile = "Tech-review", StartDate = new DateTime(2026, 7, 20), Duration = "2", Predecessor = "6FS", ParentId = 5, Progress = 50 },
                new TaskData { TaskId = 8, TaskName = "Architecture sign-off", CalendarProfile = "Steering-committee", StartDate = new DateTime(2026, 7, 20), Duration = "2", ParentId = 5, Progress = 30 },
                new TaskData { TaskId = 9, TaskName = "Compliance & Audit", StartDate = new DateTime(2026, 7, 15), Duration = "9", Progress = 39 },
                new TaskData { TaskId = 10, TaskName = "Audit readiness checklist", CalendarProfile = "Compliance-audit", StartDate = new DateTime(2026, 7, 15), Duration = "3", ParentId = 9, Progress = 65 },
                new TaskData { TaskId = 11, TaskName = "Internal compliance walkthrough", CalendarProfile = "Compliance-audit", StartDate = new DateTime(2026, 7, 20), Duration = "4", Predecessor = "10FS", ParentId = 9, Progress = 40 },
                new TaskData { TaskId = 12, TaskName = "External auditor session", CalendarProfile = "Compliance-audit", StartDate = new DateTime(2026, 7, 24), Duration = "2", Predecessor = "11FS", ParentId = 9 }
            };
        }

        internal static List<(DateTime From, DateTime To, string Label)> GetHolidays()
        {
            return new List<(DateTime, DateTime, string)>
            {
                (new DateTime(2026, 7, 6), new DateTime(2026, 7, 6), "Company Foundation Day"),
                (new DateTime(2026, 7, 9), new DateTime(2026, 7, 10), "Compliance Blackout"),
                (new DateTime(2026, 7, 16), new DateTime(2026, 7, 17), "Architecture Review Freeze"),
                (new DateTime(2026, 7, 22), new DateTime(2026, 7, 22), "Board Offsite")
            };
        }
    }
}
