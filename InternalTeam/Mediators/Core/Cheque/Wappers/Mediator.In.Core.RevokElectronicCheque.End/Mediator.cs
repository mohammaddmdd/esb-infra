using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Linq;
using Mediator.In.Core.RevokElectronicCheque.End.Models;

namespace Mediator.In.Core.RevokElectronicCheque.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var digitalSignatureResponse = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.IN.SSO.DIGITALSIGNATUREREQUEST");
                var ResultModel = digitalSignatureResponse.JsonDeserialize<ResultModel>();
                if (ResultModel != null)
                {
                    if (ResultModel.RsCode == 1)
                    {
                        var digitalSignatureRequest = dispatcherMessage.GetExtraValue<string>($"REQUEST-MEDIATOR.IN.SSO.DIGITALSIGNATUREREQUEST");
                        var RequestModel = digitalSignatureRequest.JsonDeserialize<ResponseModel>();
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, RequestModel);
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.ToJson();
                    }
                }
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
