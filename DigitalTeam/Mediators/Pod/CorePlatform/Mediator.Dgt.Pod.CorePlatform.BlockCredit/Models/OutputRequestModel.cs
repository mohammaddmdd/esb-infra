using Mediator.Dgt.Pod.CorePlatform.BlockCredit.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCredit.Models
{
    public class OutputRequest
    {

        /// <summary>
        /// OutputModels : hash => HashCode , amount => Amount, currency => Currency, wallet => wallet, uniqueId => TransactionId , paymentTerminalType => PaymentTerminalType
        /// OutputModels : redirectUrl => RedirectUrl , gateway => Gateway ,needSendVerificationSms => NeedSendVerificationSms , isCreditBlockPocket => IsCreditBlockPocket , documentDescription => DocumentDescription
        /// OutputModels : autoVerify => AutoVerify , groupType => GroupType , metadata => Metadata
        /// </summary>
        public static List<KeyValuePair<string, string>> CreateRequest(InputRequest inputRequest, string requestTransactionId, string wallet)
        {
            if (inputRequest == null)
                return null;

            var urlEncodedParams = new List<KeyValuePair<string, string>>();
            urlEncodedParams.AddRange(new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("hash", inputRequest.HashCode) ,
                new KeyValuePair<string, string>("amount", inputRequest.Amount.ToString()) ,
                new KeyValuePair<string, string>("currency", inputRequest.Currency) ,
                new KeyValuePair<string, string>("wallet", wallet),
                new KeyValuePair<string, string>("uniqueId", requestTransactionId)
            });

            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "paymentTerminalType", inputRequest.PaymentTerminalType);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "redirectUrl", inputRequest.RedirectUrl);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "gateway", inputRequest.Gateway);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "needSendVerificationSms", inputRequest.NeedSendVerificationSms.ToSafeString());
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "isCreditBlockPocket", inputRequest.IsCreditBlockPocket.ToSafeString());
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "documentDescription", inputRequest.DocumentDescription);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "autoVerify", inputRequest.AutoVerify.ToSafeString());
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "groupType", inputRequest.GroupType);
            CommonHelper.AddOnNotNullOrWhiteSpace(urlEncodedParams, "metadata", inputRequest.Metadata);


            return urlEncodedParams;
        }
    }
}
