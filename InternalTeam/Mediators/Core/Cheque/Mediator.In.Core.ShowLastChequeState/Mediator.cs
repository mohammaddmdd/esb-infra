using Mediator.In.Core.ShowLastChequeState.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.ShowLastChequeState
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(requestModel, dispatcherMessage);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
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
                dynamic serializeResult = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());
                if (serializeResult is ResponseModel responseModel)
                {
                    if (responseModel == null || responseModel.ChequeSearchReturnVO == null || !responseModel.ChequeSearchReturnVO.Any())
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1122);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                    else
                    {
                        var firstResponse = responseModel.ChequeSearchReturnVO.FirstOrDefault();
                        var message = await requestManager.GetThirdPartyResultMessages("Core", firstResponse.rsCode);
                        if (message.RsCode == 1)
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                        else
                        {
                            message.FaMessage = string.IsNullOrEmpty(firstResponse.errorMessage) ? message.FaMessage : firstResponse.errorMessage;
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        }
                    }
                }
                else
                {
                    var model = serializeResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model?.rsCode);
                    message.FaMessage = string.IsNullOrEmpty(model?.errorMessage) ? message.FaMessage : model?.errorMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
