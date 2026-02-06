using Mediator.Cms.GetCardInformation.Helpers;
using Mediator.Cms.GetCardInformation.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.Cms.GetCardInformation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var cardNumber = Validation.ValidateCardNumber(dispatcherMessage);
                await OutputRequestModel.GenerateOutput(dispatcherMessage, requestManager, cardNumber);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (CheckOwnerMobileNumberException)
            {
                return;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InflowUnhandeledCatch", exception);
                throw new MediatorException("InflowUnhandeledCatch", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic serializedResult = null;
                await Policy<dynamic>
                  .Handle<InvalidOperationException>()
                  .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>())
                  .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CardInfoVO>());


                var noCheckFlowState = dispatcherMessage.GetExtraValue<bool>("NoCheckFlowState"); //if called from external dont break flowstate
                if (serializedResult is CardInfoVO)
                {
                    var model = serializedResult as CardInfoVO;
                    if (model.RsCode.ToLower() == "success")
                    {
                        var message = await requestManager.GetMessageWithCmsResponse(model.RsCode, model.InputData);

                        // Set successModel
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, model).ToJson();
                        dispatcherMessage.SetExtraValue("MainAccountNumber", model.MainAccountNumber);
                        dispatcherMessage.SetExtraValue("DepositNumberOrIBAN", model.MainAccountNumber);
                        dispatcherMessage.SetExtraValue("NationalCode", model.Nin);
                        dispatcherMessage.SetExtraValue("MobileNumber", model.Mobile);
                    }
                    else
                    {
                        var message = await requestManager.GetMessageWithCmsResponse(model.RsCode, model.InputData);
                        if (!string.IsNullOrEmpty(model.Message))
                            message.FaMessage = model.Message; 

                        dispatcherMessage.EndPointResponse = ResultModel.Create(message).ToJson();

                        if (!noCheckFlowState)
                            dispatcherMessage.FlowState = false;
                    }
                }
                else
                {
                    var model = serializedResult as ResponseVO;
                    var message = await requestManager.GetMessageWithCmsResponse(model.RsCode, model.InputData);

                    if (!string.IsNullOrEmpty(model.Message))
                        message.FaMessage = model.Message;

                    dispatcherMessage.EndPointResponse = ResultModel.Create(message).ToJson();

                    if (!noCheckFlowState)
                        dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.SetExtraValue("CardInformation", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutflowUnhandeledCatch", ex);
                throw new MediatorException("OutflowUnhandeledCatch", 0);
            }
        }
    }
}
