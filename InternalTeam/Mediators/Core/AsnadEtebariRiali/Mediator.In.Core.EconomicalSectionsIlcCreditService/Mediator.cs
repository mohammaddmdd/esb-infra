using Mediator.In.Core.EconomicalSectionsIlcCreditService.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.EconomicalSectionsIlcCreditService
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";

            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("UnHandeledInflowEx", 0);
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
                    .ExecuteAsync(async () => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<List>());

                if (deserializeResponse is List responseModel)
                {
                    Message message;
                    if (responseModel?.IlcCreditEconomicalSectionsVO == null || !responseModel.IlcCreditEconomicalSectionsVO.Any())
                    {
                        message = await requestManager.GetResultMessageByRsCode(1122);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, null);
                    }
                    else
                    {
                        message = await requestManager.GetThirdPartyResultMessages("Core", responseModel?.IlcCreditEconomicalSectionsVO?.FirstOrDefault()?.RsCode);
                        if (message.RsCode == 1)
                        {
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                        }
                        else
                        {
                            var errorMessage = responseModel?.IlcCreditEconomicalSectionsVO.FirstOrDefault()?.ErrorMessage;
                            if (!string.IsNullOrEmpty(errorMessage))
                            {
                                message.FaMessage = errorMessage;
                            }
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, null);
                        }
                    }
                }
                else
                {
                    var generalModel = deserializeResponse as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel?.rsCode);
                    if (!string.IsNullOrEmpty(generalModel.errorMessage))
                    {
                        message.FaMessage = generalModel.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, null);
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