using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GetAllGuarantorCasesByCustomerNumber.Models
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
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currenBranch=""{currentBranch}"">
                                <usecase name=""get-all-guarantor-cases-by-customer-number"">
                                    <parameter key=""customerNumber"" value=""{inputRequest.CustomerNumber}""/>
                                    <parameter key=""firstIndex"" value=""{inputRequest.FirstIndex}""/>
                                    <parameter key=""msxCount"" value=""{inputRequest.MaxCount}""/>
                                </usecase>
                        </usecases>
                        </list>";
        }
    }
}


