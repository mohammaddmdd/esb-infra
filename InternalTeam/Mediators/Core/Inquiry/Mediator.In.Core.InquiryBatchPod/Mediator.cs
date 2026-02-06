using Mediator.In.Core.InquiryBatchPod.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;


namespace Mediator.In.Core.InquiryBatchPod
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                inputRequestModel.TransactionIdList =  dispatcherMessage.GetExtraValue<List<string>>("TransactionIds");
                dispatcherMessage.DbRequest = OutputRequestModel.CreateRequestModel(inputRequestModel, dispatcherMessage);

                logger.LogInformation(@$"TransactionIds are : {inputRequestModel.TransactionIdList.ToSafeJson()}");
                logger.LogInformation(@$"CommandText is : {dispatcherMessage.DbRequest.CommandText}");
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<List<ResponseModel>>();

                if ((response == null || !response.AnyNotNull()))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1108);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message, null);
                }

                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message, response);
                }

                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
