using Mediator.Dgt.Pod.CorePlatform.GetCustomerAccounts.Result.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.Pod.CorePlatform.GetCustomerAccounts.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var extractData = JsonConvert.DeserializeObject<Models.Result>(dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.AccountIntegrityWithSignResultMediator}"));

                if(extractData==null)
                    throw new MediatorException("GetCustomerAccountsBusinessExtractDataIsNull", extractData.RsCode, extractData.ErrorList);

                if (!extractData.IsSuccess) 
                {
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{ConstVariables.AccountIntegrityWithSignResultMediator}", dispatcherMessage.EndPointResponse.ToSafeString());
                    throw new MediatorException("GetCustomerAccountsBusinessDataIsNull", extractData.RsCode, extractData.ErrorList);
                }
                else
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.DepositPodSignListMediator);
                    
                }

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

    }
}
