using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.GuaranteeTypeListForCustomerNumberByCurrency.Models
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
		                        <usecase name=""guarantee-type-list-for-customer-number-by-currency"">
			                        <parameter key=""customerNumber"" value=""{inputRequest.CustomerNumber}""/>
			                        <parameter key=""currencySwiftCode"" value=""{inputRequest.CurrencySwiftCode}""/>
		                        </usecase>
	                        </usecases>
                        </list>";
        }
    }
}
