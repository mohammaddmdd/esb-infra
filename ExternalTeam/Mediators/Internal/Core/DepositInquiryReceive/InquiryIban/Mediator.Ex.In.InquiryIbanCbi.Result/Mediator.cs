using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Threading.Tasks;


namespace Mediator.Ex.In.InquiryIbanCbi.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            InquiryResultModel response = null;
            ExtraResponseModel extraValues = null;
            string accountStatus = "06";
            try
            {
                var responseBody = dispatcherMessage.GetExtraValue<string>("InquiryIbanResponse");
                extraValues = dispatcherMessage.GetExtraValue<string>("ExtraRequestModel")?.JsonDeserialize<ExtraResponseModel>() ?? new ExtraResponseModel();

                if (string.IsNullOrWhiteSpace(responseBody))
                {
                    throw new MediatorException("InquiryIbanResponse is null", 1038);
                }

                var internalExtraValues = ExtraInternalResponseModel.Set(dispatcherMessage);

                response = responseBody.JsonDeserialize<InquiryResultModel>();
                if (response.RsCode == 1 && response.ResultData != null)
                {
                    accountStatus = response.ResultData.AccountStatus;
                    dispatcherMessage.EndPointResponse = ResponseModel.Set(response, extraValues, accountStatus).ToJson();
                }
                else
                {
                    accountStatus = internalExtraValues.AccountStatus;
                    dispatcherMessage.EndPointResponse = ResponseModel.Set(response, extraValues, accountStatus, internalExtraValues.PaymentCodeValid).ToJson();
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                SetCatchBlockEndPointResponse(dispatcherMessage, response, extraValues, accountStatus);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                SetCatchBlockEndPointResponse(dispatcherMessage, response, extraValues, accountStatus);
            }
        }

        private static void SetCatchBlockEndPointResponse(DispatcherMessage dispatcherMessage, InquiryResultModel response, ExtraResponseModel extras, string accountStatus)
        {
            dispatcherMessage.EndPointResponse = ResponseModel.Set(response, extras, accountStatus).ToJson();
            dispatcherMessage.FlowState = false;
        }
    }
}
