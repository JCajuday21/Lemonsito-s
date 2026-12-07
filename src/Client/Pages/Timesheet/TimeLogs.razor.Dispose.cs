namespace Client.Pages.Timesheet
{
    public partial class TimeLogs : IDisposable
    {
        public void Dispose()
        {
            this.UnregisterFluxorStateChanges();
        }
    }
}
