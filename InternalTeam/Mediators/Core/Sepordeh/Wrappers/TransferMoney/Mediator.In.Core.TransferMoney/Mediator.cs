using Mediator.In.Core.TransferMoney.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.TransferMoney.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.SetExtraValue("FlowState", true);
                dispatcherMessage.IsPreMediationStep = true;

                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                var (billSerialNumber, secondaryBillSerialNumber) = await requestManager.GetBillSerialNumber("", "", requestItem.Amount);

                if (string.IsNullOrWhiteSpace(billSerialNumber))
                    throw new MediatorException("Invalid transferMoneyBillNumber", 33);

                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                requestItem.TransactionId = getTran.RequestTransactionId;

                var comment = $"انتقال وجه به مبلغ {requestItem.Amount} از {requestItem?.SourceDepositNumber?.GetDocumentType().faName} {requestItem?.SourceDepositNumber?.GetDocumentType().accountNumber} به {requestItem?.DestinationDepositNumber?.GetDocumentType().faName} {requestItem?.DestinationDepositNumber?.GetDocumentType().accountNumber}";
                string sourceComment;
                var destComment = sourceComment = comment;

                if (!string.IsNullOrWhiteSpace(requestItem.SourceComment))
                    sourceComment += $" - {requestItem.SourceComment}";

                if (!string.IsNullOrWhiteSpace(requestItem.DestinationComment))
                    destComment += $" - {requestItem.DestinationComment}";

                var title = "سند انتقال وجه - داخلی" + (!string.IsNullOrWhiteSpace(requestItem.BranchCode) ? " - " + $"شعبه {requestItem.BranchCode}" : "");

                var srcTopicBranchCode = "";
                var (docType, faName, accountNumber) = requestItem.SourceDepositNumber.GetDocumentType();
                if (docType == "TOPIC")
                    srcTopicBranchCode = requestItem.BranchCode.ToSafeString();

                var desTopicBranchCode = "";
                var desType = requestItem.DestinationDepositNumber.GetDocumentType();
                if (desType.docType == "TOPIC")
                    desTopicBranchCode = requestItem.BranchCode.ToSafeString();

                List<DocumentItem> documentItems =
                    [
                        new DocumentItem
                        {
                            IsDebtor = true,
                            DocumentItemType = docType,
                            AccountNumber = requestItem.SourceDepositNumber.Replace("@", ""),
                            Amount = requestItem.Amount,
                            SecondaryBillSerialNumber = secondaryBillSerialNumber,
                            Comment = sourceComment,
                            SystemMetaData = requestItem.SourceSystemMetaData,
                            BranchCode = srcTopicBranchCode
                        },
                        new DocumentItem
                        {
                            IsDebtor = false,
                            DocumentItemType = desType.docType,
                            AccountNumber = requestItem.DestinationDepositNumber.Replace("@", ""),
                            Amount = requestItem.Amount,
                            SecondaryBillSerialNumber = secondaryBillSerialNumber,
                            Comment = destComment,
                            SystemMetaData = requestItem.DestSystemMetaData,
                            BranchCode = desTopicBranchCode
                        }
                    ];

                var issueModel = new IssueDocumentRequestModel
                {
                    ShowDocumentNumber = true,
                    TransactionId = getTran.TransactionId,
                    DocumentTitle = title,
                    TransferBillNumber = billSerialNumber,
                    DocumentItem = documentItems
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