using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SearchLoanIB3.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequest)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""search-loan-ib-3"">
            <parameter key=""customerNumber"" value=""{inputRequest.CustomerNumber}""/>
            <parameter key=""fromDate"" value=""{inputRequest.FromDate}""/>
            <parameter key=""toDate"" value=""{inputRequest.ToDate}""/>
            <parameter key=""fileNumber"" value=""{inputRequest.FileNumber}""/>
            <parameter key=""firstIndex"" value=""{inputRequest.FirstIndex}""/>
            <parameter key=""maxCount"" value=""{inputRequest.MaxCount}""/>
            <parameter key=""loanTypeCode"" value=""{inputRequest.LoanTypeCode}""/>
            <parameter key=""statusCode"" value=""{inputRequest.StatusCode}""/>
	        <parameter key=""effectiveDate"" value=""{inputRequest.EffectiveDate}""/>
            <parameter key=""manualId"" value=""{inputRequest.ManualId}""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}
