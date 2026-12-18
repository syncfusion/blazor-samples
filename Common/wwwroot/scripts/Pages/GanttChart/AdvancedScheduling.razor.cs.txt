using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BlazorDemos.Pages.GanttChart.Data;
using Syncfusion.Blazor.Gantt;

namespace BlazorDemos.Pages.GanttChart
{
    public sealed partial class AdvancedScheduling
    {
        private static readonly string[] ToolbarItems =
        {
            "Add", "Edit", "Update", "Delete", "Cancel", "ExpandAll", "CollapseAll",
            "Search", "PrevTimeSpan", "NextTimeSpan"
        };

        private readonly DateTime ProjectStart = new DateTime(2026, 7, 1);
        private readonly DateTime ProjectEnd = new DateTime(2026, 8, 31);

        internal SfGantt<AdvancedSchedulingData.TaskData>? GanttInstance { get; set; }
        internal List<AdvancedSchedulingData.TaskData> TaskCollection { get; set; } = new List<AdvancedSchedulingData.TaskData>();
        internal IReadOnlyList<(DateTime From, DateTime To, string Label)> HolidayCollection { get; set; } =
            Array.Empty<(DateTime, DateTime, string)>();
        private double HoursPerDay { get; set; } = 8;
        private double HoursInput { get; set; } = 8;
        private string HoursWarning { get; set; } = string.Empty;

        private void OnHoursInputChanged(Syncfusion.Blazor.Inputs.ChangeEventArgs<double> args)
        {
            HoursInput = args.Value;
            HoursWarning = IsValidHours(HoursInput) ? string.Empty : "Hours per day value must be greater than 1 and less than 24.";
        }

        private void UpdateHoursPerDay()
        {
            if (!IsValidHours(HoursInput))
            {
                HoursWarning = "Hours per day value must be greater than 1 and less than 24.";
                return;
            }

            HoursPerDay = HoursInput;
            HoursWarning = string.Empty;
        }

        private static bool IsValidHours(double hours)
        {
            return !double.IsNaN(hours) && !double.IsInfinity(hours) && hours > 1 && hours <= 24;
        }

    }
}
