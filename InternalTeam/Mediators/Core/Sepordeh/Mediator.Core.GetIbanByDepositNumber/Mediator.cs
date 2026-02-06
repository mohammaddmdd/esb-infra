using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Core.GetIbanByDepositNumber.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Core.GetIbanByDepositNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, requestItem);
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
                dynamic deserializedResult = null;

                await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                if (deserializedResult is ResponseModel iBANInfoVO)
                {
                    var message = await requestManager.GetThirdPartyResultMessages("core", iBANInfoVO.RsCode);
                    if (message.RsCode == 1)
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, iBANInfoVO.Iban);
                    else
                    {
                        if (!string.IsNullOrEmpty(iBANInfoVO.ErrorMessage))
                        {
                            message.FaMessage = iBANInfoVO.ErrorMessage;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    }
                }
                else
                {
                    var response = deserializedResult as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("core", response.rsCode);
                    if (!string.IsNullOrEmpty(response.errorMessage))
                    {
                        message.FaMessage = response.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }

                var isPureService = dispatcherMessage.MediatorNamespaces.Count == 1;
                if (!isPureService)
                {
                    dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("outfowExc", ex);
                throw new MediatorException("outfowExc", 0);
            }
        }
    }
}
