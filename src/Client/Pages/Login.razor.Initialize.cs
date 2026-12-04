namespace Client.Pages
{
    public partial class Login
    {
        protected override async Task OnInitializedAsync()
        {
            //this.localStorageService.SetItem("AccessToken", token);

            //AuthenticationState authenticationState = await customAuthenticationStateProvider.GetAuthenticationStateAsync();

            //await jSRuntime.InvokeVoidAsync("LogToConsole", "get");

            //this.navigationManager.NavigateTo(navigationManager.BaseUri, forceLoad: true);
        }

        private async Task HandleLogin()
        {
            this.StateHasChanged();

            var results = await authenticationService.Login(loginModel);

            this.localStorageService.SetItem("AccessToken", results.Token);

            this.navigationManager.NavigateTo(navigationManager.BaseUri, forceLoad: true);

            this.StateHasChanged();
        }
    }
}
