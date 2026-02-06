using Mediator.In.Core.TransferPodToPasargad.End.Models;
using Mediator.In.Core.TransferPodToPasargad.End.Models.Helper;
using Mediator.In.Core.TransferPodToPasargad.End.Models.ResultModels;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.TransferPodToPasargad.End
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var issueDocumentResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.CORE.ISSUEDOCUMENT");
                var podTransferResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.EX.POD.PODTRANSFER");

                if(CommonHelper.GetConfig(dispatcherMessage,"TransferType") == "WITHDRAWALFROMPODFORPOLPAY")
                {
                    podTransferResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.ISSUEDOCUMENT");
                }

                ResultIssueDocument issueDocModel;
                ResultPodTransfer podTransferModel = new ResultPodTransfer();

                if (!string.IsNullOrEmpty(issueDocumentResponse))
                {
                    issueDocModel = issueDocumentResponse.JsonDeserialize<ResultIssueDocument>();
                }
                else
                {
                    logger.LogWarning("IssueDocument response is null.");
                    throw new MediatorException("IssueDocument response is null.", 0);
                }

                if (!string.IsNullOrEmpty(podTransferResponse))
                {
                    if (!string.IsNullOrEmpty(podTransferResponse))
                        podTransferModel = podTransferResponse.JsonDeserialize<ResultPodTransfer>();
                   
                }
                else
                {
                    logger.LogWarning("PodTransfer response is null.");
                    throw new MediatorException("PodTransfer response is null.", 0);
                }

                var generatedResult = await GenerateResult(issueDocModel, podTransferModel, requestManager, logger);
                dispatcherMessage.EndPointResponse = generatedResult.ToSafeJson();

                
                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.FlowState = true;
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
        private async Task<Result> GenerateResult(ResultIssueDocument coreResult, ResultPodTransfer podResult, IRequestManager requestManager, ILogger logger)
        {
            Message message = null;
            return Result.Create(coreResult, podResult);

        }

    }
}
