using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.In.Cms.RefundGiftCardAmount.Models
{
    public static class OutputRequestModel
    {
        public static void GenerateQueryStringRequest(DispatcherMessage dispatcherMessage, InputRequestModel requestModel)
        {
            var username = dispatcherMessage.ApiOptions["CMSHttpUsername"];
            var password = dispatcherMessage.ApiOptions["CMSHttpPassword"];
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
             {
                   { "serviceName", "refundGiftCardAmount" },
                   { "userName", username },
                   { "password", password },
                   { "cardPAN", requestModel.CardNumber },
                   { "doRefundTotalAmount", requestModel.DoRefundTotalAmount.ToString() },
                   { "amountOfRefund", requestModel.AmountOfRefund?.ToString() },
                   { "refundingAmountType", requestModel.RefundingAmountType.ToString() },
                   { "destinationAccNumber", requestModel.DestinationAccountNumber },
                   { "doingHot", requestModel.DoingHot.ToString() },
                   { "hottingCause", requestModel.HottingCause },
                   { "hottingCauseDesc", requestModel.HottingCauseDesc },
                   { "deviceIP", requestModel.DeviceIP },
                   { "terminalId", requestModel.TerminalId },
                   { "terminalTypeCode", requestModel.TerminalTypeCode }
             };
        }
    }
}
