using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.Dashboard.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Base64Url = ServiceBus.ApiGateway.Core.Business.TokenCryptography.Base64Url;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class OAuthService : IOAuthService
    {
        private readonly IDashboardCacheService cacheService;
        private readonly OAuthSettingOption oAuthSettingOption;
        private readonly IGlobalRequestManager globalRequestManager;
        private readonly ILogger _Logger;


        public OAuthService(
            IDashboardCacheService cacheService,
            OAuthSettingOption oAuthSettingOption,
            IGlobalRequestManager globalRequestManager,
            ILogger<OAuthService> logger)
        {
            this.cacheService = cacheService;
            this.oAuthSettingOption = oAuthSettingOption;
            this.globalRequestManager = globalRequestManager;
            _Logger = logger;
        }

        public async Task<OAuthResponseModel> GetTokenAsync()
        {
            var serverUrl = oAuthSettingOption.OAuth_ServerUrl;
            var clientId = oAuthSettingOption.OAuth_ClientId;
            var clientSecret = oAuthSettingOption.OAuth_ClientSecret;
            var scope = oAuthSettingOption.OAuth_Scope;
            if (serverUrl.IndexOf("/api") > 0)
                serverUrl = serverUrl.Substring(0, serverUrl.IndexOf("/api"));

            var url = $@"{serverUrl}/oauth/token";
            var oAuthResponseModel = new OAuthResponseModel();

            var param = new Dictionary<string, string>
            {
                   {"grant_type","client_credentials"},
                   {"client_id", clientId},
                   {"client_secret",clientSecret},
                   { "scope", scope},
            };

            var httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod("POST"),
                RequestUri = new Uri(url),
                Content = new FormUrlEncodedContent(param)
            };

            var response = await globalRequestManager.SendRequestAsync(httpRequest, new TimeSpan(0, 5, 20));
            _Logger.LogInformation($"Get Token response : {response}");
            oAuthResponseModel.IsSucceed = response.IsSuccessStatusCode;
            oAuthResponseModel.Content = response.Content;

            if (response.IsSuccessStatusCode && !string.IsNullOrEmpty(response.Content))
            {
                var tokenProperty = JObject.Parse(response.Content).Properties().SingleOrDefault(x => x.Name == "access_token");
                if (tokenProperty != null)
                {
                    var tokenParts = tokenProperty.Value.ToSafeString().Split('.');
                    var payloadBytes = Base64Url.Decode(tokenParts[1]);
                    var payloadJson = Encoding.UTF8.GetString(payloadBytes);
                    var jti = JObject.Parse(payloadJson).Properties().SingleOrDefault(x => x.Name == "jti");
                    oAuthResponseModel.ResultData = jti.Value.ToSafeString();
                }

            }
            return oAuthResponseModel;
        }

        public async Task<OAuthResponseModel> GetAccessTokenAsync()
        {
            var serverUrl = oAuthSettingOption.OAuth_ServerUrl;
            var clientId = oAuthSettingOption.OAuth_ClientId;
            var clientSecret = oAuthSettingOption.OAuth_ClientSecret;
            var scope = oAuthSettingOption.OAuth_Scope;
            if (serverUrl.IndexOf("/api") > 0)
                serverUrl = serverUrl.Substring(0, serverUrl.IndexOf("/api"));

            var url = $@"{serverUrl}/oauth/token";
            var oAuthResponseModel = new OAuthResponseModel();

            var param = new Dictionary<string, string>
            {
                   {"grant_type","client_credentials"},
                   {"client_id", clientId},
                   {"client_secret",clientSecret},
                   { "scope", scope},
            };

            var httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod("POST"),
                RequestUri = new Uri(url),
                Content = new FormUrlEncodedContent(param)
            };

            var response = await globalRequestManager.SendRequestAsync(httpRequest, new TimeSpan(0, 5, 20));
            _Logger.LogInformation($"Get Token response : {response}");
            oAuthResponseModel.IsSucceed = response.IsSuccessStatusCode;
            oAuthResponseModel.Content = response.Content;

            if (response.IsSuccessStatusCode && !string.IsNullOrEmpty(response.Content))
            {
                var tokenProperty = JObject.Parse(response.Content).Properties().SingleOrDefault(x => x.Name == "access_token");
                if (tokenProperty != null)
                   
                    oAuthResponseModel.ResultData = tokenProperty.Value.ToSafeString();
            }
            return oAuthResponseModel;
        }

        public async Task<OAuthResponseModel> AddScopeAsync(OAuthScopeCreateModel oAuthScopeCreateModel)
        {
            var serverUrl = oAuthSettingOption.OAuth_ServerUrl;
            var param = new Dictionary<string, string>
            {
                   {"value",oAuthScopeCreateModel.Name},
                   {"description", oAuthScopeCreateModel.Description},
                   {"restricted",  oAuthScopeCreateModel.Restricted.ToString()},
                   {"defaultScope",  oAuthScopeCreateModel.DefaultScope.ToString()},
            };

            var url = $@"{serverUrl}/scopes/resource";
            var oAuthResponseModel = new OAuthResponseModel();

            var httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod("POST"),
                RequestUri = new Uri(url),
                Content = new FormUrlEncodedContent(param) //new StringContent(string.Empty, Encoding.UTF8, "application/x-www-form-urlencoded")
            };

            httpRequest.Headers.Add("cache-control", "no-cache");
            httpRequest.Headers.Add("authorization", "Bearer " + oAuthScopeCreateModel.Token);

            var response = await globalRequestManager.SendRequestAsync(httpRequest, new TimeSpan(0, 5, 20));
            oAuthResponseModel.Content = response.Content;
            if (response.HttpStatusCode == (int)HttpStatusCode.Created)
                oAuthResponseModel.IsSucceed = true;
            else
            if (response.HttpStatusCode == 226) //(int)HttpStatusCode.IMUsed used for duplicate
                oAuthResponseModel.IsSucceed = true;

            return oAuthResponseModel;
        }

        public async Task<OAuthResponseModel> DeleteScopeAsync(OAuthScopeDeleteModel oAuthScopeDeleteModel)
        {
            var serverUrl = oAuthSettingOption.OAuth_ServerUrl;
            var url = $@"{serverUrl}/scopes/resource/" + oAuthScopeDeleteModel.Name;//?"+ "&value={body.value}&description={body.description}";
            var oAuthResponseModel = new OAuthResponseModel();

            var httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod("DELETE"),
                RequestUri = new Uri(url),
                Content = new StringContent(string.Empty, Encoding.UTF8, "application/x-www-form-urlencoded")
            };
            httpRequest.Headers.Add("cache-control", "no-cache");
            httpRequest.Headers.Add("authorization", "Bearer " + oAuthScopeDeleteModel.Token);
            _Logger.LogInformation($"delete scope Request : {httpRequest.ToJson()}");
            var response = await globalRequestManager.SendRequestAsync(httpRequest, new TimeSpan(0, 5, 20));
            _Logger.LogInformation($"delete scope Response : {response.ToJson()}");
            oAuthResponseModel.IsSucceed = response.IsSuccessStatusCode;
            oAuthResponseModel.Content = response.Content;
            return oAuthResponseModel;
        }

    }
}