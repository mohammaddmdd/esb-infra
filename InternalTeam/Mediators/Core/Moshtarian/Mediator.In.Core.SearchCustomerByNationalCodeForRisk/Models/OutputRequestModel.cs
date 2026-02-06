using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.SearchCustomerByNationalCodeForRisk.Models
{
    public static class OutputRequestModel
    {
        public static string GenerateXmlRequest(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                 <list>
                     <usecases  username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns/v1"">
                         <usecase pattern=""search-customer-detail-info-by-nationalCode.txt"" subsystem=""customer"" name=""search-customer-detail-info-by-nationalCode"">
                             <request no=""1"">
                                 <parameter key=""nationalCode"" value=""{inputRequestModel.NationalCode}"" type=""constant""/>
                             </request>
                         </usecase>
                     </usecases>
                 </list>";
        }
    }
}