using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Core.CustomerSignatureChange.Models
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
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/initialization"">
                                <usecase pattern=""pattern/customer/create-identification-docs-to-customer-by-service.txt"" subsystem=""customer"" name=""create-identification-docs-to-customer-by-service"" >
                                    <request no=""1"">
                                        <parameter key=""customerNumber"" type=""constant"" value=""{inputRequestModel.CustomerNumber}""/>
                                        <parameter key=""signature"" type=""constant"" value=""{RemoveInvalidChars(inputRequestModel.Signature)}""/>
                                    </request>
                                </usecase>
                            </usecases>
                        </list>";
        }

        private static string RemoveInvalidChars(string base64String)
        {
            //better choice is write a customConverter For All base64 invalid char remover... 
            base64String = base64String.Replace(@"\n", string.Empty);
            base64String = base64String.Replace(@"\", string.Empty);
            return base64String;
        }
    }
}