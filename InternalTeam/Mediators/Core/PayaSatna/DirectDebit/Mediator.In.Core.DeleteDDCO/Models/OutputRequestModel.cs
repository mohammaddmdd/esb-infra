using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;

namespace Mediator.In.Core.DeleteDDCO.Models
{
    public class OutputRequestModel
    {
        public static async Task<string> CreateAsync(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel, IRequestManager requestManager)
        {
            var transactionId = await requestManager.GenerateNewTid(dispatcherMessage.Client, true);
            if (transactionId == null)
                throw new MediatorException("Check BTM", 0);

            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""delete-ddco"" transactionId=""{transactionId}"">
            <parameter key=""endToEndId"" value=""{inputRequestModel.EndToEndId}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}