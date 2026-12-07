using Microsoft.JSInterop;
using Shared.Extensions;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Client.Services
{
    public class BaseService
    {
        public readonly HttpClient httpClient;
        private readonly ILocalStorageService _localStorage;

        public BaseService(HttpClient pHttpClient)
        {
            this.httpClient = pHttpClient;
        }

        public BaseService(HttpClient pHttpClient, ILocalStorageService pLocalStorage)
        {
            this.httpClient = pHttpClient;
            this._localStorage = pLocalStorage;

            this.AddAuthorization();
        }

        //public async Task<(T Data, List<CustomError> Errors)> PostAsJsonAsync<T>(string Url, object Data)
        //{
        //    T response = default(T);
        //    var result = await httpClient.PostAsJsonAsync(Url, Data);
        //    (List<CustomError> errors, bool isError) = await result.GetCustomErrors("");

        //    if (isError == false && result.IsSuccessStatusCode)
        //    {
        //        response = await result.GetResponseData<T>();
        //    }

        //    return (response, errors);
        //}


        public void AddAuthorization()
        {

            string UserToken = this._localStorage.GetItem<string>("AccessToken")!;

            if (UserToken != null && this.httpClient.DefaultRequestHeaders.Authorization == null)
            {
                this.httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", UserToken);
            }
            //else if (this.httpClient.DefaultRequestHeaders.Where(h => h.Key == "CustomAuth").Count() == 0)
            //{
            //    this.httpClient.DefaultRequestHeaders.Remove("CustomAuth");
            //    this.httpClient.DefaultRequestHeaders.Add("CustomAuth", "REQUEST");
            //}
        }

        public async Task<T> GetAsync<T>(string Url)
        {
            return await this.httpClient.GetAsync<T>(Url);
        }

        public async Task<T> PostAsync<T>(string Url, object Data)
        {
            return await (await this.httpClient.PostAsync(Url, Data?.AsJsonHttpContent())).GetResponseData<T>();
        }

        protected async Task<T> DeleteAsync<T>(string url)
        {
            var response = await this.httpClient.DeleteAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(content))
            {
                if (typeof(T) == typeof(bool))
                {
                    return (T)(object)true;
                }
                return default;
            }

            return JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
        }
    }
}
