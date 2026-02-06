using Mediator.In.Core.DepositIssue.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;

namespace Mediator.In.Core.DepositIssue.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.SetExtraValue("FlowState", true);
                dispatcherMessage.IsPreMediationStep = true;

                var requestItem = await dispatcherMessage.DeserializeBody<InputRequestModel>();

                if (requestItem.DestinationDepositNumber == "")
                {
                    throw new MediatorException("Invalid input", 1038,
                        new List<ErrorItem>
                        {
            new ErrorItem { Code = 3064, Desc = "", ParamName = "DestinationDepositNumber" }
                        });
                }
                else if (requestItem.DestinationDepositNumber == null)
                {
                    throw new MediatorException("Invalid input", 1038,
                        new List<ErrorItem>
                        {
            new ErrorItem { Code = 1038, Desc = "", ParamName = "DestinationDepositNumber" },
                        });
                }

                var (billSerialNumber, secondaryBillSerialNumber) = await requestManager.GetBillSerialNumber("", "", requestItem.Amount);

                if (string.IsNullOrWhiteSpace(billSerialNumber))
                    throw new MediatorException("Invalid transferMoneyBillNumber", 33);

                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                requestItem.TransactionId = getTran.RequestTransactionId;

                var srcDeposeitNum = dispatcherMessage.ApiOptions["FacilityWithdrawalAccount"];
                var srcTopicBranchCode = "";
                var srcType = srcDeposeitNum.GetDocumentType();
                if (srcType.docType == "TOPIC")
                    srcTopicBranchCode = requestItem.BranchCode.ToSafeString();

                var desTopicBranchCode = "";
                var desType = requestItem.DestinationDepositNumber.GetDocumentType();
                if (desType.docType == "TOPIC")
                    desTopicBranchCode = requestItem.BranchCode.ToSafeString();

                var srcComment = $"برداشت مبلغ {requestItem.Amount} ریال از {srcType.faName} {srcDeposeitNum} و واریز به {requestItem.DestinationDepositNumber.GetDocumentType().faName} {requestItem.DestinationDepositNumber}";
                StringBuilder dstComment = new();
                dstComment.Append($"واریز مبلغ {requestItem.Amount} ریال به {requestItem.DestinationDepositNumber.GetDocumentType().faName}  {requestItem.DestinationDepositNumber}");
                if (!string.IsNullOrWhiteSpace(requestItem.DestinationDepositComment))
                {
                    dstComment.Append($" - {requestItem.DestinationDepositComment}");
                }

                List<DocumentItem> documentItems =
                    [
                        new DocumentItem
                        {
                            IsDebtor = true,
                            DocumentItemType = srcType.docType,
                            AccountNumber = srcDeposeitNum.Replace("@", ""),
                            Amount = requestItem.Amount,
                            SecondaryBillSerialNumber = secondaryBillSerialNumber,
                            Comment = srcComment,
                            BranchCode = srcTopicBranchCode,
                            SystemMetaData = requestItem.SourceSystemMetaData
                        },
                        new DocumentItem
                        {
                            IsDebtor = false,
                            DocumentItemType = desType.docType,
                            AccountNumber = requestItem.DestinationDepositNumber.Replace("@", ""),
                            Amount = requestItem.Amount,
                            SecondaryBillSerialNumber = secondaryBillSerialNumber,
                            Comment = dstComment.ToString(),
                            BranchCode = desTopicBranchCode,
                            SystemMetaData = requestItem.DestSystemMetaData
                        }
                    ];

                var issueModel = new IssueDocumentRequestModel
                {
                    ShowDocumentNumber = true,
                    TransactionId = getTran.RequestTransactionId,
                    DocumentTitle = requestItem.Comment,
                    TransferBillNumber = billSerialNumber,
                    DocumentItem = documentItems,
                };

                dispatcherMessage.SetExtraValue("IssueModel", issueModel.ToSafeJson());

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
        }
    }
}