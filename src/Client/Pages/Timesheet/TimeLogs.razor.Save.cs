namespace Client.Pages.Timesheet
{
    public partial class TimeLogs
    {
        public async Task SaveClockIn()
        {
            await this.timelogService.ClockIn();
            await this.GetTimeLog();
        }

        public async Task SaveClockOut()
        {
            await this.timelogService.ClockOut((int)this.Logs.TimeLogID, this.Logs.IsOvertime);
            await this.GetTimeLog();
        }
    }
}
