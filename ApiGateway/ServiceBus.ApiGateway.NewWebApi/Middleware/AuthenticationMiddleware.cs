using ServiceBus.ApiGateway.Business;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Authentication;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Authentication;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Models;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Infra;
using ServiceBus.ApiGateway.NewWebApi.Helper;
using System.Diagnostics;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.NewWebApi.Middleware
{
    public class AuthenticationMiddleware
	{
		#region properties & constructors
		private readonly EsbRequestDelegate _next;
		private readonly ILogger _logger;

		public AuthenticationMiddleware(EsbRequestDelegate next, ILogger<AuthenticationMiddleware> logger)
		{
			_next = next;
			_logger = logger;
		}
		#endregion

		public async Task Invoke(RequestContext requestContext, IRequestManager requestManager, IAuthenticationHandlerFactory authenticationHandler)
		{
			using var activity = ObservabilityHelper.AddToTrace("AuthenticationMiddleware", ActivityKind.Internal, tracePriority: ActivityPriority.Medium);
			var requestResponse = requestContext.GetRequestResponse();

			if (requestResponse.HttpRequestCallType == HttpRequestCallType.AsyncCall)
				AuthenticateSelfCall(requestContext, requestResponse);
			else
				await AuthenticateOriginalCall(requestContext, requestManager, authenticationHandler, requestResponse);

			activity.SetActivityTag("ClientId", requestContext.User?.GetClientId());
			_logger.LogWithState($"Current request ClientId is: {requestContext.User?.GetClientId()}", requestResponse?.Module?.RequestModuleApi?.LogState);
			await _next(requestContext);
		}
		#region private methods
		private void AuthenticateSelfCall(RequestContext requestContext, RequestResponseModel requestResponse)
		{
			_logger.LogWithState("Authenticate SelfCall", requestResponse?.Module?.RequestModuleApi?.LogState);
			SelfAuthentication(requestContext, requestResponse);
		}

		private async Task AuthenticateOriginalCall(RequestContext requestContext, IRequestManager requestManager, IAuthenticationHandlerFactory authenticationHandler, RequestResponseModel requestResponse)
		{
			var authenticateResult = await AuthenticateAsync(requestContext, requestResponse.Module, authenticationHandler, requestManager);
			requestResponse.Client = (ClientModel)authenticateResult.ClientModel;

			await CheckIfClientIpInValidRange(requestResponse, requestManager);

			//requestContext.SetRequestResponse(requestResponse);
		}

		private async Task CheckIfClientIpInValidRange(RequestResponseModel requestResponse, IRequestManager requestManager)
		{
			if (!requestResponse.Client.Ips.Any())
				return;

			if (requestResponse.Client.Ips.Contains(requestResponse.RequestSenderIp))
			{
				ValidateIpDateTimes(requestResponse.RequestSenderIp, requestResponse.Client);

				return;
			}

			if (SystemSettings.RequestManagerOptions.GrantAccessAutomatically)
			{
				await requestManager.AddIpAddressForClient(requestResponse.Client, requestResponse.Module, requestResponse.RequestSenderIp);
				return;
			}

			throw ServiceBusClientException.ClientNotInValidRangeIp(requestResponse.RequestSenderIp);
		}

		private async Task<AuthenticateResult> AuthenticateAsync(RequestContext context, ModuleModel module, IAuthenticationHandlerFactory authenticationHandler, IRequestManager requestManager)
		{
			_logger.LogTrace("Try to Aut");

			var headers = context.Request.Headers;
			var oAuth2Header = headers.GetValue("OAuth-2")?.FirstOrDefault();
			var authenticationSchema = module.AuthenticationSchema;
			if (!string.IsNullOrEmpty(module.RequestModuleApi?.AuthenticationSchema))
			{
				authenticationSchema = module.RequestModuleApi.AuthenticationSchema;
			}

			if (string.IsNullOrWhiteSpace(oAuth2Header))
			{
				var validOAuthHeaders = SystemSettings.RequestManagerOptions.ValidOAuthHeaders;
				var validItems = !string.IsNullOrWhiteSpace(validOAuthHeaders) ? validOAuthHeaders.SplitString(",").ToList() : null;

				if (validItems != null && validItems.Any())
					foreach (var item in validItems)
					{
						var splitedItem = item.SplitString(":");
						var isExistValidAuthHeader = headers.Keys.Any(x => x.Equals(splitedItem[0], StringComparison.OrdinalIgnoreCase));
						if (isExistValidAuthHeader && context.Request.Path.ToString().Trim('/').Equals(splitedItem[1].Trim('/'), StringComparison.OrdinalIgnoreCase))
						{
							AddHeader(headers, "OAuth-2", headers.GetValue(splitedItem[0])?.FirstOrDefault());
							authenticationSchema = "Mediator.Authentication.OAuth2";
							break;
						}
					}
			}
			else
				authenticationSchema = "Mediator.Authentication.OAuth2";

			var authenticateResult = await authenticationHandler.CreateHandler(authenticationSchema, module?.RequestModuleApi?.LogState).AuthenticateAsync(context, requestManager, _logger);
			if (authenticateResult == null || authenticateResult.Properties == null)
				throw ServiceBusClientException.AuthenticationFailed;

			if (authenticateResult.Properties.Items.ContainsKey("ErrorMessage") &&
				authenticateResult.Properties.Items.ContainsKey("ErrorCode") &&
				authenticateResult.Properties.Items.ContainsKey("LogMessage"))
			{
				var errorMessage = authenticateResult.Properties.Items["ErrorMessage"];
				var errorCode = authenticateResult.Properties.Items["ErrorCode"];
				var logMessage = authenticateResult.Properties.Items["LogMessage"];

				throw new ClientException(new ExceptionMessage(errorCode, logMessage, errorMessage, "AuthenticationFailed"), System.Net.HttpStatusCode.Unauthorized);
			}
			if (authenticateResult.Succeeded)
			{
				context.User.AddIdentities(authenticateResult.Principal.Identities);

				_logger?.SuccessfulAuthentication(context.User.GetClientId(), module.AuthenticationSchema.ToString());
				return authenticateResult;
			}
			_logger.LogWithState("Auth finished.", module?.RequestModuleApi?.LogState);
			throw ServiceBusClientException.AuthenticationFailed;

		}

		private void SelfAuthentication(RequestContext context, RequestResponseModel requestResponse)
		{
			var claims = new List<Claim>
				{
					new Claim(Constants.Claims.ApiKey, requestResponse.Client.ApiKey),
					new Claim(Constants.Claims.CustomerId, requestResponse.Client.CustomerId.ToString(), ClaimValueTypes.Integer32),
					new Claim(Constants.Claims.ClientId, requestResponse.Client.Id.ToString(), ClaimValueTypes.Integer32)
				};
			var identity = new ClaimPrincipal(new List<ClaimIdentity>() { new ClaimIdentity(claims, "SelfAuth") });
			var authenticateResult = new AuthenticationTicket(identity, "SelfAuth");


			authenticateResult.Principal.Identity.IsAuthenticated = true;

			if (authenticateResult.Principal.Identity.IsAuthenticated)
			{
				context.User.AddIdentity(authenticateResult.Principal.Identities.FirstOrDefault());
				_logger?.SuccessfulAuthentication(context.User.GetClientId(), requestResponse.Module.AuthenticationSchema.ToString());
			}
			_logger.LogWithState("Auth finished.", requestResponse?.Module?.RequestModuleApi?.LogState);
		}

		private static void AddHeader(IHeaderDictionary headerDictionary, string headerKey, string headerValue)
		{
			if (!headerDictionary.ContainsKey(headerKey))
				headerDictionary.Add(headerKey, new string[] { headerValue });
			else
				headerDictionary[headerKey] = new string[] { headerValue };
		}

		private void ValidateIpDateTimes(string senderIp, ClientModel client)
		{
			if (!client.ClientIps?.Any() ?? false)
				return;

			ClientIpModel matchedClientip = client.ClientIps.FirstOrDefault(x => x.IpAddress == senderIp);

			var activeFrom = matchedClientip.ActiveFrom;
			var activeUntil = matchedClientip.ActiveUntil;

			// if no datetime is defined it means valid by default
			if (activeFrom == null && activeUntil == null)
				return;

			var exception = ServiceBusClientException.ClientIpDateTimeForbidden(senderIp, activeFrom, activeUntil);

			// activeFrom date must be in the past or today, not future
			if (activeFrom != null && activeFrom.Value > DateTime.Now)
			{
				throw exception;
			}

			// activeUntil date must be in the future or today, not past
			if (activeUntil != null && activeUntil.Value < DateTime.Now)
			{
				throw exception;
			}
		}
		#endregion
	}
}