using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.ShowLastChequeState.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage)
        {
            string username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            string password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            string ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            string currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                <list>
                    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" addressmode=""relative""
                     basedir=""/resources/service_patterns"">
                    <usecase pattern=""show-last-cheque-state-service.txt"" subsystem=""cheque""
                    name=""show-last-cheque-state-service"">
                     <request no=""1"">
                        <parameter type=""constant"" key=""fromChequeDate""  value=""{inputRequestModel.FromChequeDate}""/>
                        <parameter type=""constant"" key=""toChequeDate""  value=""{inputRequestModel.ToChequeDate}""/>
                        <parameter type=""constant"" key=""payeeDepositNumber""  value=""{inputRequestModel.PayeeDepositNumber}""/>
                        <parameter type=""constant"" key=""chequeStateCode""  value=""{inputRequestModel.ChequeStateCode}""/>
                        <parameter type=""constant"" key=""firstResult"" value=""{inputRequestModel.FirstResult}""/>
                        <parameter type=""constant"" key=""maxResult"" value=""{inputRequestModel.MaxResult}""/>
                     </request>
                    </usecase>
                    </usecases>
                </list>";
        }
    }
}
