using Client.Util;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using Shared.Model.DTO;
using Shared.Model;

namespace Client.Services
{
    public class TimeLogsService : BaseService
    {
        readonly string BaseEndPoint = "api/timelog";

        private readonly HttpClient httpClient;
        private readonly AuthenticationStateProvider _authenticationStateProvider;

        private readonly ILocalStorageService localStorage;


        public TimeLogsService(HttpClient pHttpClient,
                           AuthenticationStateProvider pAauthenticationStateProvider,
                           ILocalStorageService pLocalStorage) : base(pHttpClient, pLocalStorage)
        {
            this._authenticationStateProvider = pAauthenticationStateProvider;
            this.localStorage = pLocalStorage;
            this.httpClient = pHttpClient;
        }

        public async Task UpdateLastLoginDate(string? email)
        {
            string url = string.Format("api/Login/UpdateLastLoginDate?Email={0}", email);
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            HttpResponseMessage result = await this.httpClient.SendAsync(request);
        }

        public async Task<TimeLog> GetClockIn(DateTime? Date = null)
        {
            var url = new UrlFactory().Init(this.BaseEndPoint, "getclockin").Create();

            return await this.GetAsync<TimeLog>(url);
        }

        public async Task<DateTime> GetSystemDate()
        {
            var url = new UrlFactory().Init(this.BaseEndPoint, "get-system-date").Create();

            return await this.GetAsync<DateTime>(url);
        }

        public async Task<Object> ClockIn()
        {
            var url = new UrlFactory().Init(this.BaseEndPoint, "clockin").Create();

            return await this.PostAsync<Object>(url, null);
        }

        public async Task<TimeLog> ClockOut(int TimeLogID, bool? IsOverTime)
        {
            var url = new UrlFactory().Init(this.BaseEndPoint, "clockout")
                .AddParam("TimeLogID", TimeLogID)
                .AddParam("IsOvertime", IsOverTime ?? false)
                .Create();

            return await this.PostAsync<TimeLog>(url, null);
        }
    }
}
