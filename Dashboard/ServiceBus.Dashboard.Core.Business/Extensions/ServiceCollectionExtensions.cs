using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using ServiceBus.Dashboard.Core.Business.Builder;
using ServiceBus.Dashboard.Core.Business.Entities;
using ServiceBus.Dashboard.Core.Business.Filter;
using System;

namespace ServiceBus.Dashboard.Core.Business.Extensions

{
    public static class ServiceCollectionExtensions
    {
        public static IDynamicAuthorizationBuilder AddDynamicAuthorization<TDbContext>(this IServiceCollection services,
            Action<DynamicAuthorizationOptions> options)
            where TDbContext : DbContext
        {
            var dynamicAuthorizationOptions = new DynamicAuthorizationOptions();
            options.Invoke(dynamicAuthorizationOptions);
            services.AddSingleton(dynamicAuthorizationOptions);

            var baseType = typeof(TDbContext).BaseType;
            var paramsLength = baseType.GetGenericArguments().Length;
            Type userType;

            switch (paramsLength)
            {
                case 1:
                    userType = baseType.GetGenericArguments()[0];
                    DynamicAuthorizationOptions.UserType = userType;
                    DynamicAuthorizationOptions.RoleType = typeof(Role);
                    DynamicAuthorizationOptions.KeyType = typeof(int);
                    services.Configure<MvcOptions>(mvcOptions =>
                    {
                        mvcOptions.Filters.Add(typeof(DynamicAuthorizationFilter<,>).MakeGenericType(typeof(TDbContext), userType));
                    });
                    break;

                case 8:
                    userType = baseType.GetGenericArguments()[0];
                    var roleType = baseType.GetGenericArguments()[1];
                    var keyType = baseType.GetGenericArguments()[2];
                    var userClaim = baseType.GetGenericArguments()[3];
                    var userRole = baseType.GetGenericArguments()[4];
                    var userLogin = baseType.GetGenericArguments()[5];
                    var roleClaim = baseType.GetGenericArguments()[6];
                    var userToken = baseType.GetGenericArguments()[7];
                    DynamicAuthorizationOptions.UserType = userType;
                    DynamicAuthorizationOptions.RoleType = roleType;
                    DynamicAuthorizationOptions.KeyType = keyType;
                    DynamicAuthorizationOptions.UserClaim = userClaim;
                    DynamicAuthorizationOptions.UserRole = userRole;
                    DynamicAuthorizationOptions.UserLogin = userLogin;
                    DynamicAuthorizationOptions.RoleClaim = roleClaim;
                    DynamicAuthorizationOptions.UserToken = userToken;
                    services.Configure<MvcOptions>(mvcOptions =>
                    {
                        mvcOptions.Filters.Add(typeof(DynamicAuthorizationFilter<,,,,,,,,>)
                            .MakeGenericType(typeof(TDbContext), userType, roleType, keyType, userClaim, userRole, userLogin, roleClaim, userToken));
                    });
                    break;
            }

            services.AddSingleton<IControllerDiscoveryService, ControllerDiscoveryService>();

            IDynamicAuthorizationBuilder builder = new DynamicAuthorizationBuilder(services);

            DynamicAuthorizationOptions.DbContextType = typeof(TDbContext);

            return builder;
        }
    }
}
