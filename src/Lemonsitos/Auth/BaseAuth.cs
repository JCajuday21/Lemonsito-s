using Data.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Shared.Enum;
using Shared.Tools;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Lemonsitos.Auth
{
    public class BaseAuth
    {
        protected IConfiguration _config { get; set; }
        protected UserManager<User> _userManager {  get; set; }
        protected AppIdentityDBContext _dbContext { get; set; }

        public BaseAuth(UserManager<User> UserManager, IConfiguration Config, AppIdentityDBContext Context)
        { 
            _userManager = UserManager;
            _config = Config;
            _dbContext = Context;
            //Test push
        }

        protected async Task<string> GenerateJwtTokenAsync(User User)
        {
            var expiry = ValueCheck.Cast<int>(_config.GetValue<string>("JWT_EXPIRYINMINUTES")!);
            var _userRoles = await this._userManager.GetClaimsAsync(User);

            List<Claim> claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, User.Id),
                new Claim(ClaimTypes.Email, User.Email!),
                new Claim(ClaimTypes.Role, _userRoles.FirstOrDefault().Value)
            };

            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.GetValue<string>("JWT_KEY")!));
            var loginCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
            var tokenOptions = new JwtSecurityToken(
                issuer: _config.GetValue<string>("JWT_ISSUER"),
                audience: _config.GetValue<string>("JWT_AUDIENCE"),
                claims: claims,
                expires: DateTime.Now.AddMinutes(expiry),
                signingCredentials: loginCredentials
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenOptions);
        }

        protected async Task<string> GenerateRefreshTokenAsync(User user)
        {
            var refreshToken = Ulid.NewUlid().ToString();

            // Remove old token if exists
            await this.RemoveRefreshTokenAsync(user);

            // Store new token
            await _userManager.SetAuthenticationTokenAsync(user, AppEnum.MyApp.ToString(), "RefreshToken", refreshToken);

            return refreshToken;
        }

        protected async Task RemoveRefreshTokenAsync(User user)
        {
            await _userManager.RemoveAuthenticationTokenAsync(user, AppEnum.MyApp.ToString(), "RefreshToken");
        }

        protected async Task LogAccessFailed(User User)
        {
            await this._userManager.AccessFailedAsync(User);
        }

        //protected ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
        //{
        //    var tokenValidationParameters = new TokenValidationParameters
        //    {
        //        ValidateIssuerSigningKey = true,
        //        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.GetSection("Jwt")["Key"]!)),
        //        ValidateIssuer = true,
        //        ValidIssuer = _config.GetSection("Jwt")["Issuer"],
        //        ValidateAudience = true,
        //        ValidAudience = _config.GetSection("Jwt")["Audience"],
        //        ValidateLifetime = false
        //    };

        //    var principal = new JwtSecurityTokenHandler().ValidateToken(token, tokenValidationParameters, out var securityToken);

        //    if (securityToken is not JwtSecurityToken jwtSecurityToken ||
        //        !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
        //        return null;

        //    return principal;
        //}
    }
}
