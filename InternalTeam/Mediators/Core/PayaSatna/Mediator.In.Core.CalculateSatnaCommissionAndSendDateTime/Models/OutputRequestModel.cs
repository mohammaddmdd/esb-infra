using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.CalculateSatnaCommissionAndSendDateTime.Models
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
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""calculate-satna-commission-and-send-date-time"" {SetTransactionId(inputRequestModel.TransactionId)}>
                                    <parameter key=""creationDate"" value=""{inputRequestModel.CreationDate}"" type=""constant""/>
                                    <parameter key=""creationTime"" value=""{inputRequestModel.CreationTime}"" type=""constant""/>
                                    <parameter key=""amount"" value=""{inputRequestModel.Amount}"" type=""constant""/>
                                    <parameter key=""destBankCode"" value=""{inputRequestModel.DestBankCode}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }

        private static string SetTransactionId(string transactionId)
        {
            if (!string.IsNullOrEmpty(transactionId))
                return $@"transactionId=""{transactionId}""";
            return null;
        }
    }
}
