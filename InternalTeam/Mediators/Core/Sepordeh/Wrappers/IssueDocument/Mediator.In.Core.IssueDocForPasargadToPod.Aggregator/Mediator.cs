using Mediator.In.Core.IssueDocForPasargadToPod.Aggregator.Models;
using Mediator.In.Core.IssueDocForPasargadToPod.Aggregator.Models.ResultModels;
using Mediator.In.Core.IssueDocForPasargadToPod.Aggregator.Models.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.IssueDocForPasargadToPod.Aggregator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var issueDocumentResponse = dispatcherMessage.GetExtraValue<string>(ConstVariables.CoreIssueDocument);
                var podTransferResponse = dispatcherMessage.GetExtraValue<string>(ConstVariables.PodTransfer);
                var issueInterestResponse = dispatcherMessage.GetExtraValue<string>("RESPONSE-MEDIATOR.DGT.POD.COREPLATFORM.ISSUEINTERESTDOCUMENT");


                ResultIssueDocument issueDocModel;
                ResultPodTransfer podTransferModel = new ResultPodTransfer();
                ResultIssueInterest resultIssueInterest = new ResultIssueInterest();

                if (!string.IsNullOrEmpty(issueDocumentResponse))
                {
                    issueDocModel = issueDocumentResponse.JsonDeserialize<ResultIssueDocument>();
                }
                else
                {
                    logger.LogWarning("IssueDocument response is null.");
                    throw new MediatorException("IssueDocument response is null.", 0);
                }

                if (!string.IsNullOrEmpty(podTransferResponse) || !string.IsNullOrEmpty(issueInterestResponse))
                {
                    if (!string.IsNullOrEmpty(podTransferResponse))
                        podTransferModel = podTransferResponse.JsonDeserialize<ResultPodTransfer>();
                    if (!string.IsNullOrEmpty(issueInterestResponse)) 
                        resultIssueInterest = issueInterestResponse.JsonDeserialize<ResultIssueInterest>(); 

                }
                else
                {
                    logger.LogWarning("PodTransfer or issueInterest response is null.");
                    throw new MediatorException("PodTransfer or issueInterest response is null.", 0);
                }

                var generatedResult = await GenerateResult(issueDocModel, podTransferModel, requestManager, logger,resultIssueInterest);
                dispatcherMessage.EndPointResponse = generatedResult.ToSafeJson();

                //if (podTransferModel != null)
                //{
                //    if (!podTransferModel.IsSuccess)
                //        dispatcherMessage.EndPointResponse = podTransferModel.ToSafeJson();
                //    else
                //dispatcherMessage.EndPointResponse = ResultModel.Create(podTransferModel, issueDocModel);
                //
                //}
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



        private async Task<Result> GenerateResult(ResultIssueDocument coreResult, ResultPodTransfer podResult, IRequestManager requestManager, ILogger logger,ResultIssueInterest resultIssue)
        {
            Message message = null;
            return Result.Create(coreResult, podResult);

        }
    }
}