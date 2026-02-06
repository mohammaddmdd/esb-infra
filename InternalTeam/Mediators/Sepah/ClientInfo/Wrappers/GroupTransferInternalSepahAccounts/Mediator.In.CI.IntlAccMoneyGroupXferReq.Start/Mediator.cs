using Mediator.In.CI.IntlAccMoneyGroupXferReq.Start.Helper;
using Mediator.In.CI.IntlAccMoneyGroupXferReq.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Xml.Linq;

namespace Mediator.In.CI.IntlAccMoneyGroupXferReq.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.SetExtraValue("FlowState", true);
                dispatcherMessage.IsPreMediationStep = true;
                var xmlElement = XElement.Load(new MemoryStream(dispatcherMessage.BodyBytes));
                var requestItem = OutputRequest.Create(xmlElement);
                if (!CommonHelper.IsInputValid(requestItem))
                {
                    dispatcherMessage.EndPointResponse = CommonHelper.SetErrorResponse("مقادیر وارد شده نامعتبر است");
                    dispatcherMessage.FlowState = false;
                    return;
                }

                var validAccounts = dispatcherMessage.ValidAccounts?.Split(',');
                if (!string.IsNullOrWhiteSpace(dispatcherMessage.ValidAccounts) && requestItem.DestinationTransferInfoList.Any(d => !validAccounts.Contains(d.DestinationAccountNumber)))
                {
                    logger.AccessDeniedForCurrentAccount(string.Join(",", requestItem.DestinationTransferInfoList));
                    dispatcherMessage.EndPointResponse = CommonHelper.SetErrorResponse("دسترسی عملیات درخواستی برای حساب مورد نظر وجود ندارد");
                    dispatcherMessage.FlowState = false;
                    return;
                }

                var sequenceNumber = xmlElement.GetXmlPropValue("sequence");
                var transactionDate = xmlElement.GetXmlPropValue("transactionDate");

                var (IsSuccess, TrxId) = await requestManager.GenerateTransactionIdBySpecialNumber(dispatcherMessage.Client, sequenceNumber + "/" + transactionDate);
                if (!IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = CommonHelper.SetErrorResponse(message.FaMessage);
                    dispatcherMessage.FlowState = false;
                    return;
                }

                var getTran = await dispatcherMessage.GetTransactionIdVer02(TrxId);
                if (!getTran.IsSuccess)
                {
                    var message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                    dispatcherMessage.EndPointResponse = CommonHelper.SetErrorResponse(message.FaMessage);
                    dispatcherMessage.FlowState = false;
                    return;
                }

                dispatcherMessage.SetExtraValue("sequenceNumber", sequenceNumber);

                var sourceComment = $"برداشت مبلغ {requestItem.TotalAmount} ریال از شماره {requestItem.SourceAccountNumber.GetDocumentType().faName} {requestItem.SourceAccountNumber}";
                var destComment = string.Join("#", requestItem.DestinationTransferInfoList.Select(d => $"واریز مبلغ {d.TransactionAmount} ريال از شماره {requestItem.SourceAccountNumber.GetDocumentType().faName} {requestItem.SourceAccountNumber} به شماره {d.DestinationAccountNumber.GetDocumentType().faName} {d.DestinationAccountNumber}"));
                var items = string.Join("#", requestItem.DestinationTransferInfoList.Select(d => $"{d.DestinationAccountNumber.GetDocumentType().docType},{d.DestinationAccountNumber},false,{d.TransactionAmount}"));
                var specialNumber = '*' + requestItem.DestinationTransferInfoList.FirstOrDefault()?.SpecialNumber;
                var (billSerialNumber, secondaryBillSerialNumber) = await requestManager.GetBillSerialNumber("", "", long.Parse(requestItem.TotalAmount));

                var clientIp = new Detail { Key = "TrxTerminalIp", Value = dispatcherMessage.ClientIp };

                var sourceItem = new DocumentItem
                {
                    IsDebtor = true,
                    DocumentItemType = requestItem.SourceAccountNumber.GetDocumentType().docType,
                    AccountNumber = requestItem.SourceAccountNumber,
                    Amount = requestItem.TotalAmount.ToSafeDecimal(),
                    Comment = sourceComment,
                    SecondaryBillSerialNumber = secondaryBillSerialNumber,
                    SystemMetaData = new List<Detail> { clientIp, new Detail { Key = "TrxSrcToolId", Value = requestItem.SourceAccountNumber } }
                };

                List<DocumentItem> documentItems = [];

                documentItems.Add(sourceItem);

                requestItem.DestinationTransferInfoList.ForEach(x =>
                {
                    var destItem = new DocumentItem
                    {
                        IsDebtor = false,
                        DocumentItemType = x.DestinationAccountNumber.GetDocumentType().docType,
                        AccountNumber = x.DestinationAccountNumber,
                        Amount = x.TransactionAmount.ToSafeDecimal(),
                        Comment = destComment,
                        SecondaryBillSerialNumber = secondaryBillSerialNumber,
                        SystemMetaData = new List<Detail> { clientIp, new Detail { Key = "TrxDestToolId", Value = x.DestinationAccountNumber } }
                    };
                    documentItems.Add(destItem);
                });

                var issueModel = new IssueDocumentRequestModel
                {
                    TransactionId = getTran.TransactionId,
                    DocumentTitle = "سند انتقال وجه گروهی",
                    TransferBillNumber = specialNumber,
                    DocumentItem = documentItems,
                };

                dispatcherMessage.SetExtraValue("IssueModel", issueModel.ToSafeJson());
                dispatcherMessage.SetExtraValue("requestItem", requestItem.ToSafeJson());
            }
            catch (MediatorException exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                var message = await requestManager.GetResultMessageByRsCode(exception.RsCode);
                dispatcherMessage.EndPointResponse = CommonHelper.SetErrorResponse(message.FaMessage);
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                dispatcherMessage.EndPointResponse = CommonHelper.SetErrorResponse("خطای داخلی");
            }
        }

    }
}