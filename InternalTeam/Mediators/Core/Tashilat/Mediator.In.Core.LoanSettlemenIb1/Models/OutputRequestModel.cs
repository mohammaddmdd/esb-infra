using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.LoanSettlemenIb1.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, string requestTransactionId)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
         <usecase name= ""settle-loan-ib-1"" transactionId=""{requestTransactionId}"">
             <parameter key=""fileNumber"" value=""{inputRequestModel.FileNumber}""/>
            <parameter key=""type"" value=""{inputRequestModel.Type}""/>
            <parameter key=""amount"" value=""{inputRequestModel.Amount}""/>
            <parameter key=""glEntity"" value=""{inputRequestModel.GlEntity}""/>
            <parameter key=""effectiveDate"" value=""{inputRequestModel.EffectiveDate}""/>
            <parameter key=""location"" value=""{inputRequestModel.Location}""/>
            <parameter key=""interestGlEntity"" value=""{inputRequestModel.InterestGlEntity}""/>
        </usecase>
    </usecases>
</list> ";
        }
    }
}
