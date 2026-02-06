using Mediator.In.Core.SepahTransferMoney.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MediatorResults;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Net;

namespace Mediator.In.Core.SepahTransferMoney.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.SetExtraValue("FlowState", true);
            dispatcherMessage.IsPreMediationStep = true;
            InputRequestModel requestItem = null;
            Message message;
            try
            {
                requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
            }
            catch (Exception)
            {
                logger.MediatorInFlowData("input data is wrong");
                dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                message = await requestManager.GetResultMessageByRsCode(1038);
                throw new MediatorException(message.FaMessage, 1038);
            }
            if (requestItem != null)
            {
                var getTran = await dispatcherMessage.GetTransactionId();
                if (!getTran.IsSuccess && string.IsNullOrEmpty(getTran.Response.Body))
                {
                    logger.MediatorInFlowData("Failed to Generate TransactionId");
                    message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                    dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                    throw new MediatorException(message.FaMessage, getTran.RsCode);
                }
                else if (!string.IsNullOrEmpty(getTran.Response.Body))
                {
                    message = await requestManager.GetResultMessageByRsCode(getTran.RsCode);
                    var body = getTran.Response.Body.JsonDeserialize<ResultModel>();
                    var endResult = new EsbOldResultModel<ResultModel> { IsSuccess = true, Message = message.FaMessage, RsCode = message.RsCode, OldResultData = body };
                    dispatcherMessage.EndPointResponse = endResult.ToJson();
                }
                else
                {
                    requestItem.UID = getTran.RequestTransactionId;

                    var transferMoneyBillNumber = await requestManager.GetBillSerialNumber(requestItem.DestinationDepositNumber, requestItem.TransferMoneyBillNumber, requestItem.Amount);

                    if (string.IsNullOrWhiteSpace(transferMoneyBillNumber.billSerialNumber))
                    {
                        logger.MediatorInFlowData("Invalid transferMoneyBillNumber");
                        dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                        message = await requestManager.GetResultMessageByRsCode(0);
                        throw new MediatorException(message.FaMessage, 0);
                    }
                    else
                    {
                        var comment = $"انتقال وجه به مبلغ {requestItem.Amount} از {requestItem.SourceDepositNumber.GetDocumentType().faName} {requestItem.SourceDepositNumber} به {requestItem.DestinationDepositNumber.GetDocumentType().faName} {requestItem.DestinationDepositNumber}";

                        var itemComment = $"{comment}#{comment}";
                        if (!string.IsNullOrWhiteSpace(requestItem.ItemComment))
                            itemComment = $"{comment}#{comment}-{requestItem.ItemComment}";

                        List<DocumentItem> documentItems =
                        [
                            new DocumentItem
                            {
                                IsDebtor = true,
                                DocumentItemType = requestItem.SourceDepositNumber.GetDocumentType().docType,
                                AccountNumber = requestItem.SourceDepositNumber,
                                Amount = requestItem.Amount,
                                SecondaryBillSerialNumber = transferMoneyBillNumber.secondaryBillSerialNumber,
                                Comment = itemComment,
                                SystemMetaData = requestItem.SrcSystemMetaData
                            },
                            new DocumentItem
                            {
                                IsDebtor = false,
                                DocumentItemType = requestItem.DestinationDepositNumber.GetDocumentType().docType,
                                AccountNumber = requestItem.DestinationDepositNumber,
                                Amount = requestItem.Amount,
                                SecondaryBillSerialNumber = transferMoneyBillNumber.secondaryBillSerialNumber,
                                Comment = itemComment,
                                SystemMetaData = requestItem.DstSystemMetaData
                            }
                        ];

                        var issueModel = new IssueDocumentRequestModel
                        {
                            TransactionId = getTran.RequestTransactionId,
                            DocumentTitle = "سند انتقال وجه - ادغام",
                            TransferBillNumber = transferMoneyBillNumber.billSerialNumber,
                            BranchCode = string.IsNullOrWhiteSpace(requestItem.BranchCode) ? null : requestItem.BranchCode,
                            DocumentItem = documentItems
                        };

                        dispatcherMessage.SetExtraValue("IssueModel", issueModel.ToSafeJson());

                    }
                }
            }
        }

    }
}