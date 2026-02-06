using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Threading.Tasks;
using Mediator.In.Core.SearchHoldersChequeState.Models;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.SearchHoldersChequeState
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, inputRequestModel);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                dynamic deserializedResult = null;
                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<List>());

                if (deserializedResult is List responseModel)
                {
                    Message message;
                    if (responseModel.ApiChequeDepositSearchResultVO == null || !responseModel.ApiChequeDepositSearchResultVO.Any())
                    {
                        message = await requestManager.GetResultMessageByRsCode(1122);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    }
                    else
                    {
                        var firstItem = responseModel.ApiChequeDepositSearchResultVO.FirstOrDefault();
                        if (firstItem.RsCode == "-1" || firstItem.RsCode.ToUpper() == "CHQ_1")
                        {
                            if (!string.IsNullOrEmpty(firstItem.ErrorMessage))
                            {
                                message = await requestManager.GetResultMessageByRsCode(1122);
                                message.FaMessage = firstItem.ErrorMessage;
                                dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                            }
                            else
                            {
                                message = await requestManager.GetResultMessageByRsCode(1);
                                dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel);
                            }                     
                        }
                        else
                        {
                            message = await requestManager.GetThirdPartyResultMessages("Core", firstItem.RsCode);
                            if (!string.IsNullOrEmpty(firstItem.ErrorMessage))
                            {
                                message.FaMessage = firstItem.ErrorMessage;
                            }
                            dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                        }
                    }
                }
                else
                {
                    var model = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", model?.rsCode);
                    if (!string.IsNullOrEmpty(model.errorMessage))
                    {
                        message.FaMessage = model.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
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
