using ServiceBus.ApiGateway.Core.Business.MessageQueue;
namespace Mediator.In.Core.FullUnBlockingAccount.Models
{
    public class OutputRequestModel
    {
        public static string Create(InputRequestModel inputRequestModel, DispatcherMessage dispatcherMessage, string requestTranasctionId)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                          <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""full-unBlocking-account"" transactionId=""{requestTranasctionId}"">
                                <parameter key=""transactionDate"" value=""{inputRequestModel.TransactionDate}"" type=""constant""/>
                                <parameter key=""transactionTime"" value=""{inputRequestModel.TransactionTime}"" type=""constant""/>
                                <parameter key=""iban"" value=""{inputRequestModel.Iban}"" type=""constant""/>
                                <parameter key=""operatorCode"" value=""{inputRequestModel.OperatorCode}"" type=""constant""/>
                                <parameter key=""terminalNumber"" value=""{inputRequestModel.TerminalNumber}"" type=""constant""/>
                                <parameter key=""reasonBlockingAccount"" value=""{inputRequestModel.ReasonBlockingAccount}"" type=""constant""/>
                                <parameter key=""letterDate"" value=""{inputRequestModel.LetterDate}"" type=""constant""/>
                                <parameter key=""letterNumber"" value=""{inputRequestModel.LetterNumber}"" type=""constant""/>
                                <parameter key=""applicant"" value=""{inputRequestModel.Applicant}"" type=""constant""/>
                                <parameter key=""traceNumber"" value=""{inputRequestModel.TraceNumber}"" type=""constant""/>
                            </usecase>
                          </usecases>
                        </list>";
        }
    }
}
