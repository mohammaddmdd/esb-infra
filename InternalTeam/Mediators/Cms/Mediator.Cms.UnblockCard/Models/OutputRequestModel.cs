using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Cms.UnblockCard.Models
{
    internal class OutputRequestModel
    {
        public static Dictionary<string, string> CreateRequest(DispatcherMessage dispatcherMessage, InputRequestModel model)
        {
            var username = dispatcherMessage.ApiOptions["CMSHttpUsername"];
            var password = dispatcherMessage.ApiOptions["CMSHttpPassword"];
            return new Dictionary<string, string>
            {
                { "serviceName", "enableCardFromBranch" },
                { "userName", username },
                { "password", password },
                { "cardPAN", model.CardNumber },
                { "clientType", model.ClientType },
                { "feePayType", model.FeePayType },
                { "feeDepositNumber", model.FeeDepositNumber },
                { "deviceIP", model.DeviceIP },
                { "terminalId", model.TerminalId },
                { "terminalTypeCode", model.TerminalTypeCode }
            };
        }
    }
}
