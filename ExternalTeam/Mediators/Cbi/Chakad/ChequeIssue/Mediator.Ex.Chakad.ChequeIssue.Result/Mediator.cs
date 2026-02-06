using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Chakad.ChequeIssue.Result.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Chakad.ChequeIssue.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var chequeIssueResponse = dispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.EX.CHAKAD.CHEQUEISSUE");
                var chakadCode = dispatcherMessage.GetExtraValue<string>($"Ex-Chakad-ErrorCode");
                if (!string.IsNullOrWhiteSpace(chequeIssueResponse))
                {
                    var response = chequeIssueResponse.JsonDeserialize<Response>();
                    var result = EsbResult.Create(response, chakadCode);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();
                }
                else
                    throw new MediatorException("ChequeIssueResponseIsNull", 0);

                dispatcherMessage.ContentType = "application/json";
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
