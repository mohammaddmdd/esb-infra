using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.MainViewDepositTransaction.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel requestItem)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            var sb = new StringBuilder().Append($@"<list>
            <usecases username=""{username}"" password=""{password}"" currentBranch=""{currentBranch}"" ip=""{ip}"" basedir=""/resources/service_patterns"" addressmode=""relative"">
            <usecase pattern=""view-deposit-transactions.txt"" subsystem=""deposit"" name=""DEPOSIT_BILL"">
            <request no=""1""/>
            <request no=""2""/>
            <request no=""3"">
            <parameter type=""constant"" value=""{requestItem.DepositNumber}"" key=""depositNumber""/>
            <parameter type=""constant"" value=""{requestItem.FromDate}"" key=""fromDate""/>
            <parameter type=""constant"" value=""{requestItem.ToDate}"" key=""toDate""/>
            <parameter type=""constant"" value=""{requestItem.ResultCount.ToSafeString()}"" key=""count""/>
            <parameter type=""constant"" value=""{requestItem.FirstIndex.ToSafeString()}"" key=""firstIndex""/>
            <parameter type=""constant"" value=""{requestItem.FromTime}"" key=""fromTime""/>
            <parameter type=""constant"" value=""{requestItem.ToTime}"" key=""toTime""/>
            <parameter key=""debtorAmountTo"" value=""{requestItem.DebtorAmountTo}"" type=""constant""/>
            <parameter key=""debtorAmountFrom"" value=""{requestItem.DebtorAmountFrom}"" type=""constant""/>
            <parameter key=""creditorAmountTo"" value=""{requestItem.CreditorAmountTo}"" type=""constant""/>
            <parameter key=""creditorAmountFrom"" value=""{requestItem.CreditorAmountFrom}"" type=""constant""/>
            <parameter key=""transactionCount"" value=""{requestItem.TransactionCount}"" type=""constant""/>");
            if (!string.IsNullOrEmpty(requestItem.Currencies))
                sb.Append($@"<parameter type=""constant"" value=""{requestItem.Currencies}"" key=""currencies""/>");
            sb.Append($@"</request>
            </usecase>
            </usecases>
            </list>");

            return sb.ToString();

        }
    }
}
