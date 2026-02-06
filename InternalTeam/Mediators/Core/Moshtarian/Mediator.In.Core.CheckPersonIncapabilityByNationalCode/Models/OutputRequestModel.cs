using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.CheckPersonIncapabilityByNationalCode.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        { 
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list>
    <usecases  username=""{username}"" password=""{password}"" ip=""{ip}""  currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
        <usecase pattern=""check-person-incapability-by-national-code.txt"" subsystem=""customer"" name=""check-person-incapability-by-national-code"">
            <request no=""1"">
                <parameter key=""nationalCode"" value=""{inputRequest.NationalCode}"" type=""constant""/>
            </request>
        </usecase>
    </usecases>
</list>";
        }
    }
}