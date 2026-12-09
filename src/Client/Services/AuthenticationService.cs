using Blazor.Serialization.Extensions;
using Client.Util;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using Shared.Extensions;
using Shared.Model;
using Shared.Model.DTO;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Web;

namespace Client.Services
{
    public class AuthenticationService : BaseService
    {
        readonly string BaseEndPoint = "api/account";

        private readonly HttpClient httpClient;
        private readonly AuthenticationStateProvider _authenticationStateProvider;

        private readonly ILocalStorageService localStorage;


        public AuthenticationService(HttpClient pHttpClient,
                           AuthenticationStateProvider pAauthenticationStateProvider,
                           ILocalStorageService pLocalStorage) : base(pHttpClient, pLocalStorage)
        {
            this._authenticationStateProvider = pAauthenticationStateProvider;
            this.localStorage = pLocalStorage;
            this.httpClient = pHttpClient;
        }

        //public async Task<BMRedirectionRequest> GetBMRedirectionRequest(string pCode)
        //{
        //    string url = string.Format("api/Login/GetBMRedirectionRequest?Code={0}", pCode);

        //    return await this.httpClient.GetFromJsonAsync<BMRedirectionRequest>(url);
        //}

        //public async Task<UserInfo> GetQueryLogin(string pTokenCode)
        //{
        //    string url = string.Format("api/Login/GetQueryLogin?tokenCode={0}", pTokenCode);
        //    UserInfo tmpUserInfo = await this.httpClient.GetFromJsonAsync<UserInfo>(url);

        //    if (tmpUserInfo != null && !string.IsNullOrWhiteSpace(tmpUserInfo.TokenCode))
        //    {
        //        await localStorage.SetItemAsync("UserToken", tmpUserInfo.TokenCode);

        //        ((CustomAuthenticationStateProvider)_authenticationStateProvider).MarkUserAsAuthenticated(tmpUserInfo.Email!);
        //        this.httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", tmpUserInfo.TokenCode);

        //    }

        //    return tmpUserInfo;
        //}

        //public async Task<LoginResult> Login(LoginModel loginModel)
        //{

        //    HttpResponseMessage response = await this.httpClient.PostAsJsonAsync("api/Login/LoginAccount", loginModel);
        //    LoginResult loginResult = await response.GetResponseData<LoginResult>();

        //    if (loginResult.Token != null && loginResult.CountChangePassword > 0)
        //    {
        //        await localStorage.SetItemAsync("UserToken", loginResult!.Token);


        //        this.httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", loginResult.Token);

        //    }

        //    return loginResult;
        //}


        //public async Task Logout()
        //{
        //    this.localStorage.RemoveItem("UserToken");
        //    ((CustomAuthenticationStateProvider)_authenticationStateProvider).MarkUserAsLoggedOut();
        //    this.httpClient.DefaultRequestHeaders.Authorization = null;
        //}



        public async Task<bool> ValidateToken()
        {
            var url = new UrlFactory().Init($"{this.BaseEndPoint}/token", "validate").Create();

            return await this.GetAsync<bool>(url);
        }

        public async Task<RefreshJwtResult> RefreshToken()
        {
            var url = new UrlFactory().Init($"{this.BaseEndPoint}/token", "refresh").Create();

            var result = await this.GetAsync<RefreshJwtResult>(url);

            return result;
        }

        public async Task<LoginResult> Login(LoginDTO creds)
        {
            var url = new UrlFactory().Init(this.BaseEndPoint, "login").Create();

            return await this.PostAsync<LoginResult>(url, creds);
        }

        public async Task<bool> Logout()
        {
            var url = new UrlFactory().Init(this.BaseEndPoint, "logout").Create();

            return await this.PostAsync<bool>(url, null);
        }


        /* ----------------------------------- Password ----------------------------------------- */


        //public async Task<UserInfo> GetUserInfo(string? pEmail)
        //{

        //    try
        //    {
        //        UserInfo userInfo = null;

        //        string url = string.Format("api/PasswordAdmin/GetUserInfo?email={0}", pEmail);
        //        userInfo = await this.httpClient.GetFromJsonAsync<UserInfo>(url);

        //        return userInfo;
        //    }

        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        //public async ValueTask<PasswordAdminResult> ForgotPasswordRequest(string? email, string parentDivSuffix, string? context)
        //{
        //    PasswordAdminResult passwordAdminResult = null;
        //    string url = string.Format("/api/PasswordAdmin/ForgotPasswordRequest?email={0}&context={1}", email, context);
        //    var request = new HttpRequestMessage(HttpMethod.Post, url);
        //    HttpResponseMessage result = await this.httpClient.SendAsync(request);

        //    (List<CustomError> errors, bool isError) = await result.GetCustomErrors(parentDivSuffix);

        //    if (result.IsSuccessStatusCode)
        //    {
        //        passwordAdminResult = await result.GetResponseData<PasswordAdminResult>();
        //    }

        //    return passwordAdminResult;
        //}


        //public async Task<UserInfo> InitChangePassword(string tokenCode)
        //{

        //    try
        //    {
        //        UserInfo userInfo = null;

        //        string encodedTokenCode = HttpUtility.UrlEncode(tokenCode);

        //        string url = string.Format("api/PasswordAdmin/InitChangePassword?tokenCode={0}", encodedTokenCode);
        //        userInfo = await this.httpClient.GetFromJsonAsync<UserInfo>(url);

        //        return userInfo;
        //    }

        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}



        //public async Task<PasswordAdminResult> UpdatePassword(LoginModel loginModel)
        //{
        //    PasswordAdminResult passwordAdminResult = null;
        //    string jsonContent = JsonConvert.SerializeObject(loginModel);
        //    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        //    HttpResponseMessage result = await httpClient.PostAsync("api/PasswordAdmin/UpdatePassword", content);

        //    if (result.IsSuccessStatusCode)
        //    {
        //        passwordAdminResult = await result.GetResponseData<PasswordAdminResult>();
        //    }

        //    return passwordAdminResult;
        //}

        //public async Task UpdateLastLoginDate(string? email)
        //{
        //    string url = string.Format("api/Login/UpdateLastLoginDate?Email={0}", email);
        //    var request = new HttpRequestMessage(HttpMethod.Post, url);
        //    HttpResponseMessage result = await this.httpClient.SendAsync(request);
        //}
    }
}
