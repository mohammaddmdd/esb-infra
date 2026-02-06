using Mediator.In.CI.IntlAccMoneyGroupXferReq.End.Helper;
using Mediator.In.CI.IntlAccMoneyGroupXferReq.End.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;

namespace Mediator.In.CI.IntlAccMoneyGroupXferReq.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;

                var issueDocumentValue = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.CORE.ISSUEDOCUMENT") ?? throw new MediatorException("IssueDocument response is null", 0);
                var baseResultModel = issueDocumentValue.JsonDeserialize<BaseResultModel>();

                var requestItem = dispatcherMessage.GetExtraValue<string>("requestItem");
                var inputRequest = requestItem.JsonDeserialize<InputRequestModel>();

                var sequenceNumber = dispatcherMessage.GetExtraValue<string>("sequenceNumber");

                if (baseResultModel.IsSuccess)
                {
                    string billPaymentResultValue = dispatcherMessage.GetExtraValue<string>("BillPaymentResult") ?? throw new MediatorException("BillPaymentResult is null", 0);
                    var billPaymentResult = billPaymentResultValue.JsonDeserialize<BillPaymentResult>();

                    var otherInfo = dispatcherMessage.GetExtraValue<string>("DepositList");
                    var issueDocOtherInfo = otherInfo.JsonDeserialize<List<IssuDocOtherInfoModel>>();

                    dispatcherMessage.EndPointResponse = CommonHelper.GenerateTypedResponse(billPaymentResult, baseResultModel, issueDocOtherInfo, inputRequest, sequenceNumber);
                }
                else
                {
                    dispatcherMessage.EndPointResponse = CommonHelper.SetErrorResponse(baseResultModel.Message);
                }


                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
            }
            catch (MediatorException exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                var message = await requestManager.GetResultMessageByRsCode(exception.RsCode);
                dispatcherMessage.EndPointResponse = CommonHelper.SetErrorResponse(message.FaMessage);
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                dispatcherMessage.EndPointResponse = CommonHelper.SetErrorResponse("خطای داخلی");
            }
        }

    }
}