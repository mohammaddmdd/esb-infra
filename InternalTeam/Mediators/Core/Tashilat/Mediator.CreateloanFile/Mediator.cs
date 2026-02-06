using Mediator.CreateloanFile.Helpers;
using Mediator.CreateloanFile.Models;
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

namespace Mediator.CreateloanFile
{
    public class Meditor : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestContent = dispatcherMessage.BodyBytes.ConvertToString();
                var requestItem = requestContent.JsonDeserialize<RequestModel>();
                Validator.ValidateRequest(requestItem);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, requestItem);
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
                dynamic deserializeResponse = null;

                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                switch (deserializeResponse)
                {
                    case ResponseModel result:
                        {
                            var message = await requestManager.GetThirdPartyResultMessages("Core", result.LoanFileVOList.rsCode);
                            if (message.RsCode == 1)
                            {
                                dispatcherMessage.EndPointResponse = ResultModel.Create(message, result);
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(result.LoanFileVOList?.errorMessage))
                                {
                                    message.FaMessage = result.LoanFileVOList.errorMessage;
                                }
                                dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                            }
                            break;
                        }
                    case GeneralVO generalVo:
                        {
                            var message = await requestManager.GetThirdPartyResultMessages("Core", generalVo.rsCode);
                            if (!string.IsNullOrEmpty(generalVo.errorMessage))
                            {
                                message.FaMessage = generalVo.errorMessage;
                            }
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                            break;
                        }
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
