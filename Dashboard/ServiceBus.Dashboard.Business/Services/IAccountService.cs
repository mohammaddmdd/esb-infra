using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Account.Models;
using ServiceBus.Dashboard.Api.SharedModel.Security;
using ServiceBus.Dashboard.Core.Business.Entities;

namespace ServiceBus.Dashboard.Core.Business.Services
{
    public interface IAccountService
    {
        Task<string> LoginAsync(string userName, string password);
        Task<string> GetAccessToken(string userName);
        Task<int> CreateAccountAsync(string userName, string password, bool enable,bool IsAdmin, string role, bool isAccessToConfigOperation, int? parentUserId);
        Task DeleteAccoutAsync(string accountId);
        Task ChangeAccountRolesAsync(string userId, List<string> roleNames);
        Task<List<User>> GetAccoutsAsync(int? loginUserId);
        Task<User> GetAccoutAsync(string userId);
        Task ResetPasswordAsync(string userId, string oldPass, string newPass);
        Task<User> UpdateAccoutAsync(string accountId, string userName, string email, string mobile, bool? IsAdmin = null, string password = null, bool? enable = null, List<int> roles = null, bool? isAccessToConfigOperation = null);
        Task<bool> BulkUpdateEnabledFieldAsync(IEnumerable<int> usersIds, bool enabled, CancellationToken cancellationToken);
        Task<string> GenerateJwtTokenAsync(User user, bool addedAccess);
        Task<User> GetSimpleAccoutAsync(string userName);
        Task<User> SetPasswordAsync(string userId, string newPass);
        Task<List<string>> GetUserRoles(string userId);
        Task<List<string>> GetUserClaims(string userId);
        Task<List<string>> GetFullUserAccessList(string userId);
        Task AddClaimesToUser(int userId, List<string> claims);
        Task SetSuperAdmin(string description, string value, string userName);
        Task SetFeatures(FeatureAndUser feature);
        Task<FeatureAndUser> GetFeatures();
        Task<List<Claim>> GetCalculatedUserClaims(string userName);
        Task<List<Permission>> GetAvailableAccess(int? userId);
        public Task<bool> IsAccessLoginUserToChangeAnotherUserId(int loginUser, int changingUserId);
    }
}
