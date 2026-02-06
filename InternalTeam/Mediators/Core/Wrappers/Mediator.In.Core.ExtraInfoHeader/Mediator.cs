using Mediator.In.Core.ExtraInfoHeader.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Web;

namespace Mediator.In.Core.ExtraInfoHeader
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                if (inputRequestModel.SystemMetaData.AnyNotNull())
                {
                    var extraInfo = new List<ExtraInfo>
                    {
                        new() { EXTRA_INFO_KEY = "TrxClientId", EXTRA_INFO_VALUE = dispatcherMessage.Client.ApiKey },
                        new() { EXTRA_INFO_KEY = "TrxClientName", EXTRA_INFO_VALUE = dispatcherMessage.Client.Name },
                    };

                    foreach (var item in inputRequestModel.SystemMetaData)
                    {
                        extraInfo.Add(new ExtraInfo { EXTRA_INFO_KEY = item.Key, EXTRA_INFO_VALUE = item.Value });
                    }

                    string encodedResult = HttpUtility.UrlEncode(extraInfo.ToJson());

                    if (!dispatcherMessage.RequestHeaders.ContainsKey("EXTRA-INFO-HEADER"))
                    {
                        dispatcherMessage.RequestHeaders.Add("EXTRA-INFO-HEADER", [encodedResult]);
                    }
                    else
                    {
                        dispatcherMessage.RequestHeaders["EXTRA-INFO-HEADER"] = [encodedResult];
                    }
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
    }
}
