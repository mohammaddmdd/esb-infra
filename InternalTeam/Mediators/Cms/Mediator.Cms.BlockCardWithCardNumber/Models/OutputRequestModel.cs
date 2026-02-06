using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.Cms.BlockCardWithCardNumber.Models
{
    internal class OutputRequestModel
    {
        public static void CreateQueryString(DispatcherMessage dispatcherMessage, InputRequestModel request, CauseEnum cause)
        {
            var username = dispatcherMessage.ApiOptions["CMSHttpUsername"];
            var password = dispatcherMessage.ApiOptions["CMSHttpPassword"];
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
            {
                { "serviceName", "hotCardFromBranch" },
                { "userName", username },
                { "password", password },
                { "cardPAN", request.CardNumber },
                { "cause", ((int)cause).ToString() },
                { "clientType", request.ClientType },
                { "feePayType", request.FeePayType },
                { "payFeeAccountNumber", request.PayFeeAccountNumber },
                { "deviceIP", request.DeviceIP },
                { "terminalId", request.TerminalId },
                { "terminalTypeCode", request.TerminalTypeCode }
            };
        }
    }
}
