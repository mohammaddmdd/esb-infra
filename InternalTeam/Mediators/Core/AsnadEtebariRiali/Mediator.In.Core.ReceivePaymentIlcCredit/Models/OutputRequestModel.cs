using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.ReceivePaymentIlcCredit.Models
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
        <usecase name=""receive-payment-ilcCredit-service"">
            <parameter key=""creditNumber"" value=""{inputRequestModel.CreditNumber}""/>
            <parameter key=""paymentComment"" value=""{inputRequestModel.PaymentComment}""/>
            <parameter key=""paymentAmount"" value=""{inputRequestModel.PaymentAmount}""/>
            <parameter key=""customerDepositNumber"" value=""{inputRequestModel.CustomerDepositNumber}""/>
        </usecase>
    </usecases>
</list>";               
        }
    }
}
