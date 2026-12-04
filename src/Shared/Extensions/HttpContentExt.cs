using Newtonsoft.Json;
using System.Text;

namespace Shared.Extensions
{
    public static class HttpContentExt
    {
        public static HttpContent AsJsonHttpContent<T>(this T Data)
        {
            var jContent = JsonConvert.SerializeObject(Data);
            var hContent = new StringContent(jContent, Encoding.UTF8, "application/json");

            return hContent;
        }
    }
}
