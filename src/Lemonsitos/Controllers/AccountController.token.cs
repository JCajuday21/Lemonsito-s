using Lemonsitos.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Lemonsitos.Controllers
{
    [Route("api/account/token")]
    public partial class AccountController
    {

        [HttpGet, Route("refresh-token")]
        public async Task<IActionResult> Refresh()
        {
            var result = await new Refresh(_userManager, _config, _dbContext).HandleRefresh(this.RefreshToken);

            if (result.IsSuccess == false)
            {
                base.DeleteRefreshToken();
            }

            return Ok(result);
        }
    }
}
