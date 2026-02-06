using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Helpers;
using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Shared;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models
{
    internal class OutputRequest
    {
        public static Dictionary<string, string> CreateRequest(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>();
            CommonHelper.CheckNotNull(queryString, ConstVariables.QueryStringCardNumber, inputRequest.CardNumber);
            CommonHelper.CheckNotNull(queryString, ConstVariables.QueryStringCellPhoneNumber, inputRequest.CellPhoneNumber);
            CommonHelper.CheckNotNull(queryString, ConstVariables.QueryStringDepositNumber, inputRequest.DepositNumber);
            CommonHelper.CheckNotNull(queryString, ConstVariables.QueryStringNationalCode, inputRequest.PersonCode);
            CommonHelper.CheckNotNull(queryString, ConstVariables.QueryStringSheba, inputRequest.Iban);
            CommonHelper.CheckNotNull(queryString, ConstVariables.QueryStringUserId, inputRequest.UserId);
            return queryString;
        }
    }
}