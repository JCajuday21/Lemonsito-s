namespace Client.Pages.Timesheet
{
    public partial class TimeLogs
    {
        protected override async Task OnInitializedAsync()
        {
            this.isPageLoading = true;
            await this.GetSystemTimeAndDate();
            await this.GetTimeLog();
            this.isPageLoading = false;
        }

        public async Task GetTimeLog()
        {
            this.Logs = await this.timelogService.GetClockIn();

            this.EvaluateTimeloginMinutes();
        }

        public async Task GetSystemTimeAndDate()
        {
            this.datetime = await this.timelogService.GetSystemDate();
        }

        public void EvaluateTimeloginMinutes()
        {
            if (this.Logs is null)
                return;

            //this.ClockInTime = TimeOnly.FromDateTime(this.Logs.ClockIn.Value.DateTime).ToString();
            this.ClockInTime = this.Logs.ClockIn.Value.ToString("hh:mm tt");

            if (this.Logs.ClockOut is null)
                return;

            this.ClockOutTime = this.Logs.ClockOut.Value.ToString("hh:mm tt");
        }
    }
}
