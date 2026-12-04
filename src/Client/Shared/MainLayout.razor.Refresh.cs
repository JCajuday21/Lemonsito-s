using Microsoft.JSInterop;

namespace Client.Shared
{
    public partial class MainLayout
    {
        public async Task Refresh()
        {
            var result = await this.authenticationService.RefreshToken();

            if (result.IsSuccess)
            {
                this.localStorageService.SetItem("AccessToken", result.AccessToken);   
            }
            else
            {
                await jSRuntime.InvokeVoidAsync("localStorage.clear");
            }

            await this.ValidateAuthentication();
        }
    }
}
