using Mediator.Dgt.PodDgt.GetCustomerAccounts.Helpers;
using Mediator.Dgt.PodDgt.GetCustomerAccounts.Models.InputRequests;
using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.GetCustomerAccounts.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>();

            CommonHelper.AddOnNotNullOrEmpty(queryString, "pasargadId", inputRequest.CustomerNumber);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "depositNumber", inputRequest.DepositNumber);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "creatorId", inputRequest.CreatorId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "nationalCode", inputRequest.NationalCode);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "userId", inputRequest.UserId);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "accountTypeCode", inputRequest.AccountTypeCode);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "accountState", inputRequest.AccountState);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "offset", inputRequest.Offset);
            CommonHelper.AddOnNotNullOrEmpty(queryString, "size", inputRequest.Size);

            return queryString;
        }
    }
}
