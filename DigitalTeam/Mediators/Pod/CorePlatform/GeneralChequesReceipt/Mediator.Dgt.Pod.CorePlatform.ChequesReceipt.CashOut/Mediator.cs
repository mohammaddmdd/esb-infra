using Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.CashOut.Models;
using Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.CashOut.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.CashOut
{
    /// <summary>
    /// ESBDGT-805
    ///  سرویس جنرال بابت صدور سند وصول چک- فراخوانی سرویس  CashOut
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var _output = OutPutRequestModel.Create(inputRequestModel, ConstVariables.CashOutItemTrxType, dispatcherMessage.StaticValues[Settings.DestinationDocumentItemType].ToSafeString()).ToSafeJson();

                dispatcherMessage.SecondaryBodyBytes = _output.ConvertToBytes();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateInFlow - Model Send To CashOutService: {_output}");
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


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{ConstVariables.MediatorName}".ToLower(), dispatcherMessage.EndPointResponse.ToSafeString());

                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf(ConstVariables.ResultMediator);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {

                logger.MediatorOutFlowCatch($"Unhandled - {ex.Message}", ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }

    }
}
