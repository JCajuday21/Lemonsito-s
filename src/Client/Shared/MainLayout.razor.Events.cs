using Microsoft.AspNetCore.Components.Authorization;
using Newtonsoft.Json;
using Shared.Model;
using System.Security.Claims;

namespace Client.Shared
{
    public partial class MainLayout
    {

        private async Task ValidateAuthentication()
        {
            AuthenticationState authenticationState = await customAuthenticationStateProvider.GetAuthenticationStateAsync();
            ClaimsPrincipal user = authenticationState?.User!;

            //if (user.Identity == null)
            //{
            //    navigationManager.NavigateTo("/login", true);
            //}

            //if (user.Identity?.IsAuthenticated == true)
            //{
            //    // Access claims
            //    //foreach (var claim in user.Claims)
            //    //{
            //    //    UserClaims.Add((claim.Type, claim.Value));
            //    //}

            //    //var userInfo = UserClaims.FirstOrDefault(c => c.Type == "UserInfo");

            //    //if (userInfo != default)
            //    //{
            //    //    string userInfoJson = userInfo.Value;
            //    //    UserInfo tmpUserInfo = JsonConvert.DeserializeObject<UserInfo>(userInfoJson)!;
            //    //    SetModelData.Set<UserInfo>(this.userInfo, tmpUserInfo);
            //    //}

            //    //navigationManager.NavigateTo("/");
            //}
        }
    }
}
