using Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.UnblockCustomerAccount.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> CreateRequest(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "letterNumber" , inputRequest.LetterNumber},
                { "letterCause" , inputRequest.LetterCause},
            };
            CommonHelper.CheckNotNull(queryString, "sheba", inputRequest.Iban);
            CommonHelper.CheckNotNull(queryString, "letterTitle", inputRequest.LetterTitle);
            CommonHelper.CheckNotNull(queryString, "letterDate", inputRequest.LetterDate);
            CommonHelper.CheckNotNull(queryString, "letterDescription", inputRequest.LetterDescription);
            CommonHelper.CheckNotNull(queryString, "letterFileAddress", inputRequest.LetterFileAddress);
            CommonHelper.CheckNotNull(queryString, "blockLetterOrganization", inputRequest.Organization);
            CommonHelper.CheckNotNull(queryString, "blockId", inputRequest.BlockId);
            CommonHelper.CheckNotNull(queryString, "blockLetterNumber", inputRequest.BlockLetterNumber);
            CommonHelper.CheckNotNull(queryString, "letterOrganization", inputRequest.UnblockOrganization);
            return queryString;
        }
    }
}
