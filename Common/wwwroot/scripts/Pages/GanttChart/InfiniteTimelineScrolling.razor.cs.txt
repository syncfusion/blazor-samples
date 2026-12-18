using System.Collections.Generic;
using System.Threading.Tasks;
using BlazorDemos.Pages.GanttChart.Data;
using Syncfusion.Blazor.Gantt;

namespace BlazorDemos.Pages.GanttChart
{
    public sealed partial class InfiniteTimelineScrolling
    {
        internal SfGantt<RoadmapTaskData>? GanttInstance { get; set; }
        internal List<RoadmapTaskData> TaskCollection { get; set; } = new List<RoadmapTaskData>();

        /// <summary>
        /// Initializes the Infinite Timeline Scrolling sample with the multi-year project roadmap dataset.
        /// </summary>
        protected override async Task OnInitializedAsync()
        {
            TaskCollection = new List<RoadmapTaskData>(InfiniteTimelineScrollingData.ProjectRoadmap);
            await Task.CompletedTask.ConfigureAwait(true);
        }
    }
}
