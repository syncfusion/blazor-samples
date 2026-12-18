using System;
using System.Collections.Generic;

namespace BlazorDemos.Pages.GanttChart.Data
{
    internal sealed class RoadmapTaskData
    {
        public int TaskId { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Duration { get; set; }
        public int Progress { get; set; }
        public string? Predecessor { get; set; }
        public int? ParentId { get; set; }
        public string Owner { get; set; } = string.Empty;
        public string Team { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Phase { get; set; } = string.Empty;
    }

    public static class InfiniteTimelineScrollingData
    {
        internal static IReadOnlyList<RoadmapTaskData> ProjectRoadmap => new List<RoadmapTaskData>()
        {
            // Phase 1: Discovery & Strategy (Q1-Q2 2024)
            new RoadmapTaskData { TaskId = 1, TaskName = "Discovery & Strategy", StartDate = new DateTime(2024, 1, 8), EndDate = new DateTime(2024, 6, 28), Duration = "150", Progress = 100, Phase = "Discovery" },
            new RoadmapTaskData { TaskId = 2, TaskName = "Market & competitor research", StartDate = new DateTime(2024, 1, 8), EndDate = new DateTime(2024, 2, 29), Duration = "38", Progress = 100, ParentId = 1, Owner = "Priya Anand", Team = "Strategy", Status = "Completed" },
            new RoadmapTaskData { TaskId = 3, TaskName = "Customer interviews", StartDate = new DateTime(2024, 1, 22), EndDate = new DateTime(2024, 3, 8), Duration = "34", Progress = 100, ParentId = 1, Predecessor = "2", Owner = "Marcus Lee", Team = "Research", Status = "Completed" },
            new RoadmapTaskData { TaskId = 4, TaskName = "Business case & ROI model", StartDate = new DateTime(2024, 3, 11), EndDate = new DateTime(2024, 4, 19), Duration = "29", Progress = 100, ParentId = 1, Predecessor = "3", Owner = "Priya Anand", Team = "Strategy", Status = "Completed" },
            new RoadmapTaskData { TaskId = 5, TaskName = "Roadmap sign-off", StartDate = new DateTime(2024, 4, 22), EndDate = new DateTime(2024, 5, 3), Duration = "10", Progress = 100, ParentId = 1, Predecessor = "4", Owner = "Priya Anand", Team = "Strategy", Status = "Completed" },
            new RoadmapTaskData { TaskId = 6, TaskName = "Stakeholder kickoff", StartDate = new DateTime(2024, 5, 6), EndDate = new DateTime(2024, 6, 28), Duration = "39", Progress = 100, ParentId = 1, Predecessor = "5", Owner = "David Okafor", Team = "PMO", Status = "Completed" },

            // Phase 2: Architecture & Design (Q2-Q4 2024)
            new RoadmapTaskData { TaskId = 7, TaskName = "Architecture & Design", StartDate = new DateTime(2024, 5, 13), EndDate = new DateTime(2024, 11, 29), Duration = "148", Progress = 100, Predecessor = "5", Phase = "Design" },
            new RoadmapTaskData { TaskId = 8, TaskName = "Solution architecture", StartDate = new DateTime(2024, 5, 13), EndDate = new DateTime(2024, 7, 26), Duration = "55", Progress = 100, ParentId = 7, Owner = "Hannah Becker", Team = "Architecture", Status = "Completed" },
            new RoadmapTaskData { TaskId = 9, TaskName = "Cloud infrastructure plan", StartDate = new DateTime(2024, 6, 3), EndDate = new DateTime(2024, 7, 19), Duration = "35", Progress = 100, ParentId = 7, Predecessor = "8", Owner = "Tomasz Nowak", Team = "DevOps", Status = "Completed" },
            new RoadmapTaskData { TaskId = 10, TaskName = "Security & compliance review", StartDate = new DateTime(2024, 7, 1), EndDate = new DateTime(2024, 8, 30), Duration = "44", Progress = 100, ParentId = 7, Predecessor = "9", Owner = "Aisha Bello", Team = "Security", Status = "Completed" },
            new RoadmapTaskData { TaskId = 11, TaskName = "UX research & journey mapping", StartDate = new DateTime(2024, 6, 17), EndDate = new DateTime(2024, 8, 16), Duration = "45", Progress = 100, ParentId = 7, Predecessor = "8", Owner = "Linnea Strom", Team = "Design", Status = "Completed" },
            new RoadmapTaskData { TaskId = 12, TaskName = "Visual design system", StartDate = new DateTime(2024, 8, 19), EndDate = new DateTime(2024, 10, 25), Duration = "50", Progress = 100, ParentId = 7, Predecessor = "11", Owner = "Carlos Mendez", Team = "Design", Status = "Completed" },
            new RoadmapTaskData { TaskId = 13, TaskName = "Prototype validation", StartDate = new DateTime(2024, 10, 28), EndDate = new DateTime(2024, 11, 29), Duration = "25", Progress = 100, ParentId = 7, Predecessor = "12", Owner = "Linnea Strom", Team = "Design", Status = "Completed" },

            // Phase 3: Foundation Build (Q3 2024 - Q1 2025)
            new RoadmapTaskData { TaskId = 14, TaskName = "Foundation Build", StartDate = new DateTime(2024, 8, 12), EndDate = new DateTime(2025, 3, 28), Duration = "165", Progress = 100, Predecessor = "8", Phase = "Foundation" },
            new RoadmapTaskData { TaskId = 15, TaskName = "DevOps pipeline setup", StartDate = new DateTime(2024, 8, 12), EndDate = new DateTime(2024, 10, 4), Duration = "40", Progress = 100, ParentId = 14, Owner = "Tomasz Nowak", Team = "DevOps", Status = "Completed" },
            new RoadmapTaskData { TaskId = 16, TaskName = "Identity & access management", StartDate = new DateTime(2024, 9, 2), EndDate = new DateTime(2024, 11, 15), Duration = "55", Progress = 100, ParentId = 14, Predecessor = "15", Owner = "Aisha Bello", Team = "Security", Status = "Completed" },
            new RoadmapTaskData { TaskId = 17, TaskName = "Core data platform", StartDate = new DateTime(2024, 10, 7), EndDate = new DateTime(2025, 1, 31), Duration = "85", Progress = 100, ParentId = 14, Predecessor = "16", Owner = "Ravi Subramanian", Team = "Platform", Status = "Completed" },
            new RoadmapTaskData { TaskId = 18, TaskName = "Shared service APIs", StartDate = new DateTime(2024, 11, 18), EndDate = new DateTime(2025, 2, 28), Duration = "80", Progress = 100, ParentId = 14, Predecessor = "17", Owner = "Mei Tanaka", Team = "Platform", Status = "Completed" },
            new RoadmapTaskData { TaskId = 19, TaskName = "Foundation release v0.1", StartDate = new DateTime(2025, 3, 3), EndDate = new DateTime(2025, 3, 28), Duration = "20", Progress = 100, ParentId = 14, Predecessor = "18", Owner = "Hannah Becker", Team = "Architecture", Status = "Completed" },

            // Phase 4: Core Feature Development (Q1-Q4 2025)
            new RoadmapTaskData { TaskId = 20, TaskName = "Core Feature Development", StartDate = new DateTime(2025, 1, 13), EndDate = new DateTime(2025, 12, 19), Duration = "244", Progress = 85, Predecessor = "19", Phase = "Development" },
            new RoadmapTaskData { TaskId = 21, TaskName = "Workspace & collaboration", StartDate = new DateTime(2025, 1, 13), EndDate = new DateTime(2025, 5, 9), Duration = "86", Progress = 100, ParentId = 20, Owner = "Sara Holmqvist", Team = "Web", Status = "Completed" },
            new RoadmapTaskData { TaskId = 22, TaskName = "Document management", StartDate = new DateTime(2025, 3, 3), EndDate = new DateTime(2025, 6, 27), Duration = "86", Progress = 100, ParentId = 20, Predecessor = "21", Owner = "James Whitaker", Team = "Web", Status = "Completed" },
            new RoadmapTaskData { TaskId = 23, TaskName = "Workflow automation", StartDate = new DateTime(2025, 4, 14), EndDate = new DateTime(2025, 8, 22), Duration = "94", Progress = 90, ParentId = 20, Predecessor = "22", Owner = "Felix Bauer", Team = "Backend", Status = "On Track" },
            new RoadmapTaskData { TaskId = 24, TaskName = "Reporting & analytics", StartDate = new DateTime(2025, 6, 2), EndDate = new DateTime(2025, 10, 3), Duration = "90", Progress = 80, ParentId = 20, Predecessor = "23", Owner = "Yuki Nakamura", Team = "Data", Status = "On Track" },
            new RoadmapTaskData { TaskId = 25, TaskName = "Mobile companion app", StartDate = new DateTime(2025, 5, 12), EndDate = new DateTime(2025, 11, 14), Duration = "135", Progress = 75, ParentId = 20, Predecessor = "22", Owner = "Olivia Carter", Team = "Mobile", Status = "On Track" },
            new RoadmapTaskData { TaskId = 26, TaskName = "Integrations marketplace", StartDate = new DateTime(2025, 7, 21), EndDate = new DateTime(2025, 12, 19), Duration = "110", Progress = 60, ParentId = 20, Predecessor = "24", Owner = "Daniel Park", Team = "Platform", Status = "At Risk" },
            new RoadmapTaskData { TaskId = 27, TaskName = "Feature freeze for testing", StartDate = new DateTime(2025, 12, 1), EndDate = new DateTime(2025, 12, 19), Duration = "15", Progress = 0, ParentId = 20, Predecessor = "25,26", Owner = "David Okafor", Team = "PMO", Status = "Not Started" },

            // Phase 5: Integration & Testing (Q3 2025 - Q2 2026)
            new RoadmapTaskData { TaskId = 28, TaskName = "Integration & Testing", StartDate = new DateTime(2025, 9, 22), EndDate = new DateTime(2026, 6, 26), Duration = "199", Predecessor = "23", Phase = "Quality" },
            new RoadmapTaskData { TaskId = 29, TaskName = "Test strategy & planning", StartDate = new DateTime(2025, 9, 22), EndDate = new DateTime(2025, 10, 31), Duration = "30", Progress = 100, ParentId = 28, Owner = "Ines Carvalho", Team = "QA", Status = "Completed" },
            new RoadmapTaskData { TaskId = 30, TaskName = "Automated test coverage", StartDate = new DateTime(2025, 10, 6), EndDate = new DateTime(2026, 1, 30), Duration = "85", Progress = 70, ParentId = 28, Predecessor = "29", Owner = "Ines Carvalho", Team = "QA", Status = "On Track" },
            new RoadmapTaskData { TaskId = 31, TaskName = "Performance & load testing", StartDate = new DateTime(2026, 1, 5), EndDate = new DateTime(2026, 3, 27), Duration = "60", Progress = 40, ParentId = 28, Predecessor = "30", Owner = "Ravi Subramanian", Team = "Platform", Status = "On Track" },
            new RoadmapTaskData { TaskId = 32, TaskName = "Security penetration testing", StartDate = new DateTime(2026, 2, 9), EndDate = new DateTime(2026, 4, 17), Duration = "50", Progress = 25, ParentId = 28, Predecessor = "31", Owner = "Aisha Bello", Team = "Security", Status = "On Track" },
            new RoadmapTaskData { TaskId = 33, TaskName = "Accessibility audit", StartDate = new DateTime(2026, 4, 6), EndDate = new DateTime(2026, 5, 15), Duration = "30", Progress = 0, ParentId = 28, Predecessor = "32", Owner = "Carlos Mendez", Team = "Design", Status = "Not Started" },
            new RoadmapTaskData { TaskId = 34, TaskName = "Release candidate build", StartDate = new DateTime(2026, 5, 18), EndDate = new DateTime(2026, 6, 26), Duration = "30", Progress = 0, ParentId = 28, Predecessor = "33", Owner = "Tomasz Nowak", Team = "DevOps", Status = "Not Started" },

            // Phase 6: Beta Program (Q1-Q4 2026)
            new RoadmapTaskData { TaskId = 35, TaskName = "Beta Program", StartDate = new DateTime(2026, 2, 16), EndDate = new DateTime(2026, 10, 30), Duration = "185", Predecessor = "30", Phase = "Beta" },
            new RoadmapTaskData { TaskId = 36, TaskName = "Beta partner recruitment", StartDate = new DateTime(2026, 2, 16), EndDate = new DateTime(2026, 4, 10), Duration = "40", Progress = 50, ParentId = 35, Owner = "Priya Anand", Team = "Strategy", Status = "On Track" },
            new RoadmapTaskData { TaskId = 37, TaskName = "Closed beta release", StartDate = new DateTime(2026, 4, 13), EndDate = new DateTime(2026, 6, 5), Duration = "40", Progress = 20, ParentId = 35, Predecessor = "36", Owner = "Tomasz Nowak", Team = "DevOps", Status = "On Track" },
            new RoadmapTaskData { TaskId = 38, TaskName = "Feedback collection & triage", StartDate = new DateTime(2026, 4, 20), EndDate = new DateTime(2026, 8, 21), Duration = "90", Progress = 0, ParentId = 35, Predecessor = "37", Owner = "Marcus Lee", Team = "Research", Status = "Not Started" },
            new RoadmapTaskData { TaskId = 39, TaskName = "Open beta expansion", StartDate = new DateTime(2026, 7, 6), EndDate = new DateTime(2026, 10, 9), Duration = "70", Progress = 0, ParentId = 35, Predecessor = "37", Owner = "Priya Anand", Team = "Strategy", Status = "Not Started" },
            new RoadmapTaskData { TaskId = 40, TaskName = "Beta program retrospective", StartDate = new DateTime(2026, 10, 12), EndDate = new DateTime(2026, 10, 30), Duration = "15", Progress = 0, ParentId = 35, Predecessor = "38,39", Owner = "David Okafor", Team = "PMO", Status = "Not Started" },

            // Phase 7: General Availability Launch (Q3-Q4 2026)
            new RoadmapTaskData { TaskId = 41, TaskName = "General Availability", StartDate = new DateTime(2026, 7, 13), EndDate = new DateTime(2026, 12, 18), Duration = "115", Predecessor = "39", Phase = "Launch" },
            new RoadmapTaskData { TaskId = 42, TaskName = "GA release engineering", StartDate = new DateTime(2026, 7, 13), EndDate = new DateTime(2026, 10, 2), Duration = "60", Progress = 0, ParentId = 41, Owner = "Tomasz Nowak", Team = "DevOps", Status = "Not Started" },
            new RoadmapTaskData { TaskId = 43, TaskName = "Launch readiness review", StartDate = new DateTime(2026, 9, 14), EndDate = new DateTime(2026, 10, 16), Duration = "25", Progress = 0, ParentId = 41, Predecessor = "42", Owner = "David Okafor", Team = "PMO", Status = "Not Started" },
            new RoadmapTaskData { TaskId = 44, TaskName = "Sales enablement & training", StartDate = new DateTime(2026, 8, 17), EndDate = new DateTime(2026, 11, 20), Duration = "70", Progress = 0, ParentId = 41, Predecessor = "42", Owner = "Priya Anand", Team = "Strategy", Status = "Not Started" },
            new RoadmapTaskData { TaskId = 45, TaskName = "Marketing campaign", StartDate = new DateTime(2026, 9, 21), EndDate = new DateTime(2026, 12, 11), Duration = "60", Progress = 0, ParentId = 41, Predecessor = "43", Owner = "Olivia Carter", Team = "Marketing", Status = "Not Started" },
            new RoadmapTaskData { TaskId = 46, TaskName = "GA launch day", StartDate = new DateTime(2026, 12, 14), EndDate = new DateTime(2026, 12, 18), Duration = "5", Progress = 0, ParentId = 41, Predecessor = "43,44,45", Owner = "David Okafor", Team = "PMO", Status = "Not Started" },

            // Phase 8: Post-Launch Optimization (Q4 2026 - Q3 2027)
            new RoadmapTaskData { TaskId = 47, TaskName = "Post-Launch Optimization", StartDate = new DateTime(2026, 12, 21), EndDate = new DateTime(2027, 9, 24), Duration = "200", Predecessor = "46", Phase = "Optimize" },
            new RoadmapTaskData { TaskId = 48, TaskName = "Customer success onboarding", StartDate = new DateTime(2026, 12, 21), EndDate = new DateTime(2027, 4, 16), Duration = "85", Progress = 0, ParentId = 47, Owner = "Marcus Lee", Team = "Research", Status = "Not Started" },
            new RoadmapTaskData { TaskId = 49, TaskName = "Adoption analytics & insights", StartDate = new DateTime(2027, 1, 11), EndDate = new DateTime(2027, 5, 21), Duration = "95", Progress = 0, ParentId = 47, Predecessor = "48", Owner = "Yuki Nakamura", Team = "Data", Status = "Not Started" },
            new RoadmapTaskData { TaskId = 50, TaskName = "Performance optimization", StartDate = new DateTime(2027, 3, 8), EndDate = new DateTime(2027, 7, 9), Duration = "90", Progress = 0, ParentId = 47, Predecessor = "49", Owner = "Ravi Subramanian", Team = "Platform", Status = "Not Started" },
            new RoadmapTaskData { TaskId = 51, TaskName = "Customer feedback iteration 1", StartDate = new DateTime(2027, 5, 3), EndDate = new DateTime(2027, 9, 24), Duration = "105", Progress = 0, ParentId = 47, Predecessor = "50", Owner = "Sara Holmqvist", Team = "Web", Status = "Not Started" },

            // Phase 9: Maintenance & Iteration (Q3 2027 onward)
            new RoadmapTaskData { TaskId = 52, TaskName = "Maintenance & Iteration", StartDate = new DateTime(2027, 5, 17), EndDate = new DateTime(2027, 12, 30), Duration = "165", Predecessor = "50", Phase = "Sustain" },
            new RoadmapTaskData { TaskId = 53, TaskName = "Service level monitoring", StartDate = new DateTime(2027, 5, 17), EndDate = new DateTime(2027, 12, 30), Duration = "165", Progress = 0, ParentId = 52, Owner = "Tomasz Nowak", Team = "DevOps", Status = "Not Started" },
            new RoadmapTaskData { TaskId = 54, TaskName = "Quarterly feature releases", StartDate = new DateTime(2027, 6, 14), EndDate = new DateTime(2027, 12, 23), Duration = "140", Progress = 0, ParentId = 52, Predecessor = "51", Owner = "Felix Bauer", Team = "Backend", Status = "Not Started" },
            new RoadmapTaskData { TaskId = 55, TaskName = "Annual planning", StartDate = new DateTime(2027, 11, 1), EndDate = new DateTime(2027, 12, 30), Duration = "45", Progress = 0, ParentId = 52, Predecessor = "53,54", Owner = "David Okafor", Team = "PMO", Status = "Not Started" }
        };
    }
}
