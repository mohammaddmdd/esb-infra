using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.BatchTransferSatna.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage, string requestTransactionId)
        {
            string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            
            return $@"<?xml
 version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
<usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
    <usecase name=""register-group-c2c-message-from-outer-service"" transactionId=""{requestTransactionId}"">
        <parameter key=""fileContent"" value=""{inputRequest.FileContent}"" type=""constant""/>
        <parameter key=""fileUniqueIdentifier"" value=""{inputRequest.FileUniqueIdentifier}"" type=""constant""/>
        <parameter key=""detailType"" value=""{inputRequest.DetailType}"" type=""constant""/>
        <parameter key=""commissionDepositNumber"" value=""{inputRequest.CommissionDepositNumber}"" type=""constant""/>
        <parameter key=""senderDepositNumber"" value=""{inputRequest.SenderDepositNumber}"" type=""constant""/>
        <parameter key=""senderCustomerNumber"" value=""{inputRequest.SenderCustomerNumber}"" type=""constant""/>
        <parameter key=""asyncTrackerId"" value=""{inputRequest.AsyncTrackerId}"" type=""constant""/>
        <parameter key=""isRegisterDuplicateFileEnable"" value=""{inputRequest.IsRegisterDuplicateFileEnable}"" type=""constant""/>
    </usecase>
</usecases>
</list>";
        }
    }
}
