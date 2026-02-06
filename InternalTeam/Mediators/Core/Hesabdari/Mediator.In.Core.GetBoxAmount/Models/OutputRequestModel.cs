using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GetBoxAmount.Models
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
<list>
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" addressmode=""relative""
              basedir=""/resources/initialization""
              currentBranch=""{currentBranch}"">
        <usecase name=""get-box-amount-service"" subsystem=""gl"" pattern=""pattern/get-box-amount-service.txt"">
            <request no=""1"">
                <parameter key=""personnelCode"" value=""{inputRequestModel.PersonnelCode}"" type=""constant""/>
                <parameter key=""boxOpen"" value=""{inputRequestModel.BoxOpen}"" type=""constant""/>
                <parameter key=""boxAccountOpen"" value=""{inputRequestModel.BoxAccountOpen}"" type=""constant""/>
                <parameter key=""branchCode"" value=""{inputRequestModel.BranchId}"" type=""constant""/>
                <parameter key=""swiftCode"" value=""{inputRequestModel.CurrencyId}"" type=""constant""/>
                <parameter key=""firstResult"" value=""{inputRequestModel.FirstResult}"" type=""constant""/>
                <parameter key=""maxResult"" value=""{inputRequestModel.MaxResult}"" type=""constant""/>
            </request>
        </usecase>
    </usecases>
</list>";
        }
    }
}
