using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.CancelTransferPaya.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel,string requestTransactionId)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}""  password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""cancel-ct-request"" transactionId=""{requestTransactionId}"">
             <parameter key=""endToEndId"" value=""{inputRequestModel.EndToEndId}"" type=""constant""/>
            <parameter key=""reasonRejection"" value=""{inputRequestModel.ReasonRejection}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}
