using Mediator.In.Satna.SearchSatnaDetails.FindSourceIban.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;


namespace Mediator.In.Satna.SearchSatnaDetails.FindSourceIban
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>(); 
                if (string.IsNullOrEmpty(inputRequestModel.SourceDepositNumberOrIban))
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }

                bool isIban = inputRequestModel.SourceDepositNumberOrIban.ToUpper().StartsWith("IR");
                if (isIban)
                {
                    dispatcherMessage.SetExtraValue("SOURCE_IBAN_FOR_SATNA", inputRequestModel.SourceDepositNumberOrIban);
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }
                else
                {
                    dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.CreateGetIbanByDepositNumberRequestModel(inputRequestModel).ToSafeJson().ConvertToBytes();
                    logger.LogInformation("Api/GetIbanByDepositNumber called");
                    dispatcherMessage.ContentType = "application/json";
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                }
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
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                if (responseModel != null && responseModel.IsSuccess && !string.IsNullOrEmpty(responseModel.Iban))
                {
                    dispatcherMessage.SetExtraValue("SOURCE_IBAN_FOR_SATNA", responseModel.Iban);
                }
                else
                {
                    logger.LogInformation("GetIbanByDepositNumber is unSuccess");
                    dispatcherMessage.FlowState = false;
                }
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