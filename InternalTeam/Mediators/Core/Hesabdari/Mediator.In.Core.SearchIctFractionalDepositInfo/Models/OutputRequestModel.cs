using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SearchIctFractionalDepositInfo.Models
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
        <usecase name=""search-ict-fractional-deposit-info"">
            <parameter key=""srcDepositNumber"" value=""{inputRequestModel.SourceDepositNumber}"" type=""constant""/>
            <parameter key=""fromApplyDate"" value=""{inputRequestModel.FromApplyDate}"" type=""constant""/>
            <parameter key=""toApplyDate"" value=""{inputRequestModel.ToApplyDate}"" type=""constant""/>
            <parameter key=""fromRemoveDate"" value=""{inputRequestModel.FromRemoveDate}"" type=""constant""/>
            <parameter key=""toRemoveDate"" value=""{inputRequestModel.ToRemoveDate}"" type=""constant""/>
            <parameter key=""lastOperationCode"" value=""{inputRequestModel.LastOperationCode}"" type=""constant""/>
            <parameter key=""firstIndex"" value=""{inputRequestModel.FirstIndex}"" type=""constant""/>
            <parameter key=""maxResult"" value=""{inputRequestModel.MaxResult}"" type=""constant""/>
        </usecase>
    </usecases>
</list>  ";
        }
    }
}
