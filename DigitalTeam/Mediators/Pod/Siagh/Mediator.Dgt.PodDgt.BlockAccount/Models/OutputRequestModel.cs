using Mediator.Dgt.PodDgt.BlockAccount.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.BlockAccount.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> CreateRequest(InputRequest inputRequest, string requestTransactionId)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "letterNumber" , inputRequest.Number},
                { "letterCause" , inputRequest.BlockLetterCause},
            };
            CommonHelper.CheckNotNull(queryString, "userId", inputRequest.UserId);
            CommonHelper.CheckNotNull(queryString, "sheba", inputRequest.Iban);
            CommonHelper.CheckNotNull(queryString, "wallet", inputRequest.Wallet);
            CommonHelper.CheckNotNull(queryString, "currency", inputRequest.Currency);
            CommonHelper.CheckNotNull(queryString, "type", inputRequest.Type);
            CommonHelper.CheckNotNull(queryString, "uniqueId", requestTransactionId);
            CommonHelper.CheckNotNull(queryString, "amount", inputRequest.Amount);
            CommonHelper.CheckNotNull(queryString, "letterTitle", inputRequest.LetterTitle);
            CommonHelper.CheckNotNull(queryString, "letterDate", inputRequest.LetterDate);
            CommonHelper.CheckNotNull(queryString, "letterDescription", inputRequest.LetterDescription);
            CommonHelper.CheckNotNull(queryString, "letterFileAddress", inputRequest.LetterFileAddress);
            CommonHelper.CheckNotNull(queryString, "sendSms", inputRequest.SendSms);
            CommonHelper.CheckNotNull(queryString, "blockEndDate", inputRequest.DueDate);
            CommonHelper.CheckNotNull(queryString, "letterOrganization", inputRequest.Organization);
            return queryString;
        }
    }
}
