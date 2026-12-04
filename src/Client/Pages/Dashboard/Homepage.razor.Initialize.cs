namespace Client.Pages.Dashboard
{
    public partial class Homepage
    {
        protected override async Task OnInitializedAsync()
        {
            await this.GetTimeLogs();
        }

        private async Task GetTimeLogs()
        {

        }
    }
}
