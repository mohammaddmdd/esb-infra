using Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.IssueDocument.Helpers;
using Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.IssueDocument.Models;
using Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.IssueDocument.Models.OutPutRequestModels;
using Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.IssueDocument.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.IssueDocument
{
    /// <summary>
    /// ESBDGT-805, ESBDGT-942
    ///  سرویس جنرال بابت صدور سند وصول چک - فراخوانی سرویس IssueDoc
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
               
                var sourceIssue = OutPutDocumentItemRequest.CreateSourceIssue(inputRequestModel);

                var destinationDocumentItemType = CommonHelper.IsAccountNumber(inputRequestModel.DestinationIban) ?
                    ConstVariables.DocumentItemTypeAccount : ConstVariables.DocumentItemTypeDeposit;
                var destinationIssue = OutPutDocumentItemRequest.CreateDestinationIssue(inputRequestModel, destinationDocumentItemType);

                var documentTitle = $" وصول چک سنتی با ذینفع {inputRequestModel.DestinationIban}";


                var _output = OutPutRequest.Create(inputRequestModel, documentTitle, sourceIssue, destinationIssue).ToSafeJson();
                dispatcherMessage.SecondaryBodyBytes = _output.ConvertToBytes();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateInFlow - Model Send To IssueDocService: {_output}");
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
