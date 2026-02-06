using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using Polly;
using Mediator.Cms.GetCustomerCardsList.Models;
using Mediator.Cms.GetCustomerCardsList.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Cms.GetCustomerCardsList
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var customerNumber = dispatcherMessage.GetExtraValue<string>("CustomerNumber");
                InputRequestModel inputRequestModel;

                if (string.IsNullOrEmpty(customerNumber))
                {
                    inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                }
                else
                {
                    inputRequestModel = new InputRequestModel { CustomerNumber = customerNumber };
                }
                Validator.ValidateInputs(dispatcherMessage, inputRequestModel);
                OutputRequestModel.GenerateCMSRequest(dispatcherMessage, inputRequestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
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
                  .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<CardsOfCustomerListVO>());

                if (serializedResult is CardsOfCustomerListVO)
                {
                    var model = serializedResult as CardsOfCustomerListVO;
                    if (model.RsCode.ToLower() == "success")
                    {
                        var message = await requestManager.GetMessageWithCmsResponse(model.RsCode, model.InputData);
                        dispatcherMessage.EndPointResponse = StandardResultModel.Create(message, model);
                    }
                    else
                    {
                        var message = await requestManager.GetMessageWithCmsResponse(model.RsCode, model.InputData);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    var model = serializedResult as ResponseVO;
                    var message = await requestManager.GetMessageWithCmsResponse(model.RsCode, model.InputData);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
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