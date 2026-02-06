using Simulator.Shared.Enums;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Models;
using Simulator.Shared.Models.ViewModels;
using System;
using System.Collections.Generic;
using Simulator.Shared.Extensions;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Simulator.Shared.Models.EntityModels;
using System.Linq;
using static Simulator.Shared.Models.ViewModels.UserModels;
using Microsoft.AspNetCore.Http;
using System.Text;

namespace Simulator.Business
{
    public class UserBusiness : IUserBusiness
    {
        private readonly IUserRepository _userRepository;
        private readonly IOptions<JwtAuthentication> _settings;

        public UserBusiness(IUserRepository userRepository, IOptions<JwtAuthentication> settings)
        {
            _userRepository = userRepository;
            _settings = settings;
        }

        public async Task<AuthenticatedResponse> ValidateUser(Login login)
        {
            if (login is null)
                return null;
            var password = login.Password.ToHashByte();
            var user = await _userRepository.GetUser(login.UserName, password);
            if (!user.IsSuccess)
                return new AuthenticatedResponse
                {
                    Message = user.Message,
                    RsCode = user.RsCode,
                    IsSuccess = user.IsSuccess,
                    ResultData = null,
                    FailureType = (user as DbResultFailed<User>).FailureType
                };
            var tokenString= GenerateJwtSecurityToken(user.ResultData);
            return new AuthenticatedResponse
            {
                Message = user.Message,
                RsCode = user.RsCode,
                IsSuccess = user.IsSuccess,
                ResultData = new AuthenticatedResult { Token = tokenString, Role = user.ResultData.Role },
                FailureType = null
            };
        }

        public async Task<ApiResult<bool>> DeleteUser(long id, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var result = await _userRepository.DeleteUser(id, role, areaId);
            if (result.IsSuccess)
                return await ApiResultSuccess<bool>.Create(true);
            return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<bool>).FailureType);
        }

        public async Task<ApiResult<SingleBase>> GetUser(HttpRequest request)
        {
            var username = request.GetClaimUsername();
            var result = await _userRepository.GetUser(username);
            if (result.IsSuccess)
                return await ApiResultSuccess<SingleBase>.Create(result.ResultData.ToSingleModel());
            return await ApiResultFailed<SingleBase>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<User>).FailureType);
        }

        public async Task<ApiResult<IEnumerable<VmIndex>>> GetUsers(HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var areaId = request.GetClaimUserArea();
            var result = await _userRepository.GetUsers(role, areaId);
            if (result.IsSuccess)
                return await ApiResultSuccess<IEnumerable<UserModels.VmIndex>>.Create(result.ResultData.Select(m => m.ToViewModel()).ToList());
            return await ApiResultFailed<IEnumerable<UserModels.VmIndex>>.Create(result.Message, result.RsCode, null, (result as DbResultFailed<IEnumerable<User>>).FailureType);
        }

        public async Task<ApiResult<bool>> InsertUpdate(VmIndex user, HttpRequest request)
        {
            var role = request.GetClaimUserRole();
            var username = request.GetClaimUsername();
            var dbUser = user.ToDb();
            var currentUser = await _userRepository.GetUser(username);
            if (currentUser.ResultData != null && currentUser.ResultData.Password != dbUser.Password)
                dbUser.Password = dbUser.Password.ToHashByte();
            var result = await _userRepository.UpSert(dbUser, role);
            if (result.IsSuccess)
                return await ApiResultSuccess<bool>.Create(true);
            return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<bool>).FailureType);
        }

        public async Task<ApiResult<bool>> ChangePassword(UserPassword userPassword, HttpRequest request)
        {
            var username = request.GetClaimUsername();
            var role = request.GetClaimUserRole();
            if (userPassword.Id == 0)
                userPassword.Id = (await _userRepository.GetUser(username)).ResultData.Id;
            var password = userPassword.CurrentPassword.ToHashByte();
            var user = await _userRepository.GetUser(userPassword.Id);
            if (user == null)
                return await ApiResultFailed<bool>.Create(user.Message, user.RsCode, failureType: FailureType.NotFound);
            if (user.ResultData.Password != password)
                return await ApiResultFailed<bool>.Create("Current password is not match!", 0, failureType: FailureType.PreconditionFailed);

            user.ResultData.Password = userPassword.NewPassword.ToHashByte();
            var result = await _userRepository.UpSert(user.ResultData, user.ResultData.Role, true);
            if (result.IsSuccess)
                return await ApiResultSuccess<bool>.Create(true);
            return await ApiResultFailed<bool>.Create(result.Message, result.RsCode, failureType: (result as DbResultFailed<bool>).FailureType);
        }

        private string GenerateJwtSecurityToken(User user)
        {
            try
            {
                var secretKey = new SymmetricSecurityKey(_settings.Value.SecurityKey.ConvertToBytes());
                var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256Signature);
                //var header = new JwtHeader(signinCredentials);
                var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim("AreaId", user.AreaId.ToString()),
                new Claim("AreaName", user.Area.Name)
            };

                // var payload = new JwtPayload(_settings.Value.Issuer, _settings.Value.Audience, claims, null, DateTime.Today.AddDays(1));
                var tokeOptions = new JwtSecurityToken(
                    issuer: _settings.Value.Issuer,
                    audience: _settings.Value.Audience,
                    claims: claims,
                    expires: DateTime.Now.AddDays(1),
                    signingCredentials: signinCredentials
                );
                var tokenString = new JwtSecurityTokenHandler().WriteToken(tokeOptions);
                return tokenString;
            }
            catch (Exception ex)
            {

                throw;
            }            
        }
    }
}
