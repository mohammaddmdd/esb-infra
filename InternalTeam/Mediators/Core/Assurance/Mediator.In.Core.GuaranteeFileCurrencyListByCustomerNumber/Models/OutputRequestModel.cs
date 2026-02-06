using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GuaranteeFileCurrencyListByCustomerNumber.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8"" ?>
                    <list version=""2"">
	                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
		                    <usecase name=""guarantee-file-currency-list-by-customer-number"">
			                    <parameter key=""customerNumber"" value=""{inputRequest.CustomerNumber}""/>
		                    </usecase>
	                    </usecases>
                    </list>";
        }
    }
}
