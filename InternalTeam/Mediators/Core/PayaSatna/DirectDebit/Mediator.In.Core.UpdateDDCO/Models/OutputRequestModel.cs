using Mediator.In.Core.UpdateDDCO.Shared;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;

namespace Mediator.In.Core.UpdateDDCO.Models
{
    public class OutputRequest
    {
        public static async Task<string> Create(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            var transactionId = await requestManager.GenerateNewTid(dispatcherMessage.Client, true);
            var username = dispatcherMessage.ApiOptions[Consts.CoreUsername];
            var password = dispatcherMessage.ApiOptions[Consts.CorePassword];
            var ip = dispatcherMessage.ApiOptions[Consts.CoreIP];
            var currentBranch = dispatcherMessage.ApiOptions[Consts.CoreCurrentBranch];

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<list version=""2"">
    <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
        <usecase name=""update-ddco"" transactionId=""{transactionId}"">
            <parameter key=""endToEndId"" value=""{inputRequest.EndToEndId}"" type=""constant""/>
            <parameter key=""preNotificationDate"" value=""{inputRequest.PreNotificationDate}"" type=""constant""/>
            <parameter key=""preNotificationId"" value=""{inputRequest.PreNotificationId}"" type=""constant""/>
            <parameter key=""purposeCode"" value=""{inputRequest.PurposeCode}"" type=""constant""/>
            <parameter key=""requestCollectionDate"" value=""{inputRequest.RequestCollectionDate}"" type=""constant""/>
            <parameter key=""additionalInformation"" value=""{inputRequest.AdditionalInformation}"" type=""constant""/>
            <parameter key=""amount"" value=""{inputRequest.Amount}"" type=""constant""/>
            <parameter key=""transferMoneyBillNumber"" value=""{inputRequest.TransferMoneyBillNumber}"" type=""constant""/>
        </usecase>
    </usecases>
</list>";
        }
    }
}
