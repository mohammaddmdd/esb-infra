using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Shared.Helpers;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models
{
    public class OutputRequestTest
    {
        public static Dictionary<string, string> CreateRequest(InputRequestTest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "letterNumber" , inputRequest.Number},
                { "letterCause" , inputRequest.BlockLetterCause},
            };
            CommonHelper.AddOnNotNull(queryString, "userId", inputRequest.UserId);
            CommonHelper.AddOnNotNull(queryString, "sheba", inputRequest.Iban);
            CommonHelper.AddOnNotNull(queryString, "wallet", inputRequest.Wallet);
            CommonHelper.AddOnNotNull(queryString, "currency", inputRequest.Currency);
            CommonHelper.AddOnNotNull(queryString, "type", inputRequest.Type);
            CommonHelper.AddOnNotNull(queryString, "uniqueId", inputRequest.TransactionId);
            CommonHelper.AddOnNotNull(queryString, "amount", inputRequest.Amount.ToSafeStringDecimalFormat());
            CommonHelper.AddOnNotNull(queryString, "letterTitle", inputRequest.LetterTitle);
            CommonHelper.AddOnNotNull(queryString, "letterDate", inputRequest.LetterDate);
            CommonHelper.AddOnNotNull(queryString, "letterDescription", inputRequest.LetterDescription);
            CommonHelper.AddOnNotNull(queryString, "letterFileAddress", inputRequest.LetterFileAddress);
            CommonHelper.AddOnNotNull(queryString, "sendSms", inputRequest.SendSms);
            CommonHelper.AddOnNotNull(queryString, "blockEndDate", inputRequest.DueDate);
            CommonHelper.AddOnNotNull(queryString, "letterOrganization", inputRequest.Organization);

            return queryString;
        }
    }
}