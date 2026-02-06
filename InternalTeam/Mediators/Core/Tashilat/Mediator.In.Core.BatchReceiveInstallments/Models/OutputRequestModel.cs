using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.BatchReceiveInstallments.Models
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
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name= ""batch-receive-installments""> 
                                    <parameter key=""encodedFile"" value=""{inputRequest.EncodedFile}"" type=""constant""/>
                                    <parameter key=""depositNumber"" value=""{inputRequest.DepositNumber}"" type=""constant""/>
                                    <parameter key=""operationType"" value=""{inputRequest.OperationType}"" type=""constant""/>
                                    <parameter key=""identifier"" value=""{inputRequest.Identifier}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}
