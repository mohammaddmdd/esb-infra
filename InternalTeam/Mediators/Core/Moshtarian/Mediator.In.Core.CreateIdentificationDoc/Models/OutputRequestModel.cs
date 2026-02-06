using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.CreateIdentificationDoc.Models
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
                             <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
                                 <usecase pattern=""create-identification-docs-to-customer-for-service.txt"" subsystem=""customer"" name=""create-identification-docs-to-customer-for-service"">
                                     <request no=""1"">
                                         <parameter key=""customerNumber"" type=""constant"" value=""{inputRequestModel.CustomerNumber}""/>
                                         <parameter key=""identificationType"" type=""constant"" value=""{inputRequestModel.IdentificationType}""/>
                                         <parameter key=""signature"" type=""constant"" value=""{inputRequestModel.Signature}""/>
                                         <parameter key=""description"" type=""constant"" value=""{inputRequestModel.Description}""/>
                                     </request>
                                 </usecase>
                             </usecases>
                         </list>";
        }
    }
}
