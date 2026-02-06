using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GrantLoan.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""grant-loan"">
            <parameter key=""branchGroup"" value=""{inputRequestModel.BranchGroup}""/>
            <parameter key=""customerNumber"" value=""{inputRequestModel.CustomerNumber}"" type=""constant""/>
            <parameter key=""loanTypeCode"" value=""{inputRequestModel.LoanTypeCode}""/>
            <parameter key=""requestedAmount"" value=""{inputRequestModel.RequestedAmount}""/>
            <parameter key=""fileNumber"" value=""{inputRequestModel.FileNumber}""/>
            <parameter key=""depositNumber"" value=""{inputRequestModel.DepositNumber}""/>
            <parameter key=""transferAmount"" value=""{inputRequestModel.TransferAmount}""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}﻿