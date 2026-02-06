using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using ServiceBus.Dashboard.Core.Business.Entities;
using ServiceBus.Dashboard.Core.Business.Services;
using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Core.Business.Filter
{
    public class DynamicAuthorizationFilter<TDbContext, TUser> : DynamicAuthorizationFilter<TDbContext, TUser, IdentityRole, string,
        IdentityUserClaim<string>, IdentityUserRole<string>,
        IdentityUserLogin<string>, IdentityRoleClaim<string>, IdentityUserToken<string>>
        where TDbContext : IdentityDbContext<TUser>
        where TUser : IdentityUser
    {
        public DynamicAuthorizationFilter(
            DynamicAuthorizationOptions authorizationOptions,
            TDbContext dbContext,
            IRoleService roleService,
            UserManager<User> userManager
        ) : base(authorizationOptions, dbContext, roleService, userManager)
        {
        }
    }

    public class DynamicAuthorizationFilter<TDbContext, TUser, TRole, TKey, TUserClaim, TUserRole, TUserLogin, TRoleClaim, TUserToken> : IAsyncAuthorizationFilter
        where TDbContext : IdentityDbContext<TUser, TRole, TKey, TUserClaim, TUserRole, TUserLogin, TRoleClaim, TUserToken>
        where TUser : IdentityUser<TKey>
        where TRole : IdentityRole<TKey>
        where TKey : IEquatable<TKey>
        where TUserClaim : IdentityUserClaim<TKey>
        where TUserRole : IdentityUserRole<TKey>
        where TUserLogin : IdentityUserLogin<TKey>
        where TRoleClaim : IdentityRoleClaim<TKey>
        where TUserToken : IdentityUserToken<TKey>

    {
        private readonly DynamicAuthorizationOptions _authorizationOptions;
        private readonly TDbContext _dbContext;
        private readonly IRoleService _roleService;
        private readonly UserManager<User> _userManager;

        public DynamicAuthorizationFilter(
            DynamicAuthorizationOptions authorizationOptions,
            TDbContext dbContext,
            IRoleService roleService,
            UserManager<User> userManager
        )
        {
            _authorizationOptions = authorizationOptions;
            _roleService = roleService;
            _userManager = userManager;
            _dbContext = dbContext;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (!IsProtectedAction(context))
                return;

            if (!IsUserAuthenticated(context))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var userName = context.HttpContext.User.Identity.Name;
            var adminUser = _userManager.Users.Where(x => x.IsAdmin).Select(x => x.UserName).ToList();
            if (adminUser.Any())
            {
                userName = userName ?? adminUser.FirstOrDefault();
                if (adminUser.Contains(userName))
                    return;
            }
            var actionId = GetActionId(context);

            var roles = await (
                from user in _dbContext.Users
                join userRole in _dbContext.UserRoles on user.Id equals userRole.UserId
                join role in _dbContext.Roles on userRole.RoleId equals role.Id
                where user.UserName == userName
                select Convert.ToInt32(role.Id)
            ).ToArrayAsync();

            if (await _roleService.HasAccessToActionAsync(actionId, roles))
                return;
            context.Result = new ForbidResult();
        }


        private static bool IsProtectedAction(AuthorizationFilterContext context)
        {
            if (context.Filters.Any(item => item is IAllowAnonymousFilter))
                return false;

            var controllerActionDescriptor = context.ActionDescriptor as ControllerActionDescriptor;
            if (controllerActionDescriptor == null)
                return false;

            var controllerTypeInfo = controllerActionDescriptor.ControllerTypeInfo;
            var actionMethodInfo = controllerActionDescriptor.MethodInfo;

            var authorizeAttribute = controllerTypeInfo.GetCustomAttribute<AuthorizeAttribute>();
            if (authorizeAttribute != null)
                return true;

            authorizeAttribute = actionMethodInfo.GetCustomAttribute<AuthorizeAttribute>();
            if (authorizeAttribute != null)
                return true;

            return false;
        }

        private static bool IsUserAuthenticated(AuthorizationFilterContext context)
        {
            return context.HttpContext.User.Identity.IsAuthenticated;
        }

        private static string GetActionId(AuthorizationFilterContext context)
        {
            var controllerActionDescriptor = (ControllerActionDescriptor)context.ActionDescriptor;
            var controller = controllerActionDescriptor.ControllerName;
            var action = controllerActionDescriptor.ActionName;

            return $"{action}";
        }
    }
}
