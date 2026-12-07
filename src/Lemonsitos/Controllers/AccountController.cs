using Data.Model;
using Lemonsitos.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Service;
using Shared.Auth;
using Shared.Model;
using Shared.Model.DTO;

namespace Lemonsitos.Controllers
{
    [ApiController, Route("api/account")]
    public partial class AccountController : BaseController
	{
		IConfiguration _config;
		AppIdentityDBContext _dbContext;
		UserManager<User> _userManager;
		SignInManager<User> _signInManager;
		RoleManager<IdentityRole> _roleManager;
		IRegisterDataAccess _dataAccess;

		public AccountController(AppIdentityDBContext DBContext, 
									UserManager<User> UserManager, 
									SignInManager<User> SignInManager, 
									RoleManager<IdentityRole> RoleManager, 
									IConfiguration Config, 
									IRegisterDataAccess DataAccess)
		{
			_config = Config;
			_dbContext = DBContext;
			_userManager = UserManager;	
			_signInManager = SignInManager;
			_roleManager = RoleManager;
			_dataAccess = DataAccess;
		}

		[HttpPost, Route("login")]
		[AllowAnonymous]
		public async Task<IActionResult> Login([FromBody] LoginDTO model)
		{
			if (!ModelState.IsValid) { return BadRequest(); }

            LoginResult result = await new Login(_userManager, _signInManager, _config, _dbContext).TryLoginAsync(model);

			if (result.IsSuccess == true)
				base.SetRefreshToken(result.RefreshToken!);

            return Ok(result);
        }

		[HttpPost, Route("signup")]
        [AllowAnonymous]
        public async Task<IActionResult> SignUp(SignupDTO model)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			User user = new User
			{
				Email = model.Email,
				UserName = model.Username,
				FirstName = model.Firstname,
				LastName = model.Lastname,
				MiddleName = model.Middlename,
				PhoneNumber = model.PhoneNumber,
			};

			Signup signup = new Signup(_dbContext, _userManager, _roleManager);
			await signup.TrySignUpAsync(user, model.Password);

			if (signup.IsSuccess == false)
				return BadRequest(signup.Message);
			
			return Ok(signup.Message);
		}

   //     [HttpGet, Route("refresh-token")]
   //     public async Task<IActionResult> Refresh()
   //     {
   //         var result = await new Refresh(_userManager, _config, _dbContext).HanldeRefresh(this.RefreshToken);

			//if (result.IsSuccess == false)
			//{
			//	base.DeleteRefreshToken();
   //         }

			//return Ok(result);
   //     }

        [HttpPost, Route("logout")]
        public async Task<IActionResult> Logout()
        {
            var result = await new Logout(_userManager, _config, _dbContext).Execute(this.RefreshToken);

            return Ok(result);
        }

        [HttpGet, Route("validate-access-token")]
		public IActionResult ValidateToken() => Ok(true);
    }
}
