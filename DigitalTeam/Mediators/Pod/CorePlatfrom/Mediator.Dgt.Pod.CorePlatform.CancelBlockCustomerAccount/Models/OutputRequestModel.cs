using Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Helpers;
using System.Collections.Generic;
namespace Mediator.Dgt.Pod.CorePlatform.CancelBlockCustomerAccount.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>();
            CommonHelper.CheckNotNull(queryString, "letterNumber", inputRequest.LetterNumber);
            CommonHelper.CheckNotNull(queryString, "sheba", inputRequest.Iban);
            CommonHelper.CheckNotNull(queryString, "blockId", inputRequest.BlockId);
            CommonHelper.CheckNotNull(queryString, "letterOrganization", inputRequest.LetterOrganization);

            return queryString;
        }
    }
}