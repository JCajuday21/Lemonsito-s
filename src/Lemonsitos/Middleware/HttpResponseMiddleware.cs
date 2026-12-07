using Shared.Enum;

namespace Lemonsitos.Middleware
{
    public class HttpResponseMiddleware
    {
        readonly RequestDelegate _next;
        public HttpResponseMiddleware(RequestDelegate Next)
        {
            this._next = Next;  
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await _next(context);

            //if (context.Response.StatusCode == StatusCodes.Status401Unauthorized)
            //{
            //    // Clear the response so we can redirect
            //    context.Response.Clear();
            //    //context.Response.Cookies.Delete(AppEnum.MyCookie.ToString());
            //    context.Response.Redirect("/login");
            //}
        }
    }
}
