using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Proxy.Chakad.DigitalSignatureReq.Helpers;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Proxy.Chakad.DigitalSignatureReq.Models;
using Mediator.Proxy.Chakad.DigitalSignatureReq.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;

namespace Mediator.Proxy.Chakad.ChequeIssue
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var url = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.URL).ToSafeString();
                var useOriginal = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UseOriginal).ToSafeBool();
                var splitUrl = url.SplitString(";");

                if (useOriginal || inputRequest.Signers is null || inputRequest.Signers.Count == 0)
                {
                    logger.LogInformation($"ChequeIssue Proxy useOrg:{useOriginal} | Signers:{inputRequest?.Signers?.Count()}");
                    var orgUrl = splitUrl[0].SplitString(":");
                    dispatcherMessage.SetEndPoint(orgUrl[1], true);
                }
                else
                {
                    logger.LogInformation($"ChequeIssue Proxy useOrg:{useOriginal} ");

                    var appUrl = splitUrl[1].SplitString(":");
                    dispatcherMessage.SetEndPoint(appUrl[1], true);
                }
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

    }
}
