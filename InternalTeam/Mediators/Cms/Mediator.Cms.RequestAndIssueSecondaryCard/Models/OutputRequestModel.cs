using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text.RegularExpressions;

namespace Mediator.Cms.RequestAndIssueSecondaryCard.Models
{
    public static class OutputRequestModel
    {
        public static async Task GenerateRequestModel(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequestModel requestItem)
        {
            var regex = new Regex("<RSAKeyValue><Modulus>(.*)</Modulus>");
            var client = await requestManager.GetClientByIdAsync(dispatcherMessage.ClientId);
            var matchedItem = regex.Match(client.CryptographyResponsePublicKey);
            var publicKey = matchedItem.Groups[1].ToString();

            var userName = dispatcherMessage.ApiOptions["CMSHttpUsername"];
            var password = dispatcherMessage.ApiOptions["CMSHttpPassword"];

            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
            {
                { "userName",  userName },
                { "password", password },
                { "serviceName", "requestAndIssueSecondaryCard" },
                { "cardPAN", requestItem.CardNumber },
                { "transactionId", requestItem.TransactionId },
                { "requestCause", ((int)requestItem.RequestCause).ToString() },
                { "fileDesc", requestItem.FileDesc },
                { "feedepositNumber", requestItem.DepositNumber },
                { "feePayType", ((int)requestItem.PayType).ToString() },
                { "applyFeeDiscount", requestItem.ApplyFeeDiscount.ToString() },
                { "appliedFeeAmount", requestItem.AppliedFeeAmount },
                { "discountCause", ((int?)requestItem.DiscountCause).ToString() },
                { "discountDesc", requestItem.DiscountDesc },
                { "additionalField", requestItem.AdditionalField },
                { "address", requestItem.Address },
                { "postalCode", requestItem.PostalCode },
                { "mobileNumber", requestItem.MobileNumber },
                { "confirmationCode", requestItem.ConfirmationCode },
                { "issueSecondaryCardType", requestItem.IssueSecondaryCardType },
                { "publicKeyStr", publicKey },
                { "deviceIP", requestItem.DeviceIP },
                { "terminalId", requestItem.TerminalId },
                { "terminalTypeCode", requestItem.TerminalTypeCode }
            };

            if (!string.IsNullOrEmpty(requestItem.ExpireDate))
            {
                dispatcherMessage.EndPointModel.QueryStrings.Add("expireDate", requestItem.ExpireDate);
            }
        }

    }
}
