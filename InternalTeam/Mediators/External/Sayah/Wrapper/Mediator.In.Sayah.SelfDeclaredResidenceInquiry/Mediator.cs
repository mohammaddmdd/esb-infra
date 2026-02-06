using Mediator.In.Sayah.SelfDeclaredResidenceInquiry.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Sayah.SelfDeclaredResidenceInquiry
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var isPostalCodeNeeded = dispatcherMessage.ApiOptions.TryGetValue("Esb-in-IsPostalCodeNeeded", out var mustHasPostCode);
                if (isPostalCodeNeeded && mustHasPostCode.ToSafeBool())
                {
                    if (string.IsNullOrEmpty(inputRequest.Customer.PostCode))
                    {
                        var errorItems = new List<ErrorItem>();
                        errorItems.Add(new ErrorItem { Code = 3064, ParamName = $"Customer.PostCode", ParamPath = $"Customer.PostCode" });
                        throw new MediatorException("Invalid request body.", 1038, errorItems);
                    }
                    else
                    {
                        dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(inputRequest).ToSafeJson().ConvertToBytes();
                        logger.LogInformation("Urbanization/SelfDeclaredResidenceInquiry called");

                        dispatcherMessage.RequestHeaders.TryAdd("UseCache", new string[] { "1" });
                    }

                }

                else
                    dispatcherMessage.IsPreMediationStep = true;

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

                if (responseModel == null)
                {
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.ContentType = "application/json";
                    return; 
                }
                else if (!responseModel.IsSuccess || responseModel.ResultData == null)
                {
                    dispatcherMessage.FlowState = false;
                    dispatcherMessage.ContentType = "application/json";
                    return;
                }

                if ( responseModel.ResultData.ResidentVerification == null || !(responseModel.ResultData.ResidentVerification?.IsVerified).ToSafeBool())
                {
                    var message = await requestManager.GetResultMessageByRsCode(5310);

                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    logger.LogInformation("SelfDeclaredResidenceInquiry is Success");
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
