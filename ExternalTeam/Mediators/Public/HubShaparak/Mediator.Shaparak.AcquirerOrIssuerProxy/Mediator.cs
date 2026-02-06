using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Shaparak.AcquirerOrIssuerProxy
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var property = JObject.Parse(dispatcherMessage.BodyBytes.ConvertToString()).Properties().ToList();
                var panProp = property.FirstOrDefault(x => x.Name.ToLower() == "sourcepan");
                var cardIdProp = property.FirstOrDefault(x => x.Name.ToLower() == "cardid");

                if (panProp == null && cardIdProp == null)
                    throw new MediatorException("Pan/CardIdIsNull", 1038);

                var edqamBins = (dispatcherMessage.ApiOptions["EdqamBins"] ?? string.Empty).SplitString(",");

                if (panProp != null && !string.IsNullOrEmpty(panProp.Value.ToString()) &&
                    (panProp.Value.ToString().StartsWith(dispatcherMessage.ApiOptions["FirstBin"]) ||
                     panProp.Value.ToString().StartsWith(dispatcherMessage.ApiOptions["SecondBin"]) ||
                     edqamBins.Any(x => panProp.Value.ToString().StartsWith(x))))
                {
                    dispatcherMessage.SetEndPoint(dispatcherMessage.StaticValues["Ex-Issuer-Endpoint"], true);
                }
                else if (cardIdProp != null && !string.IsNullOrEmpty(cardIdProp.Value.ToString()))
                {
                    if (dispatcherMessage.RequestResponse.RequestUrl.Contains("CardTransfer", StringComparison.OrdinalIgnoreCase))
                    {
                        var autoVerify = dispatcherMessage.ApiOptions["Ex-Hub-CardTransfer-AutoVerify"].ToSafeBool();
                        var autoVerifyProp = property.FirstOrDefault(x => x.Name.ToLower() == "autoverify");

                        if (autoVerifyProp != null && !string.IsNullOrWhiteSpace(autoVerifyProp.Value.ToString()))
                            autoVerify = Convert.ToBoolean(autoVerifyProp.Value);

                        if (autoVerify)
                            dispatcherMessage.SetEndPoint(dispatcherMessage.StaticValues["Ex-AutoVerify-Endpoint"], true);
                        else
                            dispatcherMessage.SetEndPoint(dispatcherMessage.StaticValues["Ex-Acquirer-Endpoint"], true);
                    }
                    else
                        dispatcherMessage.SetEndPoint(dispatcherMessage.StaticValues["Ex-Acquirer-Endpoint"], true);
                }
                else
                    throw new MediatorException("Pan/CardIdIsEmpty", 1038);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException me)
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
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
