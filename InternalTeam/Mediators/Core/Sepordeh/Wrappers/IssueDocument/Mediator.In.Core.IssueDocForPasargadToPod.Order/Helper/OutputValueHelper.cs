using Mediator.In.Core.IssueDocForPasargadToPod.Order.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
namespace Mediator.In.Core.IssueDocForPasargadToPod.Order.Helper
{
    internal class OutputValueHelper
    {
        public static void OutputValueBasedOnTransferType(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest,TransferTypeMapping transferTypeMapping, ILogger logger, string transferType)
        {
            try
            {
                switch (transferType.ToUpper())
                {
                    case ("TRANSFERTOPODFORPOLPAY"):

                        TransferFromPodForPolPay(dispatcherMessage, inputRequest, transferTypeMapping);
                        return;
                    default:
                        return;
                }
            }
            catch (Exception ex) {

                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }

        }

        private static void TransferFromPodForPolPay(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest, TransferTypeMapping transferTypeMapping)
        {
            var issueConfigs = CommonHelper.GetConfig(dispatcherMessage, "ESB-IN-TransferPodToPassargad-IssueDocumentConfig");
            if (string.IsNullOrEmpty(issueConfigs))
                throw new MediatorException("IssueDocumentConfig", 0);
            var podIssueConfig = CommonHelper.GetConfig(dispatcherMessage, "ESB-IN-TransferPodToPassargad-PodIssueDocumentConfig");
            if (string.IsNullOrEmpty(podIssueConfig))
                throw new MediatorException("PodIssueDocumentConfig", 0);

            var issueDocumentConfig = issueConfigs.JsonDeserialize<IssueDocumentConfig>();
            var podConfig = podIssueConfig.JsonDeserialize<PodIssueDocumentConfig>();

            var incomignIssueReqPol = IssueDocumentRequestModel.Create(inputRequest, transferTypeMapping, issueDocumentConfig);
            var incomingTransferPodReqPol = PodIssueDocumentRequestModel.Create(inputRequest, transferTypeMapping, podConfig);

            dispatcherMessage.SetExtraValue("IssueModel", incomignIssueReqPol.ToSafeJson());
            dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.DGT.POD.COREPLATFORM.ISSUEDOCUMENT", incomingTransferPodReqPol.ToSafeJson());
        }
    }
}
