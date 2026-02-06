using Mediator.In.Charging.ShopPurchaseWithFinancial.Request.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Charging.ShopPurchaseWithFinancial.Request
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dispatcherMessage.IsPreMediationStep = true;
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                if (string.IsNullOrEmpty(inputRequestModel.ClientGuid))
                {
                    inputRequestModel.ClientGuid = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Guid.NewGuid().ToString().Replace("-", "").Substring(0, 10);
                    dispatcherMessage.BodyBytes = inputRequestModel.ToJson().ConvertToBytes();
                }

                const string documentTitle = "ثبت سند خرید شارژ";
                const string debtorComment = "سند بدهکار خرید شارژ";
                const string creditorComment = "سند بستانکار خرید شارژ";

                var sender = dispatcherMessage.StaticValues["ShopPurchaseWithFinancialSender"];
                var sourceDocumentItemType = dispatcherMessage.ApiOptions["ESB-In-Charging-SourceDocumentItemType"];
                var branchCode = dispatcherMessage.ApiOptions["ESB-In-Charging-BranchCode"];
                var mappings = dispatcherMessage.ApiOptions["ESB-In-Charging-DestinationAccountMapping"]
                    .SplitString(",")
                    .Select(map => map.SplitString(":"))
                    .ToDictionary(d => d[0].ToLower(), d => d[1] + ":" + d[2]);

                if (!mappings.TryGetValue(sender.ToLower(), out var destinationAccountDetail))
                {
                    throw new MediatorException($"ShopPurchaseWithFinancialConfig:{sender}", 0);
                }

                var destinationAccountNumber = destinationAccountDetail.Split(":")[0];
                var destinationDocumentItemType = destinationAccountDetail.Split(":")[1];

                var deptorDocumentItem = new DocumentItem
                {
                    IsDeptor = true,
                    AccountNumber = inputRequestModel.PAN,
                    DocumentItemType = sourceDocumentItemType.ToUpper(),
                   
                    Amount = inputRequestModel.Amount,
                    Comment = string.IsNullOrWhiteSpace(inputRequestModel.Desc) ? debtorComment : inputRequestModel.Desc,
                    SystemMetaData = inputRequestModel.SystemMetaData
                };

                var creditorDocumentItem = new DocumentItem
                {
                    IsDeptor = false,
                    AccountNumber = destinationAccountNumber,
                    DocumentItemType = destinationDocumentItemType.ToUpper(),
                    BranchCode = destinationDocumentItemType.ToUpper() == "TOPIC" ? branchCode : null,
                    Amount = inputRequestModel.Amount,
                    Comment = string.IsNullOrWhiteSpace(inputRequestModel.Desc) ? creditorComment : inputRequestModel.Desc,
                };

                var issueDocumentModel = new IssueDocumentModel
                {
                    ShowDocumentNumber = true,
                    TransactionId = inputRequestModel.TransactionId,
                    DocumentTitle = documentTitle,
                    DocumentItem = new List<DocumentItem>
                    {
                        deptorDocumentItem,
                        creditorDocumentItem,
                    }
                };

                dispatcherMessage.SetExtraValue("IssueModel", issueDocumentModel.ToJson());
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

        private object CheckAndAddBranchCode(object documentItemType)
        {
            throw new NotImplementedException();
        }
    }
}
