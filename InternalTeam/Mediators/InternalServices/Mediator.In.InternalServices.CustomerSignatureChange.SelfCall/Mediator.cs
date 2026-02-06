using Mediator.In.InternalServices.CustomerSignatureChange.SelfCall.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.InternalServices.CustomerSignatureChange.SelfCall
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var searchSignatureForCustomerByNumber = dispatcherMessage.GetExtraValue<string>("Response-Mediator.In.Core.OpeningLongTermDeposit.Start".ToUpper());
                var responseModel = searchSignatureForCustomerByNumber.JsonDeserialize<SearchSignatureForCustomerByNumberResponseModel>();
                if (responseModel.IsSuccess && !string.IsNullOrEmpty(responseModel.ResultData?.IdentificationDocInfo?.FirstOrDefault()?.Signature))
                {
                    //Flow continue
                    dispatcherMessage.IsPreMediationStep = true;
                    var mediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.OpeningLongTermDeposit.OpenDeposit");
                    dispatcherMessage.MediatorIndex = mediatorIndex;
                }
                else
                {
                    //Call Api/CustomerSignatureChange
                    var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                    dispatcherMessage.SecondaryBodyBytes = new CustomerSignatureChangeRequestModel
                    {
                        CustomerNumber = inputRequestModel.NewSignatures.FirstOrDefault(),
                        Signature = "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"

                    }.ToSafeJson().ConvertToBytes();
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
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<CustomerSignatureChangeResultModel>();
                if (!responseModel.IsSuccess)
                {
                    logger.LogWarning($@"CustomerSignatureChange response: {responseModel.ToSafeJson()}");
                    if (responseModel.RsCode == 1673)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(5435);
                        responseModel.RsCode = message.RsCode;
                        responseModel.Message = message.FaMessage;
                        dispatcherMessage.EndPointResponse = new BaseESBResult
                        {
                            IsSuccess = false,
                            Message = message.FaMessage,
                            RsCode = message.RsCode
                        }.ToSafeJson();
                    }
                    dispatcherMessage.FlowState = false;
                }
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
