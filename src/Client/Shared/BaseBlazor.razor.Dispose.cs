namespace Client.Shared
{
    public partial class BaseBlazor : IDisposable
    {
        public void Dispose()
        {
            this.UnregisterFluxorStateChanges();
        }
    }
}
