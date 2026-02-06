using Mediator.In.Core.PaymentFacilityInstallment.Order.Helpers;
using Mediator.In.Core.PaymentFacilityInstallment.Order.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.PaymentFacilityInstallment.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mainInput = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                CommonHelper.HeaderValidation(dispatcherMessage);

                dispatcherMessage.RequestHeaders.Add("IsFromProxy", new string[] {"True"});

                var mappingConfig = CommonHelper.GetConfig(dispatcherMessage, "ESB-In-PaymentFacilityAccountMapping");
                if (string.IsNullOrEmpty(mappingConfig))
                    throw new MediatorException("ESB-In-PaymentFacilityAccountMapping Is Empty", 0);

                var configMap = mappingConfig.JsonDeserialize<PaymentFacilityMapping>();

                var incomignIssueReq = new IssueDocumentRequestModel();
                incomignIssueReq.Reversible = true;
                incomignIssueReq.TransactionId = mainInput.TransactionId;
                incomignIssueReq.ShowDocumentNumber = true;
                incomignIssueReq.TransferBillNumber = mainInput.TransferBillNumber;
                incomignIssueReq.DocumentTitle = mainInput.DocumentTitle;
                incomignIssueReq.IssueType = "PaymentFacilityInstallment";

                //بند بدهکار
                //مبدا
                incomignIssueReq.DocumentItem.Add(
                    new DocumentItem()
                    {
                        IsDebtor = true,
                        AccountNumber = mainInput.SrcAccountNumber,
                        DocumentItemType = configMap.DebtorDocumentItemType.ToUpper(),
                        Amount = mainInput.Amount,
                        Comment = mainInput.SrcComment,
                        BillNumber = mainInput.BillNumber,
                        SystemMetaData = CommonHelper.AddCoreDebtorMetaData(dispatcherMessage, mainInput),


                    });

                // بند بستانکار
                //مقصد
                incomignIssueReq.DocumentItem.Add(
                   new DocumentItem()
                   {
                       IsDebtor = false,
                       AccountNumber = configMap.DesAccountNumber,
                       DocumentItemType = configMap.CreditorDocumentItemType.ToUpper(),
                       Amount = mainInput.Amount,
                       Comment = mainInput.DesComment,
                       SystemMetaData = CommonHelper.AddCoreCreditorMetaData(dispatcherMessage, mainInput, logger)

                   });

                dispatcherMessage.SetExtraValue("IssueModel", incomignIssueReq.ToSafeJson());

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
    }
}
