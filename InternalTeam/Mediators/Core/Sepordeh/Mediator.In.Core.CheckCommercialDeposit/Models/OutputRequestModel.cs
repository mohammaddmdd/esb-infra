using Mediator.In.Core.CheckCommercialDeposit.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Core.CheckCommercialDeposit.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions[Consts.CoreUsername];
            var password = dispatcherMessage.ApiOptions[Consts.CorePassword];
            var ip = dispatcherMessage.ApiOptions[Consts.CoreIp];
            var currentBranch = dispatcherMessage.ApiOptions[Consts.CoreCurrentBranch];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""check-commercial-deposit"">
            <parameter key=""depositNumberOrIban"" value=""{inputRequestModel.DepositNumberOrIban}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}
