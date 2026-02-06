using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Safteh.MyPromissoryInquery.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResultModels;
using Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResponseModels;
using HeaderHelper = Mediator.Ex.Safteh.MyPromissoryInquery.Helpers.HeadersHelper;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.Safteh.MyPromissoryInquery
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var saftehToken = dispatcherMessage.GetExtraValue<string>("SaftehToken");
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Set(inputRequest).ToSafeJson();
                var headersKeyValues = new Dictionary<string, string>
                {
                    { "terminalId", dispatcherMessage.ApiOptions["SaftehTerminalId"] },
                    { "token", saftehToken },
                    { "clientInfo", inputRequest.ClientInfo },
                };

                HeaderHelper.AddOrUpdateRange(dispatcherMessage, headersKeyValues);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("SimataResponseIsNull", 0);

                Message message;

                if (response.ResCode == 1 && (response.Info == null || !response.Info.Any()))
                    message = await requestManager.GetResultMessageByRsCode(1122);
                else
                {
                    message = response.ResCode == 1
                         ? await requestManager.GetResultMessageByRsCode(1)
                         : await requestManager.GetThirdPartyResultMessages("Simata", response?.ResCode.ToSafeString());
                }

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response?.ResMessage))
                    message.FaMessage = response?.ResMessage;

                dispatcherMessage.EndPointResponse = Result.Set(message, message.RsCode == 1 || message.RsCode == 1122 ? response : null).ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException me)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
