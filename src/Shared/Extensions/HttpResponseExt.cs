using System.Net.Http.Json;
using System.Text.Json;

namespace Shared.Extensions
{
    public static class HttpResponseExt
    {
        public async static Task<T> ReadResponse<T>(this HttpResponseMessage response)
        {
            try
            {
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<T>();
                }
                else
                {
                    throw new HttpRequestException($"Request failed with status {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async static Task<T> GetResponseData<T>(this HttpResponseMessage response)
        {
            T data = default(T);

            if (response != null)
            {
                var responseStream = await response.Content.ReadAsStreamAsync();

                if (responseStream != null)
                {
                    data = await JsonSerializer.DeserializeAsync<T>(responseStream, 
                        new JsonSerializerOptions { 
                            PropertyNameCaseInsensitive = true
                        })!;
                }
            }

            return data;
        }
    }
}
