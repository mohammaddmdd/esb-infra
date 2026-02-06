using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.DoPayment.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""group-payment-register-file"">
            <parameter key=""fileName"" value=""{inputRequestModel.TransactionId}"" type=""constant""/>
            <parameter key=""customerNo"" value=""{inputRequestModel.CustomerNumber}"" type=""constant""/>
            <parameter key=""sourceDeposit"" value=""{inputRequestModel.SourceDeposit}"" type=""constant""/>
            <parameter key=""refundDeposit"" value=""{inputRequestModel.RefundDeposit}"" type=""constant""/>
            <parameter key=""discountPercent"" value=""{inputRequestModel.DiscountPercent}"" type=""constant""/>
            <parameter key=""sourceDepositCommission"" value=""{inputRequestModel.SourceDepositCommission}"" type=""constant""/>
            <parameter key=""billNumber"" value=""{inputRequestModel.BillNumber}"" type=""constant""/>
            <parameter key=""description"" value=""{inputRequestModel.Description}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}
