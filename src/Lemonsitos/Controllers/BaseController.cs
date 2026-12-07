using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Lemonsitos.Controllers
{
	public class BaseController : Controller
	{
		protected string UserId
		{
			get { return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty; }
		}

        protected string BearerToken
		{ 
			get { return HttpContext.Request.Headers.Authorization.FirstOrDefault()
					.Replace("Bearer ", string.Empty, StringComparison.OrdinalIgnoreCase).Trim() ?? string.Empty; }
		}

        protected string RefreshToken
        {
            get { return Request.Cookies["RefreshToken"] ?? string.Empty; }
        }

        protected string RefreshTokens
        {
            get { return Request.HttpContext.Session.Id; }
        }

        protected void SetRefreshToken(string Token)
        {
            Response.Cookies.Append("RefreshToken", Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(7)
            });
        }

        protected void DeleteRefreshToken()
        {
            Response.Cookies.Delete("RefreshToken");
        }
    }
}
