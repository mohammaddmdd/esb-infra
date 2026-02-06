using Mediator.IPG.Report.Models;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Report.DbLayer.Services;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.IPG.Report
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                //TODO : Switch For Other Transactions
                var ipgService = new IpgTransactionServices(dispatcherMessage, logger, requestManager, cacheService);
                var response = await ipgService.GetByTrxId(inputRequest.TransactionId);

                logger.LogInformation($"Response Is ==> {response?.ToSafeJson()}");

                if (response?.Any() == true)
                {                    
                    var lastTran = response.OrderBy(s => s.TransactionDate).LastOrDefault();
                    var isTransactionRevesed = lastTran != null && lastTran.TransKind > 2000 && lastTran.IsSuccess == 1;

                    var message = await requestManager.GetResultMessageByRsCode(response.Any() ? 1 : 1055);
                    var result = Result.Create(message, response, isTransactionRevesed);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();                    
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(1055);
                    var result = Result.Create(message);
                    dispatcherMessage.EndPointResponse = result.ToSafeJson();                    
                }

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
