namespace Client.Pages.Dashboard
{
    public partial class Homepage : IDisposable
    {
        public void Dispose()
        {
            this.UnregisterFluxorStateChanges();
        }
    }
}
