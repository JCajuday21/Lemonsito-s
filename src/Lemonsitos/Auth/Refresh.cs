using Data.Model;
using Microsoft.AspNetCore.Identity;
using Shared.Model;
using Shared.Tools;

namespace Lemonsitos.Auth
{
    public class Refresh : BaseAuth
    {
        string _refreshToken { get; set; }
        bool _isValid { get; set; }
        User _user { get; set; }
        RefreshJwtResult _result { get; set; }

        public Refresh(UserManager<User> UserManager, IConfiguration Config, AppIdentityDBContext Context) : base(UserManager, Config, Context)
        { 
            _result = new RefreshJwtResult();
        }

        public async Task<RefreshJwtResult> HandleRefresh(string RefreshToken)
        {
            this._refreshToken = RefreshToken;

            this.Validate();
            await this.GetUser();
            await this.Process();

            return _result;
        }

        private void Validate()
        {
            this._isValid = true;

            if(string.IsNullOrEmpty(this._refreshToken))
                this.SetInvalidResult();
        }

        private async Task GetUser()
        {
            if (this._isValid == false)
                return;

            var result = this._dbContext.UserTokens.FirstOrDefault(x => x.Value == this._refreshToken);

            if (result == null)
            {
                this.SetInvalidResult();
                return;
            }

            this._user = await this._userManager.FindByIdAsync(result.UserId);

            if (this._user == null)
                this.SetInvalidResult(); 
        }

        private async Task Process()
        {
            if(this._isValid == false) 
                 return;

            var validityInDays = ValueCheck.Cast<int>(this._config["AccessTokenExpiryInDays"]!);

            var ulid = Ulid.Parse(this._refreshToken);
            var createdAt = ulid.Time;

            if (createdAt.AddDays(validityInDays) < DateTime.UtcNow)
            {
                this._result.IsSuccess = false;
                this._result.AccessToken = string.Empty;
            }

            this._result.AccessToken = await base.GenerateJwtTokenAsync(this._user!);
            this._result.IsSuccess = true;
        }

        private void SetInvalidResult()
        {
            this._isValid = false;
            this._result.AccessToken = string.Empty;
            this._result.IsSuccess = false;
        }
    }
}
