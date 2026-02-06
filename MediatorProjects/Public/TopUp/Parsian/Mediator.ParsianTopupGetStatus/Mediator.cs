using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.ParsianTopupGetStatus.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-3161
namespace Mediator.ParsianTopupGetStatus
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var request = requestContent.JsonDeserialize<Request>();
            var orgCodeLenght = CommonHelper.GetConfig(dispatcherMessage, "Ex-ParsianTopup-OrgCodeLenght").ToSafeInt();

            if (IsBadRequest(request, dispatcherMessage.Client.OrganizationCodes, orgCodeLenght))
            {
                var message = await requestManager.GetResultMessageByRsCode(1149);
                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    Message = message.FaMessage
                }.ToJson();
                return;
            }

            var mediatorOptions = await requestManager.GetMediatorServiceOptions();
            var username = mediatorOptions["ParsianTopupUsername"];
            var password = mediatorOptions["ParsianTopupPassword"];

            var auth = $"{username}:{password}";
            var authHeader = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(auth));
            dispatcherMessage.RequestHeaders.Add("Authorization", new string[] { authHeader });
            dispatcherMessage.ContentType = "application/json";
        }        

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
            Message message;
            if (response.TransactionStatusCode == 0 && response.TransactionId != 0)
                message = await requestManager.GetResultMessageByRsCode(1);
            else
                message = await requestManager.GetThirdPartyResultMessages("ParsianTopup", response.TransactionStatusCode.ToString());

            string result;
            if (message.RsCode == 1)
                result = new
                {
                    IsSuccess = true,
                    message.RsCode,
                    Message = message.FaMessage,
                    TransactionId = response.TransactionId.ToSafeString()
                }.ToJson();
            else
                result = new
                {
                    IsSuccess = false,
                    message.RsCode,
                    Message = message.FaMessage,
                }.ToJson();

            dispatcherMessage.EndPointResponse = result;
            dispatcherMessage.ContentType = "application/json";
        }

        private static bool IsBadRequest(Request request, List<string> organizationCodes, int orgCodeLenght)
        {
            var referenceId = request.ReferenceId.ToSafeString();

            if (string.IsNullOrEmpty(referenceId) || referenceId?.Length > 12 || referenceId?.Length < 8)
                return true;

            var orgCode = orgCodeLenght > 0 ? referenceId[..orgCodeLenght] : referenceId[..4];
            return !organizationCodes.Any() || !organizationCodes.Contains(orgCode);
        }
    }
}
