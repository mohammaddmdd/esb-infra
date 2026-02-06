using Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Helper;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCustomerAccount.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>();
            CommonHelper.CheckNotNull(queryString, "blockLetterNumber", inputRequest.BlockLetterNumber);
            CommonHelper.CheckNotNull(queryString, "sheba", inputRequest.Iban);
            CommonHelper.CheckNotNull(queryString, "blockId", inputRequest.BlockId);
            CommonHelper.CheckNotNull(queryString, "letterOrganization", inputRequest.Organization);

            return queryString;
        }
    }
}
