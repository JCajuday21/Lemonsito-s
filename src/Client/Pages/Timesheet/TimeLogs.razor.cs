using AntDesign;
using Client.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Shared.Model;

namespace Client.Pages.Timesheet
{
    public partial class TimeLogs
    {
        [Inject]
        public TimeLogsService timelogService {  get; set; }

        [Inject]
        public IJSRuntime jSRuntime { get; set; } = default!;

        TimeLog? Logs { get; set; }
        DateTime? datetime { get; set; }
        string dateToday{ get { return this.datetime?.ToString("yyyy-MM-dd") ?? ""; } }

        public bool IsShowClockOut => this.Logs != null && this.Logs.ClockOut is null; 
        public bool IsShowClockIn => this.Logs is null;

        public string ClockInTime = "--/--";
        public string ClockOutTime = "--/--";

        public bool _visible = false;
        string _action { get; set; } = "";
        string _time { get; set; } = "";
        string _modalTitle { get; set; } = "";

        bool _isConfirmLoading { get; set; } = false;

        bool isPageLoading { get; set; } = false;
    }
}
