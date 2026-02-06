using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.AddOrUpdateSMSInfo.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage, string RequestTransactionId)
        {

            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""add-or-update-deposit-sms-info"" transactionId=""{RequestTransactionId}"">
            <parameter key=""depositNumber"" value=""{inputRequest.DepositNumber}"" type=""constant""/>
            <parameter key=""sendSmsForDebtor"" value=""{inputRequest.SendSmsForDebtor?.ToSafeString().ToLower()}"" type=""constant""/>
            <parameter key=""sendSmsForCreditor"" value=""{inputRequest.SendSmsForCreditor?.ToSafeString().ToLower()}"" type=""constant""/>
            <parameter key=""smsCreditorAmountFrom"" value=""{inputRequest.SmsCreditorAmountFrom}"" type=""constant""/>
            <parameter key=""smsCreditorAmountTo"" value=""{inputRequest.SmsCreditorAmountTo}"" type=""constant""/>
            <parameter key=""smsDebtorAmountFrom"" value=""{inputRequest.SmsDebtorAmountFrom}"" type=""constant""/>
            <parameter key=""smsDebtorAmountTo"" value=""{inputRequest.SmsDebtorAmountTo}"" type=""constant""/>
            <parameter key=""sendSmsForDebtorChequeClearType"" value=""{inputRequest.SendSmsForDebtorChequeClearType?.ToSafeString().ToLower()}"" type=""constant""/>
            <parameter key=""sendSmsForCreditorChequeClearType"" value=""{inputRequest.SendSmsForCreditorChequeClearType?.ToSafeString().ToLower()}"" type=""constant""/>
            <parameter key=""sendSmsForCreditorInterestType"" value=""{inputRequest.SendSmsForCreditorInterestType?.ToSafeString().ToLower()}"" type=""constant""/>
            <parameter key=""sendSmsForDebtorTransferMoney"" value=""{inputRequest.SendSmsForDebtorTransferMoney?.ToSafeString().ToLower()}"" type=""constant""/>
            <parameter key=""sendSmsForCreditorTransferMoney"" value=""{inputRequest.SendSmsForCreditorTransferMoney?.ToSafeString().ToLower()}"" type=""constant""/>
            <parameter key=""showDepositAmount"" value=""{inputRequest.ShowDepositAmount?.ToSafeString().ToLower()}"" type=""constant""/>
            <parameter key=""sendSmsForDebtorATMType"" value=""{inputRequest.SendSmsForDebtorATMType?.ToSafeString().ToLower()}"" type=""constant""/>
            <parameter key=""sendSmsForDebtorChequeBranchType"" value=""{inputRequest.SendSmsForDebtorChequeBranchType?.ToSafeString().ToLower()}"" type=""constant""/>
            <parameter key=""sendSmsForDebtorSupporterType"" value=""{inputRequest.SendSmsForDebtorSupporterType?.ToSafeString().ToLower()}"" type=""constant""/>
            <parameter key=""notGetCommission"" value=""{inputRequest.NotGetCommission?.ToSafeString().ToLower()}"" type=""constant""/>
            <parameter key=""customerNumber"" value=""{CreateList(inputRequest.CustomerNumber)}"" type=""constant""/>
            <parameter key=""cellphoneNumber"" value=""{CreateList(inputRequest.CellphoneNumber)}"" type=""constant""/>
            <parameter key=""excludedCustomerNumber"" value=""{CreateList(inputRequest.ExcludedCustomerNumber)}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }

        private static string CreateList(List<string> input)
        {
            if (input == null || !input.Any())
                return string.Empty;
            else
                return string.Join('#', input);
        }
    }


}

