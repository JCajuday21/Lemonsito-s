using Client.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using Shared.Model.DTO;

namespace Client.Pages
{
    public partial class Login
    {
        [Inject]
        ILocalStorageService localStorageService { get; set; }

        [Inject]
        public NavigationManager navigationManager { get; set; } = null!;

        [Inject]
        public AuthenticationStateProvider customAuthenticationStateProvider { get; set; }

        [Inject]
        public IJSRuntime jSRuntime { get; set; } = default!;

        [Inject]
        AuthenticationService authenticationService { get; set; }

        LoginDTO loginModel { get; set; } = new LoginDTO();
        private bool loading = false;
        private bool ShowErrors;
        private string Error = "";
    }
}
