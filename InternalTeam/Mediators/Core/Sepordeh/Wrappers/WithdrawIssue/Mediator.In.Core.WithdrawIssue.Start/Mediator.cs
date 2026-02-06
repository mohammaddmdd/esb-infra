using Mediator.In.Core.WithdrawIssue.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;

namespace Mediator.In.Core.WithdrawIssue.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.SetExtraValue("FlowState", true);
                dispatcherMessage.IsPreMediationStep = true;
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                if (string.IsNullOrWhiteSpace(inputRequestModel.SourceDepositNumber))
                {
                    throw new MediatorException("SourceDepositNumber is empty.", 0);
                }

                var (billSerialNumber, secondaryBillSerialNumber) = await requestManager.GetBillSerialNumber("", "", inputRequestModel.Amount);
                if (string.IsNullOrWhiteSpace(billSerialNumber))
                    throw new MediatorException("Invalid transferMoneyBillNumber", 33);

                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess)
                    throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

                inputRequestModel.TransactionId = getTran.RequestTransactionId;

                var destDeposite = dispatcherMessage.ApiOptions["FacilityDepositAccount"];

                var srcTopicBranchCode = "";
                var srcType = inputRequestModel.SourceDepositNumber.GetDocumentType();
                if (srcType.docType == "TOPIC")
                    srcTopicBranchCode = inputRequestModel.BranchCode.ToSafeString();

                var desTopicBranchCode = "";
                var desType = destDeposite.GetDocumentType();
                if (desType.docType == "TOPIC")
                    desTopicBranchCode = inputRequestModel.BranchCode.ToSafeString();

                var sourceComment = $"برداشت مبلغ {inputRequestModel.Amount} ریال از {inputRequestModel.SourceDepositNumber.GetDocumentType().faName} {inputRequestModel.SourceDepositNumber} و واریز به {destDeposite.GetDocumentType().faName} {destDeposite}";

                var destinationComment = new StringBuilder();
                destinationComment.Append($"برداشت مبلغ {inputRequestModel.Amount}  ریال از {inputRequestModel.SourceDepositNumber.GetDocumentType().faName} {inputRequestModel.SourceDepositNumber}");
                if (!string.IsNullOrWhiteSpace(inputRequestModel.SourceDepositComment))
                {
                    destinationComment.Append($" - {inputRequestModel.SourceDepositComment}");
                }

                var issueDocumentRequestModel = new IssueDocumentRequestModel
                {
                    TransactionId = getTran.TransactionId,
                    DocumentTitle = inputRequestModel.Comment,
                    TransferBillNumber = billSerialNumber,
                    DocumentItem = new List<DocumentItem>
                    {
                        new DocumentItem
                        {
                            IsDebtor = true,
                            DocumentItemType = srcType.docType,
                            BranchCode = srcTopicBranchCode,
                            AccountNumber = srcType.accountNumber,
                            Amount = inputRequestModel.Amount,
                            Comment = sourceComment,
                            SystemMetaData = inputRequestModel.SystemMetaData
                        },
                        new DocumentItem
                        {
                            IsDebtor = false,
                            DocumentItemType = desType.docType,
                            BranchCode = desTopicBranchCode,
                            AccountNumber = desType.accountNumber,
                            Amount = inputRequestModel.Amount,
                            Comment = destinationComment.ToString()
                        }
                    }
                };

                dispatcherMessage.SetExtraValue("IssueModel", issueDocumentRequestModel.ToSafeJson());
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
    }
}
