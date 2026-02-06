using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Diagnostics.CodeAnalysis;

namespace Mediator.In.Core.ViewDepositSignatureFormula.Models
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
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"" >
        <usecase name=""view-deposit-signature-formula"">
            <parameter key=""depositNumber"" value=""{requestModel.DepositNumber}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}
