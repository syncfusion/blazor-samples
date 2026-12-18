using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BlazorDemos.Pages.GanttChart.Data;
using Syncfusion.Blazor.Gantt;

namespace BlazorDemos.Pages.GanttChart
{
    public sealed partial class SerialNumberColumn
    {
        internal SfGantt<SerialNumberColumnData.TaskData>? GanttInstance { get; set; }
        internal List<SerialNumberColumnData.TaskData>? TaskCollection { get; set; } = new List<SerialNumberColumnData.TaskData>();
        private readonly List<string> _toolbarItems = new() { "Add", "Edit", "Update", "Delete", "Cancel", "ExpandAll", "CollapseAll" };
        public IReadOnlyList<string> ToolbarItems => _toolbarItems;

        protected override async Task OnInitializedAsync()
        {
            this.TaskCollection = SerialNumberColumnData.SerialNumberColumnRecord();
            await Task.CompletedTask.ConfigureAwait(true);
        }
    }
}
