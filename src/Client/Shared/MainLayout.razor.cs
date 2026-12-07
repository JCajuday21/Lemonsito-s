using Client.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace Client.Shared
{
    public partial class MainLayout
    {
        [Inject]
        public AuthenticationStateProvider customAuthenticationStateProvider { get; set; }
        [Inject]
        public AuthenticationService authenticationService { get; set; } = default!;
        [Inject]
        public IJSRuntime jSRuntime { get; set; } = default!;
        [Inject]
        public NavigationManager navigationManager { get; set; } = null!;
        [Inject]
        ILocalStorageService localStorageService { get; set; }
    }
}
