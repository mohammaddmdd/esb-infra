using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Shaparak.FinalizeAggregator.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Shaparak.FinalizeAggregator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {                
                var payaResult = dispatcherMessage.GetExtraValue<string>(MediatorConst.PayaResult);
                var satnaResult = dispatcherMessage.GetExtraValue<string>(MediatorConst.SatnaResult);
                               
                if (!string.IsNullOrWhiteSpace(satnaResult))
                {
                    var payaResultArray = JArray.Parse(payaResult);
                    var satnaResultArray = JArray.Parse(satnaResult);
                    var result = payaResultArray.Concat(satnaResultArray);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else                                    
                    dispatcherMessage.EndPointResponse = payaResult;
                                
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                var message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                throw new MediatorException(message.EnMessage, message.RsCode);
            }
        }
    }
}