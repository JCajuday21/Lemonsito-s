using Newtonsoft.Json;
using System;

namespace Shared.Extensions
{
    public static class HttpClientExt
    {
        public static async Task<T> GetAsync<T>(this HttpClient HttpClient, string Url)
        {
            var result = await HttpClient.GetAsync(Url);

            if(result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedAccessException();
            }
            else if (result.StatusCode == System.Net.HttpStatusCode.Redirect)
            {
                throw new InvalidOperationException();
            }
            else if (result.IsSuccessStatusCode == false)
            {
                throw new InvalidOperationException("An error has occurred");
            }

            return JsonConvert.DeserializeObject<T>((await result.Content.ReadAsStringAsync()))!;
        }
    }
}
