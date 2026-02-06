using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Account.Models;
using ServiceBus.Dashboard.Api.SharedModel.Security;
using ServiceBus.Dashboard.Core.Business.Entities;
using ServiceBus.Dashboard.Core.Business.Options;
using ServiceBus.Dashboard.Core.Business.Services;
using ServiceBus.Dashboard.Infra.UserManagement;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Business.Services
{
    public class AccountService : IAccountService
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly JwtSettingOptions _jwtSettingOptions;
        private readonly IAccountExceptionFactory _exceptionFactory;
        private readonly RoleManager<Role> _roleManager;
        private readonly IUserClaimsPrincipalFactory<User> _userClaimsPrincipalFactory;
        private readonly ILogger<AccountService> _logger;
        private readonly BaseUserManagementContext _context;
        private readonly IWebHostEnvironment env;
        private readonly IAppSettingService appsettingService;
        private readonly ConectionStringDecoderEncoderDecoder decoder;
        private readonly SuperAdmin _superAdmin;

        public AccountService(UserManager<User> userManager,
            RoleManager<Role> roleManager,
            SignInManager<User> signInManager,
            JwtSettingOptions jwtSettingOptions,
            IAccountExceptionFactory exceptionFactory,
            IUserClaimsPrincipalFactory<User> userClaimsPrincipalFactory,
            ILogger<AccountService> logger,
            BaseUserManagementContext context,
            IWebHostEnvironment env,
            IAppSettingService appsettingService,
            ApiGateway.Core.Business.ConectionStringDecoderEncoderDecoder decoder,
            SuperAdmin superAdmin)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtSettingOptions = jwtSettingOptions;
            _exceptionFactory = exceptionFactory;
            _roleManager = roleManager;
            _userClaimsPrincipalFactory = userClaimsPrincipalFactory;
            _logger = logger;
            _context = context;
            this.env = env;
            this.appsettingService = appsettingService;
            this.decoder = decoder;
            _superAdmin = superAdmin;
        }

        public Task SetSuperAdmin(string description, string value, string userName)
        {
            _superAdmin.SetSuperAdmin(description, value, userName);
            return Task.CompletedTask;
        }

        public async Task<string> LoginAsync(string userName, string password)
        {
            var result = await _signInManager.PasswordSignInAsync(userName, password, false, false);
            if (result.Succeeded)
            {
                var user = await _userManager.Users.Include(m => m.UserRoles).SingleOrDefaultAsync(r => r.UserName == userName);
                if (user.Enable)
                {
                    //return await GenerateJwtToken(user);
                    return await GenerateJwtTokenAsync(user, false);
                }

            }

            throw _exceptionFactory.LoginFailed();
        }

        public async Task<string> GetAccessToken(string userName)
        {
            var user = await _userManager.Users.Include(m => m.UserRoles).SingleOrDefaultAsync(r => r.UserName == userName);
            if (user.Enable)
            {
                //return await GenerateJwtToken(user);
                return await GenerateJwtTokenAsync(user, true);
            }

            throw _exceptionFactory.LoginFailed();
        }

        public async Task<int> CreateAccountAsync(string userName, string password, bool enable, bool IsAdmin, string role, bool isAccessToConfigOperation, int? parentUserId)
        {
            var user = new User
            {
                UserName = userName,
                JoinDate = DateTime.Now,
                Enable = enable,
                IsAdmin = IsAdmin,
                IsAccessToConfigOperation = isAccessToConfigOperation,
                ParentUserId = parentUserId
            };
            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                //if (!string.IsNullOrWhiteSpace(role) && role.ToLower() != "fullaccess")
                //{
                //    if (await _roleManager.RoleExistsAsync(role))
                //    {
                //        result = await _userManager.AddToRoleAsync(user, role);
                //    }
                //}
            }
            else
            {
                throw _exceptionFactory.CreateAccountFailed(result.Errors);
            }
            return user.Id;
        }

        public async Task ChangeAccountRolesAsync(string userId, List<string> roleNames)
        {
            if (roleNames == null)
                return;

            User user = (User)await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw _exceptionFactory.UserNotFound(userId);
            }

            var roles = await _roleManager.Roles.ToListAsync();
            string notExistRole = roleNames?.Where(r => !roles.Select(i => i.NormalizedName).Contains(r.ToUpper())).FirstOrDefault();
            if (string.IsNullOrWhiteSpace(notExistRole) == false)
            {
                throw _exceptionFactory.RoleNotFound(notExistRole);
            }

            IList<string> userRoles = await _userManager.GetRolesAsync(user);
            IEnumerable<string> deletedRoles = userRoles?.Where(r => roleNames?.Contains(r) == false);
            if (deletedRoles != null)
            {
                var deletedResult = await _userManager.RemoveFromRolesAsync(user, deletedRoles);
                if (deletedResult.Succeeded == false)
                {
                    throw _exceptionFactory.ChangeAccountRoleFailed(deletedResult.Errors);
                }
            }

            IEnumerable<string> addedRoles = roleNames?.Where(r => userRoles.Contains(r) == false);
            if (addedRoles != null)
            {
                var result = await _userManager.AddToRolesAsync(user, addedRoles);
                if (result.Succeeded == false)
                {
                    throw _exceptionFactory.ChangeAccountRoleFailed(result.Errors);
                }
            }
        }

        public async Task DeleteAccoutAsync(string accountId)
        {
            User user = await _userManager.FindByIdAsync(accountId);
            if (user == null)
                throw _exceptionFactory.UserNotFound(accountId);

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded == false)
                throw _exceptionFactory.DeleteUserFailed(result.Errors);
        }

        public Task<List<User>> GetAccoutsAsync(int? loginUserId)
        {
            var users = _userManager.Users;
            return users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ToListAsync();
        }

        public async Task<User> GetAccoutAsync(string userId)
        {
            return await _userManager.FindByIdAsync(userId);
        }

        public async Task<User> UpdateAccoutAsync(
            string accountId,
            string userName,
            string email,
            string mobile,
            bool? isAdmin,
            string password,
            bool? enable,
            List<int> roleIds,
            bool? isAccessToConfigOperation = null)
        {
            var users = _userManager.Users;
            User user = await users.Where(u => u.Id.ToString() == accountId).Include(u => u.UserRoles).FirstOrDefaultAsync();//_userManager.FindByIdAsync(accountId.ToString());
            if (user == null)
                throw _exceptionFactory.UserNotFound(accountId.ToString());

            user.UserName = userName;
            user.Email = email;
            user.PhoneNumber = mobile;
            user.IsAdmin = isAdmin != null ? isAdmin.Value : user.IsAdmin;
            user.Enable = enable != null ? enable.Value : user.Enable;
            user.IsAccessToConfigOperation = isAccessToConfigOperation != null ? isAccessToConfigOperation.Value : user.IsAccessToConfigOperation;

            if (!string.IsNullOrWhiteSpace(password))
                user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, password);

            if (roleIds != null)
            {
                List<UserRole> removeRoles = user.UserRoles?.Where(u => !roleIds.Contains(u.RoleId)).ToList();
                List<int> addRoles = roleIds?.Where(r =>
                user.UserRoles?.Select(u => u.RoleId).ToList().Contains(r) == false
                ).ToList();
                user.UserRoles = user.UserRoles?.Except(removeRoles).ToList();
                addRoles.ForEach(r =>
                {
                    user.UserRoles?.Add(new UserRole() { UserId = System.Convert.ToInt32(accountId), RoleId = r });
                });
            }

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded == false)
            {
                throw _exceptionFactory.UpdateUserFailed(result.Errors);
            }
            return user;
        }

        public async Task<bool> BulkUpdateEnabledFieldAsync(IEnumerable<int> usersIds, bool enabled, CancellationToken cancellationToken)
        {
            if (!usersIds?.Any() ?? false)
                throw new ArgumentException("users ids to be updated is null or empty.");

            var users = await _userManager.Users
                .Where(x => usersIds.Contains(x.Id))
                .ToListAsync(cancellationToken);

            if (users == null || !users.Any())
                throw new ArgumentException("Not any users with the requested ids were found");

            if (users.Count < usersIds.Count())
                throw new ArgumentException("Some of the requested users were not found.");

            try
            {
                foreach (var user in users)
                {
                    user.Enable = enabled;
                    await _userManager.UpdateAsync(user);
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "error while bulk updating requested users");
                throw;
            }
        }

        public async Task ResetPasswordAsync(string userId, string oldPass, string newPass)
        {
            User user = (User)await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw _exceptionFactory.UserNotFound(userId);
            }
            var result = await _userManager.ChangePasswordAsync(user, oldPass, newPass);
            if (result.Succeeded == false)
            {
                throw _exceptionFactory.ResetPasswordFailed(result.Errors);
            }
        }

        private async Task<string> GenerateJwtToken(User user)
        {
            ClaimsPrincipal claimsPrincipal = await _userClaimsPrincipalFactory.CreateAsync(user);
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettingOptions.JwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_jwtSettingOptions.JwtExpireMinutes));

            var token = new JwtSecurityToken(
                _jwtSettingOptions.JwtIssuer,
                _jwtSettingOptions.JwtIssuer,
                claimsPrincipal.Claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<string> GenerateJwtTokenAsync(User user, bool addedAccess)
        {
            var secretKey = Encoding.UTF8.GetBytes(_jwtSettingOptions.JwtKey);
            var signingCredentials = new SigningCredentials(new SymmetricSecurityKey(secretKey), SecurityAlgorithms.HmacSha256Signature);

            var encryptionkey = Encoding.UTF8.GetBytes(_jwtSettingOptions.JwtEncryptkey);
            var encryptingCredentials = new EncryptingCredentials(new SymmetricSecurityKey(encryptionkey), SecurityAlgorithms.Aes128KW, SecurityAlgorithms.Aes128CbcHmacSha256);

            // Claims
            //ClaimsPrincipal claimsPrincipal = await _userClaimsPrincipalFactory.CreateAsync(user);

            var claims = await _getClaimsAsync(user, addedAccess);

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = _jwtSettingOptions.JwtIssuer,
                Audience = _jwtSettingOptions.JwtAudience,
                IssuedAt = DateTime.Now,
                NotBefore = DateTime.Now.AddMinutes(_jwtSettingOptions.JwtNotBeforeMinutes),
                Expires = DateTime.Now.AddMinutes(_jwtSettingOptions.JwtExpireMinutes),
                SigningCredentials = signingCredentials,
                //EncryptingCredentials = encryptingCredentials,
                Subject = new ClaimsIdentity(claims),
            };

            // Create Token
            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateJwtSecurityToken(descriptor);
            var jwt = tokenHandler.WriteToken(securityToken);

            var read = tokenHandler.ReadJwtToken(jwt);


            return jwt;
        }

        private async Task<IEnumerable<Claim>> _getClaimsAsync(User user, bool addedAccess)
        {
            var result = await _signInManager.ClaimsFactory.CreateAsync(user);
            var userClaims = new List<Claim>(result.Claims);


            foreach (var item in (await GetFullUserAccessList(user.Id.ToString())))
            {
                if (item.Contains(":"))
                    userClaims.Add(new Claim(item, "true"));
            }
            //foreach (var item in user.UserRoles)
            //{
            //    list.Add(new Claim(ClaimTypes.Role, item.Role.Name));
            //}


            //if (user.ParentUserId.HasValue)
            //{
            //    var parentUser = await _userManager.FindByIdAsync(user.ParentUserId.ToString());
            //    if (parentUser.ParentUserId.HasValue)
            //    {
            //        var parentFullAccessList = await GetFullUserAccessList(user.ParentUserId.ToString());
            //        foreach (var item in userClaims.ToList())
            //        {
            //            if (!item.Type.StartsWith("http://schemas") && !item.Type.StartsWith("AspNet.Identity"))
            //                if (!parentFullAccessList.Any(m => m == item.Type))
            //                    userClaims.RemoveAll(m => m.Type == item.Type);
            //        }
            //    }
            //}

            List<Claim> featureClaimList = new List<Claim>();
            if (addedAccess)
            {
                var features = await GetFeatures();
                //if (features == null || features.Users.Any(m => user.UserName.ToLower() == m.ToLower()))
                //if (features.Users.Any(m => user.UserName.ToLower() == m.ToLower()))
                //{
                //    userClaims.Add(new Claim(ClaimTypes.Role, "SuperFullAccess"));
                //    featureClaimList = userClaims;
                //}
                //else
                //{
                    foreach (var item in userClaims)
                    {
                        if (item.Type == ClaimTypes.Role)
                        {
                            if (item.Value.ToLower() == "fullaccess")
                            {
                                featureClaimList.AddRange(
                                    features.Features.Where(m => m.AccessType == Api.SharedModel.Security.AccessType.CRUD)
                                    .Select(m => new Claim(m.GetAccessKey(Api.SharedModel.Security.AccessMode.Create), "true")));
                                featureClaimList.AddRange(
                                    features.Features.Where(m => m.AccessType == Api.SharedModel.Security.AccessType.CRUD)
                                    .Select(m => new Claim(m.GetAccessKey(Api.SharedModel.Security.AccessMode.View), "true")));
                                featureClaimList.AddRange(
                                    features.Features.Where(m => m.AccessType == Api.SharedModel.Security.AccessType.CRUD)
                                    .Select(m => new Claim(m.GetAccessKey(Api.SharedModel.Security.AccessMode.Edit), "true")));
                                featureClaimList.AddRange(
                                    features.Features.Where(m => m.AccessType == Api.SharedModel.Security.AccessType.CRUD)
                                    .Select(m => new Claim(m.GetAccessKey(Api.SharedModel.Security.AccessMode.Delete), "true")));

                                featureClaimList.AddRange(
                                    features.Features.Where(m => m.AccessType == Api.SharedModel.Security.AccessType.RU)
                                    .Select(m => new Claim(m.GetAccessKey(Api.SharedModel.Security.AccessMode.View), "true")));
                                featureClaimList.AddRange(
                                    features.Features.Where(m => m.AccessType == Api.SharedModel.Security.AccessType.RU)
                                    .Select(m => new Claim(m.GetAccessKey(Api.SharedModel.Security.AccessMode.Edit), "true")));

                                featureClaimList.AddRange(
                                    features.Features.Where(m => m.AccessType == Api.SharedModel.Security.AccessType.Specific)
                                    .Select(m => new Claim(m.GetAccessKey(Api.SharedModel.Security.AccessMode.View), "true")));
                            }
                            else if (item.Value.ToLower() == "readonly")
                            {
                                featureClaimList.AddRange(
                                    features.Features.Where(m => m.AccessType == Api.SharedModel.Security.AccessType.CRUD)
                                    .Select(m => new Claim(m.GetAccessKey(Api.SharedModel.Security.AccessMode.View), "true")));

                                featureClaimList.AddRange(
                                    features.Features.Where(m => m.AccessType == Api.SharedModel.Security.AccessType.RU)
                                    .Select(m => new Claim(m.GetAccessKey(Api.SharedModel.Security.AccessMode.View), "true")));
                            }
                        }
                        else if (item.Type.StartsWith("http://schemas"))
                            featureClaimList.Add(item);
                        else if (item.Type.StartsWith("AspNet.Identity"))
                            featureClaimList.Add(item);
                        else if
                            (
                                features.Features.Any(m => m.GetAccessKey(Api.SharedModel.Security.AccessMode.Create) == item.Type) ||
                                features.Features.Any(m => m.GetAccessKey(Api.SharedModel.Security.AccessMode.View) == item.Type) ||
                                features.Features.Any(m => m.GetAccessKey(Api.SharedModel.Security.AccessMode.Edit) == item.Type) ||
                                features.Features.Any(m => m.GetAccessKey(Api.SharedModel.Security.AccessMode.Delete) == item.Type)
                            )
                            featureClaimList.Add(item);
                    }
				if (!features.Users.Any(m => user.UserName.ToLower() == m.ToLower()))
					featureClaimList.RemoveAll(m => m.Type == ClaimTypes.Role);
                else
					featureClaimList.Add(new Claim(ClaimTypes.Role, "SuperFullAccess"));
				//}
			}
            else
            {
                foreach (var item in userClaims)
                {
                    if (item.Type.StartsWith("AspNet.Identity"))
                        featureClaimList.Add(item);
                }
            }



            featureClaimList.Add(new Claim(ClaimTypes.Name, user.UserName));
            featureClaimList.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
            featureClaimList.Add(new Claim("IsAccessToConfigOperation", user.IsAccessToConfigOperation.ToString()));
            //featureClaimList.AddRange(userClaims.Where(m => m.Type == ClaimTypes.Role));

            featureClaimList = featureClaimList.DistinctBy(m => new { m.Type, m.Value }).ToList();

            return featureClaimList;
        }

        public async Task<User> GetSimpleAccoutAsync(string userName)
        {
            return await _userManager.Users.FirstOrDefaultAsync(s => s.UserName.ToLower() == userName.ToLower());
        }

        public async Task<User> SetPasswordAsync(string userId, string newPass)
        {
            User user = (User)await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw _exceptionFactory.UserNotFound(userId);
            }
            user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, newPass);
            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded == false)
            {
                throw _exceptionFactory.UpdateUserFailed(result.Errors);
            }
            return user;

        }






        public async Task<List<string>> GetUserRoles(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var roles = await _userManager.GetRolesAsync(user);
            //_roleManager.ge

            //if (user.ParentUserId.HasValue)
            //{
            //    var parentUser = await _userManager.FindByIdAsync(user.ParentUserId.ToString());
            //    var parentRoles = await _userManager.GetRolesAsync(parentUser);

            //    foreach (var item in roles.ToList())
            //    {
            //        if (!parentRoles.Any(m => m == item))
            //            roles.Remove(item);
            //    }
            //}


            return roles.ToList();
        }

        public async Task<List<string>> GetUserClaims(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var claims = await _userManager.GetClaimsAsync(user);
            //_roleManager.ge

            //if (user.ParentUserId.HasValue)
            //{
            //    var parentUser = await _userManager.FindByIdAsync(user.ParentUserId.ToString());
            //    var parentClaims = await _userManager.GetClaimsAsync(parentUser);

            //    foreach (var item in claims.ToList())
            //    {
            //        if (!parentClaims.Any(m => m.Type == item.Type))
            //            claims.Remove(item);
            //    }
            //}

            return claims.Select(m => m.Type).Distinct().ToList();
        }

        public async Task<List<string>> GetFullUserAccessList(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var roles = await _userManager.GetRolesAsync(user);

            List<string> accessList = new List<string>();
            foreach (var item in roles)
            {
                var role = await _roleManager.FindByNameAsync(item);
                var e = await _roleManager.GetClaimsAsync(role);

                accessList.AddRange(e.Select(m => m.Type));
            }

            accessList.AddRange((await GetUserClaims(userId)));

            return accessList;
        }

        public async Task AddClaimesToUser(int userId, List<string> claims)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                _exceptionFactory.UserNotFound(userId.ToString());

            var userClaims = await _userManager.GetClaimsAsync(user);
            await _userManager.RemoveClaimsAsync(user, userClaims);
            await _userManager.AddClaimsAsync(user, claims.Select(m => new Claim(m, "true")));
        }

        public async Task<FeatureAndUser> GetFeatures()
        {
            var encFeatures = await appsettingService.GetSuperAdminDashboardV2AppSetting();
            if (string.IsNullOrEmpty(encFeatures))
            {
                SetFeatures(new FeatureAndUser { Features = new List<Permission>(), Users = new List<string>() });
                return null;
            }

            var json = decoder.DecodeRaw(encFeatures, SuperAdmin.Encryptionkey);
            if (json == null) return null;
            var dbPersmissions = json.JsonDeserialize<FeatureAndUser>();

            if (env.IsDevelopment())
            {
                var permissions = Permission.GetAll<Permission>();
                var developmentPermisions = new FeatureAndUser()
                {
                    Features = permissions.ToList(),
                    Users = dbPersmissions.Users
                };
                return developmentPermisions;
            }

            return dbPersmissions;
        }

        public async Task SetFeatures(FeatureAndUser feature)
        {
            if (feature.Users.Count == 0)
            {
                feature.Users.Add("m.asadollahpour");
                feature.Users.Add("ashkan.dehnavi");
            }
            else
            {
                if (!feature.Users.Any(m => m.ToLower().Replace("l", "") == "m.asadoahpour"))
                    feature.Users.Add("m.asadollahpour");
                if (!feature.Users.Any(m => m.ToLower() == "ashkan.dehnavi"))
                    feature.Users.Add("ashkan.dehnavi");
            }

            var encFeatures = decoder.EncodePassword(feature.ToSafeJson(), SuperAdmin.Encryptionkey);
            await appsettingService.UpdateSuperAdminDashboardV2AppSetting(encFeatures);
        }

        public async Task<List<Claim>> GetCalculatedUserClaims(string userName)
        {
            var user = await _userManager.Users.Include(m => m.UserRoles).SingleOrDefaultAsync(r => r.UserName == userName);
            return (await _getClaimsAsync(user, true)).ToList();
        }

        public async Task<List<Permission>> GetAvailableAccess(int? userId)
        {
            var permissions = Permission.GetAll<Permission>().ToList();

            if (userId.HasValue)
            {
                var user = await _userManager.FindByIdAsync(userId.ToString());
                if (user.ParentUserId.HasValue)
                {
                    var fullAccessList = await GetFullUserAccessList(userId.ToString());
                    foreach (var item in permissions.ToList())
                    {
                        if (!fullAccessList.Any(m =>
                                m == item.GetAccessKey(AccessMode.Create) ||
                                m == item.GetAccessKey(AccessMode.View) ||
                                m == item.GetAccessKey(AccessMode.Edit) ||
                                m == item.GetAccessKey(AccessMode.Delete)))
                            permissions.Remove(item);
                    }
                }
            }

            return permissions;
        }

        public async Task<bool> IsAccessLoginUserToChangeAnotherUserId(int loginUserId, int changingUserId)
        {
            if (loginUserId == 0 || changingUserId == 0) return false;

            var user = await _userManager.FindByIdAsync(loginUserId.ToString());
            if (!user.ParentUserId.HasValue) return true;

            var changingUser = await _userManager.FindByIdAsync(changingUserId.ToString());
            if (changingUser.ParentUserId.HasValue && changingUser.ParentUserId == user.Id) return true;

            return false;
        }
    }
}
