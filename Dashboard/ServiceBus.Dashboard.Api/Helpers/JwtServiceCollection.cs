using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using ServiceBus.Dashboard.Api.Exceptions;
using ServiceBus.Dashboard.Api.Handlers;
using ServiceBus.Dashboard.Core.Business.Entities;
using ServiceBus.Dashboard.Core.Business.Exceptions;
using ServiceBus.Dashboard.Core.Business.Options;
using ServiceBus.Dashboard.Core.Business.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Helpers
{
    public static class JwtServiceCollection
    {
        public static void AddJwtAuthentication(this IServiceCollection services, JwtSettingOptions jwtSettings)
        {
			services.AddAuthentication(options =>
			{
				options.DefaultAuthenticateScheme = "MultiAuth";
				options.DefaultChallengeScheme = "MultiAuth";
			})            
            .AddJwtBearer("SSOJwt", options =>
            {
				options.Authority = jwtSettings.Sso_Url;
				options.RequireHttpsMetadata = false;
				//options.MetadataAddress = "https://sso.tps.ir/.well-known/openid-configuration"; -- not works, not standard sso configs
				options.TokenValidationParameters.IssuerSigningKeys = new[]
				{
					new JsonWebKey(jwtSettings.Sso_Jwks)
				};

				options.TokenValidationParameters.ValidateAudience = false;
				options.TokenValidationParameters.ValidateIssuer = false;

				options.Events = new JwtBearerEvents
				{
					OnAuthenticationFailed = context =>
					{
						return Task.CompletedTask;
					}
				};
			})
			.AddJwtBearer("LocalJwt", options =>
			{
				var secretkey = Encoding.UTF8.GetBytes(jwtSettings.JwtKey);
				var encryptionkey = Encoding.UTF8.GetBytes(jwtSettings.JwtEncryptkey);

				var validationParameters = new TokenValidationParameters
				{
					ClockSkew = TimeSpan.Zero, // default: 5 min
					RequireSignedTokens = true,

					ValidateIssuerSigningKey = true,
					IssuerSigningKey = new SymmetricSecurityKey(secretkey),

					RequireExpirationTime = true,
					ValidateLifetime = true,

					ValidateAudience = true, //default : false
					ValidAudience = jwtSettings.JwtAudience,

					ValidateIssuer = true, //default : false
					ValidIssuer = jwtSettings.JwtIssuer,

					TokenDecryptionKey = new SymmetricSecurityKey(encryptionkey)
				};

				options.RequireHttpsMetadata = false;
				options.SaveToken = true;
				options.TokenValidationParameters = validationParameters;
				options.Events = new JwtBearerEvents
				{
					OnAuthenticationFailed = context =>
					{
						//var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(JwtBearerEvents));
						//logger.LogError("Authentication failed.", context.Exception);

						//if (context.Exception != null)
						//	throw new ExceptionHandler(HttpStatusCode.Unauthorized, "Authentication failed.");

						return Task.CompletedTask;
					},
					OnTokenValidated = async context =>
					{
						var SignInManager = context.HttpContext.RequestServices.GetRequiredService<SignInManager<User>>();
						var userRepository = context.HttpContext.RequestServices.GetRequiredService<IAccountService>(); // Service Locator

						var claimsIdentity = context.Principal.Identity as ClaimsIdentity;
						if (claimsIdentity.Claims?.Any() != true)
							context.Fail("This token has no claims.");

						var securityStamp = claimsIdentity.FindFirstValue(new ClaimsIdentityOptions().SecurityStampClaimType);
						if (!securityStamp.Any())
							context.Fail("This token has no secuirty stamp");

						//Find user and token from database and perform your custom validation
						var userId = claimsIdentity.GetUserId<string>();
						var user = await userRepository.GetAccoutAsync(userId);

						//if (user.SecurityStamp != securityStamp)
						//    context.Fail("Token secuirty stamp is not valid.");

						//var validatedUser = await SignInManager.ValidateSecurityStampAsync(context.Principal);
						//if (validatedUser == null)
						//    context.Fail("Token secuirty stamp is not valid.");

						//if (!user.IsActive)
						//    context.Fail("User is not active.");

						//await userRepository.UpdateLastLoginDateAsync(user, context.HttpContext.RequestAborted);
					},
					OnChallenge = context =>
					{
						//var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(JwtBearerEvents));
						//logger.LogError("OnChallenge error", context.Error, context.ErrorDescription);

						if (context.AuthenticateFailure == null)
							throw new UnAuthorizedException("Authenticate failure.", "خطا در احراز هویت", false);
						throw new UnAuthorizedException("You are unauthorized to access this resource.", "عدم دسترسی به سرویس", true);

						//return Task.CompletedTask;
					}
				};
			})
			.AddScheme<AuthenticationSchemeOptions, MultiAuthHandler>("MultiAuth", options => { });
        }

    }
}
