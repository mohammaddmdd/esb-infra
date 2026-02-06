using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
namespace Mediator.Cms.GetCardGroups
{
    public class Mediator : IMediator
    {

        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                await CheckBadRequest(requestManager, request);
                
                await AddCmsUserPassTo(dispatcherMessage, requestManager);
                AddCmsServiceNameTo(dispatcherMessage);
                ExtractRequestModelTo(dispatcherMessage, request);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region privatemethods
        private async Task CheckBadRequest(IRequestManager requestManager, RequestModel request)
        {
            if (request.IsValid())
                return;

            var message = await requestManager.GetResultMessageByRsCode(1038);
            throw new MediatorException(message.FaMessage, message.RsCode);
        }

        private async Task AddCmsUserPassTo(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var mediatorOptions = dispatcherMessage.ApiOptions;

            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>()
            {
                {"userName", mediatorOptions["CMSHttpUsername"]},
                {"password", mediatorOptions["CMSHttpPassword"]},
            };
        }

        private void AddCmsServiceNameTo(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.EndPointModel.QueryStrings.Add("serviceName", "getCardGroups");
        }

        private void ExtractRequestModelTo(DispatcherMessage dispatcherMessage, RequestModel request)
        {
            dispatcherMessage.EndPointModel.QueryStrings.Add("firstResult", request.FirstResult.ToString());
            dispatcherMessage.EndPointModel.QueryStrings.Add("maxResult", request.MaxResult.ToString());

            if (request.CardServiceProfileCode != null)
                dispatcherMessage.EndPointModel.QueryStrings.Add("cardServiceProfileCode", request.CardServiceProfileCode.ToString());

            if (request.Code != null)
                dispatcherMessage.EndPointModel.QueryStrings.Add("code", request.Code.ToString());

            if (request.ProductTypeCode != null)
                dispatcherMessage.EndPointModel.QueryStrings.Add("productTypeCode", request.ProductTypeCode.ToString());

            if (request.ParentCode != null)
                dispatcherMessage.EndPointModel.QueryStrings.Add("parentCode", request.ParentCode.ToString());

            if (request.FeeProfileCode != null)
                dispatcherMessage.EndPointModel.QueryStrings.Add("feeProfileCode", request.FeeProfileCode.ToString());

            if (request.DefPin2ValidationType != null)
                dispatcherMessage.EndPointModel.QueryStrings.Add("defPin2ValidationType", request.DefPin2ValidationType.ToString());

            if (request.ExtendingCardType != null)
                dispatcherMessage.EndPointModel.QueryStrings.Add("extendingCardType", request.ExtendingCardType.ToString());

            if (request.ChangeCVV2InExtend != null)
                dispatcherMessage.EndPointModel.QueryStrings.Add("changeCVV2InExtend", request.ChangeCVV2InExtend.ToString());

            if (request.IsActive != null)
                dispatcherMessage.EndPointModel.QueryStrings.Add("isActive", request.IsActive.ToString());

            if (request.IsPassShouldBeChanged != null)
                dispatcherMessage.EndPointModel.QueryStrings.Add("isPassShouldBeChanged", request.IsPassShouldBeChanged.ToString());

            if (request.ValidIntervalForExtendExpireDateFrom != null)
                dispatcherMessage.EndPointModel.QueryStrings.Add("validIntervalForExtendExpireDateFrom", request.ValidIntervalForExtendExpireDateFrom.ToString());

            if (request.ValidIntervalForExtendExpireDateTo != null)
                dispatcherMessage.EndPointModel.QueryStrings.Add("validIntervalForExtendExpireDateTo", request.ValidIntervalForExtendExpireDateTo.ToString());

            if (request.DefPin1ValidationType != null)
                dispatcherMessage.EndPointModel.QueryStrings.Add("defPin1ValidationType", request.DefPin1ValidationType.ToString());

            if (!string.IsNullOrEmpty(request.Name))
                dispatcherMessage.EndPointModel.QueryStrings.Add("name", request.Name);

            if (!string.IsNullOrEmpty(request.DepositType))
                dispatcherMessage.EndPointModel.QueryStrings.Add("depositType", request.DepositType);

        }
        #endregion

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            CmsResponse response = null;
            await Policy<CmsResponse>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<FailedResponseModel>())
                .ExecuteAsync(async () => response = await dispatcherMessage.EndPointResponse.XmlDeserialize<CardGroupListResponseVO>());

            var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);

            dispatcherMessage.EndPointResponse = response.ExtractResponse(message);

            dispatcherMessage.ContentType = "application/json";
        }
    }
}