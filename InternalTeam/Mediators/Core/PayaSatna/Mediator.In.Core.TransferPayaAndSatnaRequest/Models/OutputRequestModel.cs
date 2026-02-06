using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.TransferPayaAndSatnaRequest.Models
{
    public static class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel requestItem, string tid)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""register-ach-satna-request-from-outer-service"" transactionId=""{tid}"">
            <parameter key=""senderReturnDepositNumber"" value=""{requestItem.SenderReturnDepositNumber}"" type=""constant""/>
            <parameter key=""sourceDepositNumber"" value=""{requestItem.SourceDepNum}"" type=""constant""/>
            <parameter key=""customerNumber"" value=""{requestItem.CustomerNumber}"" type=""constant""/>
            <parameter key=""receiverName"" value=""{requestItem.ReceiverName}"" type=""constant""/>
            <parameter key=""receiverFamily"" value=""{requestItem.ReceiverFamily}"" type=""constant""/>
            <parameter key=""destIban"" value=""{requestItem.DestinationIban}"" type=""constant""/>
            <parameter key=""dueDate"" value=""{requestItem.TransactionDate}"" type=""constant""/>
            <parameter key=""sourceTMBillNumber"" value=""{requestItem.SourceTMBillNumber}"" type=""constant""/>
            <parameter key=""amount"" value=""{requestItem.Amount.ToSafeLong()}"" type=""constant""/>
            <parameter key=""transactionChannelType"" value=""{requestItem.TransactionChannelType}"" type=""constant""/>
            <parameter key=""autoConfirmRequest"" value=""{requestItem.IsAutoVerify}""  type=""constant""/>
            <parameter key=""comment"" value=""{requestItem.Description}"" type=""constant""/>
            <parameter key=""srcComment"" value=""{requestItem.SrcComment}"" type=""constant""/>
            <parameter key=""destComment"" value=""{requestItem.DestComment}"" type=""constant""/>
            <parameter key=""transactionBillNumber"" value=""{requestItem.TransactionBillNumber}"" type=""constant""/>
            <parameter key=""detailType"" value=""{requestItem.DetailType}"" type=""constant""/>
            <parameter key=""commissionDepositNumber"" value=""{requestItem.CommissionDepositNumber}"" type=""constant""/>
            <parameter key=""isGroupCT"" value=""{SetIsGroupCTValue(dispatcherMessage, dispatcherMessage.GlobalInputBody, requestItem)}"" type=""constant""/>
            <parameter key=""senderName"" value=""{requestItem.SenderName}"" type=""constant""/>
            <parameter key=""senderFamily"" value=""{requestItem.SenderFamily}"" type=""constant""/>
            <parameter key=""sentToCentralBankIban"" value=""{requestItem.SentToCentralBankIban}"" type=""constant""/>
            <parameter key=""address"" value=""{requestItem.Address}"" type=""constant""/>
            <parameter key=""melliCode"" value=""{requestItem.NationalCode}"" type=""constant""/>
            <parameter key=""mobileNumber"" value=""{requestItem.MobileNumber}"" type=""constant""/>
            <parameter key=""nationality"" value=""{requestItem.Nationality}"" type=""constant""/>
            <parameter key=""phoneNumber"" value=""{requestItem.PhoneNumber}"" type=""constant""/>
            <parameter key=""postalCode"" value=""{requestItem.PostalCode}"" type=""constant""/>
            <parameter key=""shahabCode"" value=""{requestItem.ShahabCode}"" type=""constant""/>
            <parameter key=""destBankCode"" value=""{requestItem.DestBankCode}"" type=""constant""/>
            <parameter key=""asyncTrackerId"" value=""{SetAsyncTrackerIdValue(dispatcherMessage)}"" type=""constant""/>
        <parameter key=""isFromBox"" value=""{requestItem.IsFromBox}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }

        private static bool SetIsGroupCTValue(DispatcherMessage dispatcherMessage, string globalInputBody, InputRequestModel requestItem)
        {
            if (!string.IsNullOrEmpty(requestItem.IsGroupCT))
                return requestItem.IsGroupCT.ToSafeBool();

            bool isGroupCT = false;
            var globalInputJsonBody = JToken.Parse(globalInputBody);
            if (globalInputJsonBody.Type == JTokenType.Array)
            {
                if (dispatcherMessage.ApiOptions.TryGetValue("GroupCTCount", out string groupCtCountstr) && int.TryParse(groupCtCountstr, out int groupCtCount))
                    isGroupCT = globalInputJsonBody.Count() >= groupCtCount;
            }
            return isGroupCT;
        }

        private static string SetAsyncTrackerIdValue(DispatcherMessage dispatcherMessage)
        {
            string asyncTrackerId = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("AsyncTrackerId"))
                asyncTrackerId = dispatcherMessage.RequestHeaders["AsyncTrackerId"].FirstOrDefault();

            return asyncTrackerId;
        }

    }
}
