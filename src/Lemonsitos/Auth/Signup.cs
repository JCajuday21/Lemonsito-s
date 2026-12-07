using Data.Model;
using Microsoft.AspNetCore.Identity;
using Shared.Enum;
using User = Data.Model.User;

namespace Shared.Auth
{
	public class Signup
	{
		AppIdentityDBContext _dbContext;
		UserManager<User> _userManager;
		RoleManager<IdentityRole> _roleManager;
		bool _isValid;
		User _user;
		string _error;
		string _successMessage = "User created Successfully.";
		string _password;

		public string Message { get { return _isValid ? _successMessage : _error; } }
		public bool IsSuccess { get { return _isValid; } }

		public Signup(AppIdentityDBContext DBContext, UserManager<User> UserManager, RoleManager<IdentityRole> RoleManager)
		{
			_dbContext = DBContext;
			_userManager = UserManager;
			_roleManager = RoleManager;
		}

		public async Task TrySignUpAsync(User User, string Password)
		{
			this._user = User;
			this._password = Password;

			this.Validate();
			await this.Initialize();
		}

		public void Validate()
		{
			this._isValid = true;

			if(this._user is null)
			{
				this.SetError("Please provide your user info.");
			}
			else if (string.IsNullOrEmpty(this._user.Email))
			{
				this.SetError("Username / Email is required.");
			}
			else if (string.IsNullOrEmpty(this._password))
			{
				this.SetError("Password is required.");
			}
			else if (string.IsNullOrEmpty(this._user.FirstName))
			{
				this.SetError("Firstname is required.");
			}
			else if (string.IsNullOrEmpty(_user.LastName))
			{
				this.SetError("Lastname is required");
			}
		}

		public async Task Initialize()
		{
			if (_isValid == false)
				return;
			
			try
			{
				using var transac = await _dbContext.Database.BeginTransactionAsync();

				await this.RegisterUser();

				await this.RegisterUserRole();

				await this.RegisterUserClaim();

				await transac.CommitAsync();
			}
			catch (Exception ex) 
			{
				this.SetError(ex.Message);
				return; 
			}

			this._error = string.Empty;
		}

		private async Task RegisterUser()
		{
			IdentityResult result = await this._userManager.CreateAsync(this._user, this._password);

			if (result.Succeeded == false)
			{
				this.SetError(result.Errors.FirstOrDefault().Description);
				throw new Exception("User creation error");
			}
		}

		private async Task RegisterUserRole()
		{
			IdentityResult roleResullt = await this._userManager.AddToRoleAsync(this._user, UserRoles.User);

			if (roleResullt.Succeeded == false)
			{
				this.SetError(roleResullt.Errors.FirstOrDefault().Description);
				throw new Exception("User role registration error");
			}
		}

		private async Task RegisterUserClaim()
		{
			IdentityRole userRole = await this._roleManager.FindByNameAsync(UserRoles.User);

			var claims = await this._roleManager.GetClaimsAsync(userRole);

			await this._userManager.AddClaimAsync(this._user, claims.FirstOrDefault());
		}

		private void SetError(string errorMessage)
		{
			this._isValid = false;
			this._error = errorMessage;
		}
	}
}
