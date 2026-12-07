using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Shared.Model;
using System.Web;

namespace Client.Shared
{
    public partial class MainLayout
    {
        protected override async Task OnInitializedAsync()
        {

            try
            {
                bool loginResult = await authenticationService.ValidateToken();

                if (loginResult)
                {
                    await this.ValidateAuthentication();
                    return;
                }

                //else if (navigationManager.Uri.Contains("Authentication"))
                //{
                //    navigationManager.NavigateTo(navigationManager.Uri);
                //}

                if (navigationManager.Uri.Contains("login"))
                {
                    navigationManager.NavigateTo("/login");
                    await jSRuntime.InvokeVoidAsync("localStorage.clear");
                }

                //else if (navigationManager.Uri.Contains("ChangePassword"))
                //{
                //    string uriQuery = this.navigationManager.Uri.Replace(this.navigationManager.BaseUri, "");
                //    navigationManager.NavigateTo("/" + uriQuery);
                //}

                //else if (navigationManager.Uri.Contains("ExternalRedirection"))
                //{
                //    string uriQuery = this.navigationManager.Uri.Replace(this.navigationManager.BaseUri, "");
                //    uriQuery = HttpUtility.UrlEncode($"/{uriQuery}");
                //    navigationManager.NavigateTo($"/Login?ReturnURL={uriQuery}");
                //}

                //else
                //{
                //    await jSRuntime.InvokeVoidAsync("localStorage.clear");
                //    navigationManager.NavigateTo("/login");
                //    //SetModelData.ResetValue<UserInfo>(this.userInfo);
                //    //await this.authenticationService.Logout();
                    
                //}

                //await this.commonDataService.SetCommonOptions();
                //this.isLoading = false;
                //this.loginDisplayState.IsHeaderHideChanged += IsHeaderHideChanged;

            }
            catch (UnauthorizedAccessException ex)
            {
                await this.Refresh();
            }
            catch (Exception ex)
            {             
            }
        }
    }
}
