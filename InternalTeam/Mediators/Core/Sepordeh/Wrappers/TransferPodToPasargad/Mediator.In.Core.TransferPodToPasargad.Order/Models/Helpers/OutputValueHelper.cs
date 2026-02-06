using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.TransferPodToPasargad.Order.Models.Helpers
{
    internal class OutputValueHelper
    {
        public static void OutputValueBasedOnTransferType(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest, TransferTypeMapping transferTypeMapping, ILogger logger)
        {
            try
            {
                switch (transferTypeMapping.TransferType.ToUpper())
                {
                    case ("WITHDRAWFROMACCOUNT"):

                        WithdrawFromAccountOutput(dispatcherMessage, inputRequest, transferTypeMapping);
                        return;
                    case ("WITHDRAWALFROMPODFORPOLPAY"):

                        WithdrawFromPodForPolPay(dispatcherMessage, inputRequest, transferTypeMapping);
                        return;
                    default:
                        return;
                }
            }
            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }

        }

        private static void WithdrawFromAccountOutput(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest, TransferTypeMapping transferTypeMapping)
        {
            var issueConfigs = dispatcherMessage.ApiOptions["ESB-IN-TransferPodToPassargad-IssueDocumentConfig"];
            if (string.IsNullOrEmpty(issueConfigs))
                throw new MediatorException("IssueDocumentConfig", 0);

            var podTransferConfigs = dispatcherMessage.ApiOptions["ESB-IN-TransferPodToPassargad-PodTransferConfig"];
            if (string.IsNullOrEmpty(podTransferConfigs))
                throw new MediatorException("PodTransferConfig", 0);

            var issueDocumentConfig = issueConfigs.JsonDeserialize<List<IssueDocumentConfig>>().FirstOrDefault(e => e.TransferType == transferTypeMapping.TransferType);
            var podTransferConfig = podTransferConfigs.JsonDeserialize<List<PodTransferConfig>>().FirstOrDefault(e => e.TransferType == transferTypeMapping.TransferType);

            var incomignIssueReq = IssueDocumentRequestModel.Create(inputRequest, transferTypeMapping, issueDocumentConfig, true);
            var incomingTransferPodReq = PodTransferRequestModel.Create(inputRequest, transferTypeMapping, podTransferConfig);

            dispatcherMessage.SetExtraValue("IssueModel", incomignIssueReq.ToSafeJson());
            dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.EX.POD.PODTRANSFER", incomingTransferPodReq.ToSafeJson());
        }

        private static void WithdrawFromPodForPolPay(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest, TransferTypeMapping transferTypeMapping)
        {
            var issueConfigs = dispatcherMessage.ApiOptions["ESB-IN-TransferPodToPassargad-IssueDocumentConfig"];
            if (string.IsNullOrEmpty(issueConfigs))
                throw new MediatorException("IssueDocumentConfig", 0);

            var issueDocumentConfig = issueConfigs.JsonDeserialize<List<IssueDocumentConfig>>().FirstOrDefault(e => e.TransferType == transferTypeMapping.TransferType);

            var podConfig = CommonHelper.GetConfig(dispatcherMessage, "ESB-IN-TransferPodToPassargad-PodIssueDocumentConfig");
            if (string.IsNullOrEmpty(podConfig))
                throw new MediatorException("IssueDocumentConfig", 0);
            var podIssueConfig = podConfig.JsonDeserialize<PodIssueDocumentConfig>();

            var incomignIssueReqPol = IssueDocumentRequestModel.CreateForPol(inputRequest, transferTypeMapping, issueDocumentConfig, false);
            var incomingTransferPodReqPol = PodIssueDocumentRequestModel.Create(inputRequest, transferTypeMapping, podIssueConfig);

            dispatcherMessage.SetExtraValue("IssueModel", incomignIssueReqPol.ToSafeJson());
            dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.DGT.POD.COREPLATFORM.ISSUEDOCUMENT", incomingTransferPodReqPol.ToSafeJson());
        }
    }
}
