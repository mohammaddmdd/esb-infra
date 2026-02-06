using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Infra.Authorize.Basic;
using ServiceBus.ApiGateway.Infra.Authorize.OAuth;
using ServiceBus.ApiGateway.Infra.Handlers.Interface;

namespace ServiceBus.ApiGateway.Infra.Handlers
{
    public class AuthorizeHandler : IAuthorizeHandler
    {
        #region properties & constructors
        private readonly ILogger _logger;
        private readonly IRequestManager _requestManager;
        private readonly IBasicAuthorize _basicAuthorize;
        private readonly IOAuthAuthorize _oAuthAuthorize;
        private readonly ILimitationHandler _limitationHandler;
        public AuthorizeHandler(
            ILogger<AuthorizeHandler> logger,
            IRequestManager requestManager,
            IBasicAuthorize basicAuthorize,
            IOAuthAuthorize oAuthAuthorize,
            ILimitationHandler limitationHandler)
        {
            _logger = logger;
            _requestManager = requestManager;
            _basicAuthorize = basicAuthorize;
            _oAuthAuthorize = oAuthAuthorize;
            _limitationHandler = limitationHandler;
        }

        #endregion

        public async Task<SubscriptionModel> EvaluationAsync(RequestResponseModel requestResponse, List<string> oAuthScopes = null)
        {
            var subscriptionModel = oAuthScopes != null
                    ? await _oAuthAuthorize.EvaluationAsync(requestResponse, oAuthScopes)
                    : await _basicAuthorize.EvaluationAsync(requestResponse);

            await _limitationHandler.IsValidRequest(requestResponse, subscriptionModel);

            return subscriptionModel;
        }

        public async Task<bool> EvaluationByAuthSchemaAsync(RequestResponseModel requestResponse)
        {
            switch (requestResponse.Module.AuthenticationSchema)
            {
                //case AuthenticationSchema.NoAuth:
                //    break;
                //case AuthenticationSchema.DigitalSignature:
                //    break;
                //case AuthenticationSchema.JwtToken:
                //    break;
                //case AuthenticationSchema.CIF:
                //    break;

                case "Mediator.Authentication.BaicAuth": 
                    {
                        await AuthorizeByBasicAuthSchema(requestResponse);
                        break;
                    }
                //case AuthenticationSchema.HttpBasicAuthenticationVer01:
                //    break;
                //case AuthenticationSchema.HttpBasicAuthenticationVer02:
                //    break;
                //case AuthenticationSchema.ClientIp:
                //    break;
                default:
                    break;
            }

            return true;
        }

        #region PrivateMethods

        private async Task<bool> AuthorizeByBasicAuthSchema(RequestResponseModel requestResponse)
        {
            if (!await _requestManager.CheckClientInfoServiceAccess(requestResponse, BasicAuthSchemaGetGateType(requestResponse.RequestBodyBytes)))
            {
                object[] dataArray =
                {
                    "description", @"",
                    "errorCode", "101001",
                    "errorMessage", "شما مجوز دسترسی به این سرویس را ندارید",
                    "exceptionDate", DateTime.Now.GetShamsiDateString(),
                    "exceptionTime", DateTime.Now.GetTimeString()
                };
                throw ASManagerGateException.NotLoginError("شما مجوز دسترسی به این سرویس را ندارید", "NO_ACCESS", dataArray);
            }

            return true;
        }

        private string BasicAuthSchemaGetGateType(byte[] bodyBytes)
        {
            try
            {
                var stream = new MemoryStream(bodyBytes);
                var element = XElement.Load(stream);

                var clientString = element.Descendants().SingleOrDefault(n => n.Name.LocalName.ToLower() == "clientinfo")?.ToSafeString();
                if (string.IsNullOrWhiteSpace(clientString)) return null;

                //Because some xml has 2 sequence
                var clientInfoXml = element.Descendants().SingleOrDefault(n => n.Name.LocalName.ToLower() == "clientinfo");
                return clientInfoXml?.Descendants().SingleOrDefault(n => n.Name.LocalName.ToLower() == "gatetype")?.Value;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return null;
        }

        #endregion

    }
}
