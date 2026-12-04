using Client.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Client.Shared
{
    public partial class NavMenu
    {
        [Inject]
        ILocalStorageService localStorageService { get; set; }
        [Inject]
        public NavigationManager navigationManager { get; set; } = null!;

        [Inject]
        public AuthenticationService _authService { get; set; } = null!;
    }
}
