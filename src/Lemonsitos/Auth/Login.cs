using Data.Model;
using Lemonsitos.Auth;
using Microsoft.AspNetCore.Identity;
using Service;
using Shared.Model;
using Shared.Model.DTO;

namespace Shared.Auth
{
    public class Login : BaseAuth
	{
		SignInManager<User> _signInManager;

		LoginResult _loginResult;
		LoginDTO? _loginDTO;
		bool _isValid;
		User _user;

		public Login(UserManager<User> UserManager, SignInManager<User> SignInManager, IConfiguration Config, AppIdentityDBContext Context) : base(UserManager, Config, Context)
        {
			_signInManager = SignInManager;

			this._loginResult = new LoginResult();
		}

		public async Task<LoginResult> TryLoginAsync(LoginDTO model)
		{
			this._loginDTO = model;

			this.Validate();
			await this.Initialize();

			return _loginResult;
		}

		public void Validate()
		{
			_isValid = true;

			if(_loginDTO is null 
				|| string.IsNullOrEmpty(_loginDTO.Username) 
				|| string.IsNullOrEmpty(_loginDTO.Password))
				_isValid = false;
		}

		public async Task Initialize()
		{
			if (_isValid == false) return;	

			this._user = await this._userManager.FindByNameAsync(_loginDTO.Username) ?? new User();

			if(string.IsNullOrEmpty(this._user.Email))
			{
				this.SetError("User does not exist");
				return;
			}

			await _signInManager.SignOutAsync();
			SignInResult result = await this._signInManager.PasswordSignInAsync(_user, _loginDTO.Password, false, false);

			if(result?.Succeeded == false)
			{
				await base.LogAccessFailed(_user);
				this.SetError("Incorrect Username/Password");
				return;
			}

			this.SetLoginResult();

			_loginResult.IsSuccess = true;
			_loginResult.Token = await base.GenerateJwtTokenAsync(this._user);
			_loginResult.RefreshToken = await base.GenerateRefreshTokenAsync(this._user);
		}

		private void SetLoginResult()
		{
			_loginResult.Email = this._user.Email;
			_loginResult.FirstName = this._user.FirstName;
			_loginResult.LastName = this._user.LastName;
			_loginResult.MiddleName = this._user.MiddleName;
			_loginResult.UserName = this._user.UserName;
		}

		private void SetError(string message)
		{
			this._loginResult.IsSuccess = false;
			this._loginResult.Message = message;
		}
	}
}
