using Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Result.Models.CustomerSignatureOutput;
using Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Result.Models.GetBusinessInfoResponses;
using Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Result.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.Pod.CorePlatform.GetDepositInfo.Result
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var extractData = JsonConvert.DeserializeObject<Models.Result>(dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.AccountIntegrityWithSignResultMediator}"));

                if(extractData== null)
                    throw new MediatorException("GetDepositInfoResultExtraInfoIsNull", extractData.RsCode, extractData.ErrorList);

                if (!extractData.IsSuccess) 
                {
                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{ConstVariables.AccountIntegrityWithSignResultMediator}", dispatcherMessage.EndPointResponse.ToSafeString());
                    throw new MediatorException("GetDepositInfoResultMediatorDataIsNull", extractData.RsCode, extractData.ErrorList);
                }
                else
                {
                    var responceExtract = JsonConvert.DeserializeObject<Response>(dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixResponse}-{ConstVariables.GetDepositInfoResultMediator}"));

                    if (responceExtract == null)
                        throw new MediatorException("GetDepositInfoResponsemediatorDataIsNull", (int)RsCodeTypes.UnknownError);

                    var output = OutputRequest.Create(responceExtract);

                    dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{ConstVariables.GetCustomerSignatureMediator.ToUpper()}", output.Outputs.ToSafeJson());

                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.GetCustomerSignatureMediator);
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
