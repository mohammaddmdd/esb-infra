using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.BatchCancelReceiveInstallmentsAndMoveToDemands.Models
{
    public class OutputRequest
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
                            <usecase name=""batch-cancel-receive-installments-and-move-to-demands"">
                                <parameter key=""encodedFile"" value=""{inputRequestModel.EncodedFile}""/>
                                <parameter key=""typeOfCancelPayment"" value=""{inputRequestModel.TypeOfCancelPayment}""/>
                                <parameter key=""identifier"" value=""{inputRequestModel.Identifier}""/>
                            </usecase>
                        </usecases>
                    </list>";
        }
    }
}