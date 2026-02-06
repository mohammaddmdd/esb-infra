using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.PersistChequeBookRequest.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list>
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative"" basedir=""/resources/service_patterns"">
        <usecase name=""sayad-issue-chequebook"" subsystem=""cheque"" pattern=""persist-chequebook-request-service.txt"" >
            <request no=""1"">
                <parameter type=""constant"" key=""committedDepositNumber"" value=""{requestModel.CommittedDepositNumber}""/>
                <parameter type=""constant"" key=""chequeBookType"" value=""{requestModel.ChequeBookType}""/>
                <parameter type=""constant"" key=""numOfCheques"" value=""{requestModel.NumOfCheques}""/>
                <parameter type=""constant"" key=""currencySwiftCode"" value=""{requestModel.CurrencySwifCode}""/>
            </request>
        </usecase>
    </usecases>
</list>";           
        }
    }
}
