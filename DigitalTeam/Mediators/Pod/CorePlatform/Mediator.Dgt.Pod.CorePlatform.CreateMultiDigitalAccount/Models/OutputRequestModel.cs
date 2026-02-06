using Mediator.Dgt.Pod.CorePlatform.CreateMultiDigitalAccount.Helpers;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.CreateMultiDigitalAccount.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var dictionary = new Dictionary<string, string>()
            {
                { "accountTypeCode" , inputRequest.AccountTypeCode }
            };

            CommonHelper.AddOnNotNullOrEmpty(dictionary, "userId", inputRequest.UserId);
            CommonHelper.AddOnNotNullOrEmpty(dictionary, "nationalCode", inputRequest.NationalCode);
            CommonHelper.AddOnNotNullOrEmpty(dictionary, "pasargadCustomerNumber", inputRequest.PasargadCustomerNumber);
            CommonHelper.AddOnNotNull(dictionary, "amount", inputRequest.Amount);
            CommonHelper.AddOnNotNullOrEmpty(dictionary, "currencyCode", inputRequest.CurrencyCode);
            CommonHelper.AddOnNotNullOrEmpty(dictionary, "srcTransferDepositNumber", inputRequest.SrcTransferDepositNumber);

            return dictionary;
        }
    }
}