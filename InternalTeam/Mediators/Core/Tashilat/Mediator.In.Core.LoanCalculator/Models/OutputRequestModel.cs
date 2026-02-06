using ServiceBus.ApiGateway.Core.Business.MessageQueue;


namespace Mediator.In.Core.LoanCalculator.Models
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
        <usecase name= ""loan-calculator-service"">
            <parameter key=""loanTypeCode"" value=""{inputRequestModel.LoanTypeCode}""/>
            <parameter key=""amount"" value=""{inputRequestModel.Amount}""/>
            <parameter key=""duration"" value=""{inputRequestModel.Duration}""/>
            <parameter key=""economicalSectionCode"" value=""{inputRequestModel.EconomicalSectionCode}""/>
            <parameter key=""currency"" value=""{inputRequestModel.Currency}""/>
            <parameter key=""breakPeriod"" value=""{inputRequestModel.BreakPeriod}""/>
            <parameter key=""customerType"" value=""{inputRequestModel.CustomerType}""/>
            <parameter key=""paymentTypeCode"" value=""{inputRequestModel.PaymentTypeCode}""/>
            <parameter key=""installmentCount"" value=""{inputRequestModel.InstallmentCount}""/>
            <parameter key=""grantConditionTitle"" value=""{inputRequestModel.GrantConditionTitle}""/>
        </usecase>
    </usecases>
</list>
";
        }
    }
}
