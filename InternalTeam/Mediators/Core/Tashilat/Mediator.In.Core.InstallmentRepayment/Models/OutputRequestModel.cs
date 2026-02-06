using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.InstallmentRepayment.Models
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
    <usecase name=""receive-installment-ib-1"" transactionId=""{inputRequest.TransactionId}"">
      <parameter key=""glEntity"" value=""{inputRequest.DepositNumber}""/>
      <parameter key=""type"" value=""{inputRequest.Type}""/>
      <parameter key=""amount"" value=""{inputRequest.Amount}""/>
      <parameter key=""fileNumber"" value=""{inputRequest.FileNumber}""/>
      <parameter key=""effectiveDate"" value=""{inputRequest.EffectiveDate}""/>
      <parameter key=""location"" value=""{inputRequest.Location}""/>
      <parameter key=""transferMoneyBillNumber"" value=""{inputRequest.TransferMoneyBillNumber}""/>
    </usecase>
  </usecases>
</list>";
        }
    }
}
