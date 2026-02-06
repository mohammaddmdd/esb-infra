using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SearchSignatureForCustomerByNumber.Models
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
    <usecases  username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
        <usecase pattern=""search-signature-for-customer-by-number.txt"" subsystem=""customer"" name=""search-signature-for-customer-by-number"">
            <request no=""1"">
                <parameter key=""customerNumber"" value=""{inputRequest.CustomerNumber}"" type=""constant""/>
                <parameter key=""index"" value=""{inputRequest.Index}"" type=""constant""/>
            </request>
        </usecase>
    </usecases>
</list>";
        }
    }
}
