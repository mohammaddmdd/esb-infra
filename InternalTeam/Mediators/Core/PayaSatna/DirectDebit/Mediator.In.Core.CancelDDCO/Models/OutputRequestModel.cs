using Mediator.In.Core.CancelDDCO.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;

namespace Mediator.In.Core.CancelDDCO.Models
{
    public class OutputRequestModel
    {
        public static async Task<string> CreateAsync(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequestModel inputRequestModel)
        {
            var transactionId = await requestManager.GenerateNewTid(dispatcherMessage.Client, true);
            var username = dispatcherMessage.ApiOptions[Consts.CoreUsername];
            var password = dispatcherMessage.ApiOptions[Consts.CorePassword];
            var ip = dispatcherMessage.ApiOptions[Consts.CoreIp];
            var currentBranch = dispatcherMessage.ApiOptions[Consts.CoreCurrentBranch];
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""cancel-ddco"" transactionId=""{transactionId}"">
                                <parameter key=""endToEndId"" value=""{inputRequestModel.EndToEndId}"" type=""constant""/>
                                <parameter key=""cancelReason"" value=""{inputRequestModel.CancelReason}"" type=""constant""/>
                                <parameter key=""cancelReasonDescription"" value=""{inputRequestModel.CancelReasonDescription}"" type=""constant""/>
                            </usecase>
                        </usecases>
                    </list>";
        }
    }
}
