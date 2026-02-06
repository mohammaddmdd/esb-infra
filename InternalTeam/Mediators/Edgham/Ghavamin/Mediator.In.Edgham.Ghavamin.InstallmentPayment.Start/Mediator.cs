using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mediator.In.Edgham.Ghavamin.InstallmentPayment.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Edgham.Ghavamin.InstallmentPayment.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = await dispatcherMessage.DeserializeBody<RequestModel>();
                CreateIssueDocModel(requestModel, dispatcherMessage);
                dispatcherMessage.SetExtraValue("ContractNumber", requestModel.ContractNumber);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        private void CreateIssueDocModel(RequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            long.TryParse(requestModel.Amount, out long amount);
            var issueModel = new IssueDocument
            {
                TransactionId = requestModel.TransactionId,
                SourceAccount = requestModel.SourceDepositNumber,
                SourceAmount = amount,
                DocumentItemType = requestModel.SourceDepositType,
                MoreDetail = new InstallmentPaymentDetail { ContractNumber = requestModel.ContractNumber },
                TransactionKind = TransactionKind.GhavaminInstallmentPayment,
                DocumentTitle = "پرداخت تسهیلات بانک قوامین",
                DocumentItem = new List<DocumentItem>
                {
                    new DocumentItem
                    {
                        IsDebtor = false,
                        AccountNumber = requestModel.DesDepositNumber,
                        Amount = amount,
                        Comment = "پرداخت تسهیلات بانک قوامین",
                        DocumentItemType = string.IsNullOrEmpty(requestModel.DesDepositType) ? "DEPOSIT" : requestModel.DesDepositType
                    },
                    new DocumentItem
                    {
                        IsDebtor = true,
                        AccountNumber = requestModel.SourceDepositNumber,
                        Amount = amount,
                        Comment = "پرداخت تسهیلات بانک قوامین",
                        DocumentItemType = requestModel.SourceDepositType,
                        SystemMetaData = requestModel.SystemMetaData
                    }
                }
            };
            dispatcherMessage.SetExtraValue("IssueModel", issueModel.ToJson());
        }
    }
}
