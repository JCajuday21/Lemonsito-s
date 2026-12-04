using Data.Model;
using Microsoft.AspNetCore.Identity;

namespace Lemonsitos.Auth
{
    public class Logout : BaseAuth
    {
        string _refreshToken { get; set; }
        bool _isValid { get; set; }
        User _user { get; set; }

        public Logout(UserManager<User> UserManager, IConfiguration Config, AppIdentityDBContext Context) : base(UserManager, Config, Context)
        { }

        public async Task<bool> Execute(string RefreshToken)
        {
            this._refreshToken = RefreshToken;

            this.Validate();
            await this.GetUser();
            await this.Process();

            return _isValid;
        }

        private void Validate()
        {
            this._isValid = true;

            if (string.IsNullOrEmpty(this._refreshToken))
                _isValid = false;
        }

        private async Task GetUser()
        {
            if (this._isValid == false)
                return;

            var result = this._dbContext.UserTokens.FirstOrDefault(x => x.Value == this._refreshToken);

            if (result == null)
            {
                _isValid = false;
                return;
            }

            this._user = await this._userManager.FindByIdAsync(result.UserId);

            if (this._user == null)
                _isValid = false;
        }

        private async Task Process()
        {
            if (this._isValid == false)
                return;

            await base.RemoveRefreshTokenAsync(this._user);
        }
    }
}
