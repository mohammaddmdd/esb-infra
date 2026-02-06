using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.TransferPayaRequest.Models
{
    public static class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, ClientMappingConfigModel configCoreUser, InputRequestModel requestItem, PersianDateTimeHelper transactiondate, string tid, bool confirmByCore, string asyncTrackerId)
        {
            var customerNumber = requestItem.CustomerNumber.ToSafeString();
            if(!string.IsNullOrEmpty(customerNumber) && customerNumber.Contains(","))
                customerNumber = customerNumber.Split(',').FirstOrDefault();

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                        <list version=""2"">
                                            <usecases username=""{configCoreUser.Username}"" password=""{configCoreUser.Password}"" ip=""{configCoreUser.Ip}"" currentBranch=""{configCoreUser.Branch}"" {configCoreUser.Client}>
                                                <usecase name=""register-ct-request"" transactionId=""{tid}"">
                                                    <parameter key=""senderReturnDepositNumber"" value=""{requestItem.SenderReturnDepositNumber.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""sourceDepositNumber"" value=""{requestItem.SourceDepNum.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""customerNumber"" value=""{customerNumber}"" type=""constant""/>
                                                    <parameter key=""melliCode"" value=""{requestItem.NationalCode}"" type=""constant""/>
                                                    <parameter key=""receiverName"" value=""{requestItem.RecieverFullName}"" type=""constant""/>
                                                    <parameter key=""destBankCode"" value=""{requestItem.DestBankCode}"" type=""constant""/>
                                                    <parameter key=""destIBAN"" value=""{requestItem.DestinationIban}"" type=""constant""/>
                                                    <parameter key=""dueDate"" value=""{transactiondate.ToString("yyyy/MM/dd")}"" type=""constant""/>
                                                    <parameter key=""sourceTMBillNumber"" value=""{requestItem.SourceTMBillNumber.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""amount"" value=""{requestItem.Amount}"" type=""constant""/>
                                                    <parameter key=""autoConfirmRequest"" value=""{confirmByCore}""  type=""constant""/>
                                                    <parameter key=""comment"" value=""{requestItem.Description}"" type=""constant""/>
                                                    <parameter key=""srcComment"" value=""{requestItem.SrcComment}"" type=""constant""/>
                                                    <parameter key=""destComment"" value=""{requestItem.DestComment}"" type=""constant""/>
                                                    <parameter key=""address"" value=""{requestItem.Address}"" type=""constant""/>
                                                    <parameter key=""phoneNumber"" value=""{requestItem.PhoneNumber}"" type=""constant""/>
                                                    <parameter key=""mobileNumber"" value=""{requestItem.MobileNumber}"" type=""constant""/>
                                                    <parameter key=""detailType""  value=""{requestItem.DetailType}"" type=""constant""/>
                                                    <parameter key=""commissionDepositNumber""  value=""{requestItem.CommissionDepositNumber}"" type=""constant""/>
                                                    <parameter key=""transactionBillNumber"" value=""{requestItem.TransactionBillNumber ?? ""}"" type=""constant""/>
                                                    <parameter key=""sentToCentralBankIban"" value=""{requestItem.SentToCentralBankIban.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""shahabCode"" value=""{requestItem.ShahabCode.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""postalCode"" value=""{requestItem.PostalCode.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""fullName"" value=""{requestItem.FullName.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""nationality"" value=""{requestItem.Nationality.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""isGroupCT"" value=""{SetIsGroupCTValue(dispatcherMessage, dispatcherMessage.GlobalInputBody, requestItem)}"" type=""constant""/>
                                                    <parameter key=""isFromBox"" value=""{requestItem.IsFromBox}"" type=""constant""/>
                                                    <parameter key=""asyncTrackerId"" value=""{asyncTrackerId}"" type=""constant""/>
                                                    <parameter key=""transactionChannelType"" value=""{(string.IsNullOrEmpty(requestItem.TransactionChannelType) ? "INTERNET" : requestItem.TransactionChannelType)}"" type=""constant""/>
                                                </usecase>
                                            </usecases>
                                        </list>";
        }

        public static bool SetIsGroupCTValue(DispatcherMessage dispatcherMessage, string globalInputBody, InputRequestModel inputRequest)
        {
            bool isGroupCT = false;

            if (inputRequest.IsGroupCT.HasValue && inputRequest.IsGroupCT.ToSafeBool())
                return true;

            if (dispatcherMessage.ApiOptions.TryGetValue("ValidGroupCommissionApiKeys", out string ValidGroupCommissionApiKeys) && (bool)ValidGroupCommissionApiKeys?.Split(',')?.Contains(dispatcherMessage.Client.ApiKey))
                isGroupCT = true;
            else
            {
                var globalInputJsonBody = JToken.Parse(globalInputBody);
                if (globalInputJsonBody.Type == JTokenType.Array)
                {
                    if (dispatcherMessage.ApiOptions.TryGetValue("GroupCTCount", out string groupCtCountstr) && int.TryParse(groupCtCountstr, out int groupCtCount))
                        isGroupCT = globalInputJsonBody.Count() >= groupCtCount;
                }
            }

            return isGroupCT;
        }
    }
}
