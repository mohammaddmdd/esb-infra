using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Text.RegularExpressions;

namespace Mediator.Cms.IssueNewCard.Models
{
    internal class OutputRequestModel
    {
        public static Dictionary<string, string> Create(ClientModel client, InputRequestModel model, string username, string password)
        {
            var regex = new Regex("<RSAKeyValue><Modulus>(.*)</Modulus>");
            var matchedItem = regex.Match(client.CryptographyResponsePublicKey);
            var publicKey = matchedItem.Groups[1].ToString();
            var feePayType = (model.FeePayType == 0) ? "2" : "4";
            var outputRequestModel = new Dictionary<string, string>
            {
                { "serviceName", "requestAndIssueDebitCard" },
                { "userName", username },
                { "password", password },
                { "isReal", model.CustomerType.ToSafeString() },
                { "customerNumber", model.CustomerNumber },
                { "nationalId", model.NationalId },
                { "transactionId", model.TransactionId },
                { "changeNameOnCard", model.ChangeNameOnCard.ToSafeString() },
                { "cardHolderFullName", model.CardHolderFullName },
                { "cardHolderLatinName", model.CardHolderLatinName },
                { "depositNumber", model.DepositNumber },
                { "cardGroupId", model.CardGroupId.ToSafeString() },
                { "expireDate", model.ExpireDate },
                { "feePayType", feePayType },
                { "applyFeeDiscount", model.ApplyFeeDiscount.ToSafeString() },
                { "appliedFeeAmount", model.AppliedFeeAmount.ToSafeString() },
                { "discountDesc", model.DiscountDescription },
                { "discountCause", (model.DiscountCause.ToSafeInt()).ToSafeString() },
                { "additionalField", model.AdditionalField },
                { "fileDesc", model.FileDescription },
                { "branchCode", model.BranchCode},
                { "publicKeyStr", publicKey},
                { "cardGroupCode", model.CardGroupCode.ToSafeString() },
                { "deviceIP", model.DeviceIP },
                { "terminalId", model.TerminalId },
                { "terminalTypeCode", model.TerminalTypeCode },
                { "userId", model.UserId },
            };
            outputRequestModel.Add("SubAccountNumbers", model.SubAccountNumbers?.Aggregate((a, b) => a + ',' + b));

            return outputRequestModel;
        }
    }
}
