using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Text;

namespace Mediator.Core.GetCustomerDeposits.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, string customerNumber, InputRequestModel requestModel = null)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            StringBuilder dateTime = new();
            if (!string.IsNullOrEmpty(requestModel?.Date))
            {
                dateTime.Append(requestModel.Date);
            }
            if (!string.IsNullOrEmpty(requestModel?.Time))
            {
                if (dateTime.ToString() != string.Empty)
                {
                    dateTime.Append('-');
                }
                dateTime.Append(requestModel.Time);
            }

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list>
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative""
              basedir=""/resources/service_patterns"">
        <usecase usePattern=""true"" pattern=""get-customer-deposits-info-light.txt"" subsystem=""deposit""
                 name=""get-customer-deposits-info-light"">
            <request no=""1"">
                <parameter key=""customerNumber"" value=""{customerNumber}"" type=""constant""/>
                <parameter key=""depositNumber"" value=""{requestModel?.DepositNumber}"" type=""constant""/>
                <parameter key=""currencySwiftCode"" value=""{requestModel?.CurrencySwiftCode}"" type=""constant""/>
                <parameter key=""dateTime"" value=""{dateTime}"" type=""constant""/>
                <parameter key=""depositTypeNumber"" value=""{requestModel?.DepositTypeNumber}"" type=""constant""/>
            </request>
        </usecase>
    </usecases>
</list>";
        }
    }
}
