using Mediator.In.CI.IntlAccMoneyXferReq.Start.Helpers;
using Mediator.In.CI.IntlAccMoneyXferReq.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Xml.Linq;

namespace Mediator.In.CI.IntlAccMoneyXferReq.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;

                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                var requestItem = new InputRequestModel(xmlElement);
                if (!requestItem.IsValid())
                {
                    dispatcherMessage.EndPointResponse = Helper.ErrorMessage("مقادیر وارد شده نامعتبر است");
                    dispatcherMessage.FlowState = false;
                    return;
                }

                var sequenceNumber = xmlElement.GetXmlPropValue("sequence");
                var transactionDate = xmlElement.GetXmlPropValue("transactionDate");

                var tidResponse = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, sequenceNumber + "/" + transactionDate);
                if (!tidResponse.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = Helper.ErrorMessage(message.FaMessage);
                    dispatcherMessage.FlowState = false;
                    return;
                }

                var getTran = await dispatcherMessage.GetTransactionIdVer02(tidResponse.TrxId);
                if (!getTran.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                    dispatcherMessage.EndPointResponse = Helper.ErrorMessage(message.FaMessage);
                    dispatcherMessage.FlowState = false;
                    return;
                }

                dispatcherMessage.SetExtraValue("sequenceNumber", sequenceNumber);

                var transferMoneyBillNumber = await requestManager.GetBillSerialNumber("", "", requestItem.transactionAmount.Value);

                var comment = $"انتقال وجه به مبلغ {requestItem.transactionAmount} ریال از {requestItem.sourceIBAN.GetDocumentType().faName} {requestItem.destinationIBAN} به {requestItem.destinationIBAN.GetDocumentType().faName} {requestItem.destinationIBAN}";
                string sourceComment;
                var destComment = sourceComment = comment;

                if (!string.IsNullOrWhiteSpace(requestItem.optionalDescription))
                    sourceComment += $" - {requestItem.optionalDescription}";

                if (!string.IsNullOrWhiteSpace(requestItem.optionalDescription))
                    destComment += $" - {requestItem.optionalDescription}";

                var secondaryBillSerialNumber = string.IsNullOrWhiteSpace(requestItem.specialNumber) || requestItem.specialNumber == "?" ? transferMoneyBillNumber.secondaryBillSerialNumber : requestItem.specialNumber;

                var clientIp = new Detail { Key = "TrxTerminalIp", Value = dispatcherMessage.ClientIp };
                var issueDocumentRequestModel = new IssueDocumentRequestModel
                {
                    TransactionId = getTran.TransactionId,
                    DocumentTitle = "سند انتقال وجه",
                    TransferBillNumber = requestItem.specialNumber,
                    DocumentItem = new List<DocumentItem>
                    {
                        new DocumentItem
                        {
                            IsDebtor = true,
                            DocumentItemType = requestItem.sourceIBAN.GetDocumentType().docType,
                            AccountNumber = requestItem.sourceIBAN,
                            Amount = requestItem.transactionAmount.Value,
                            Comment = sourceComment,
                            SecondaryBillSerialNumber = transferMoneyBillNumber.secondaryBillSerialNumber,
                            SystemMetaData = new List<Detail> { clientIp, new Detail { Key = "TrxSrcToolId", Value = requestItem.sourceIBAN } }
                        },
                        new DocumentItem
                        {
                            IsDebtor = false,
                            DocumentItemType = requestItem.destinationIBAN.GetDocumentType().docType,
                            AccountNumber = requestItem.destinationIBAN,
                            Amount = requestItem.transactionAmount.Value,
                            Comment = destComment,
                            SecondaryBillSerialNumber = transferMoneyBillNumber.secondaryBillSerialNumber,
                            SystemMetaData = new List<Detail> { clientIp, new Detail { Key = "TrxDestToolId", Value = requestItem.destinationIBAN } }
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
