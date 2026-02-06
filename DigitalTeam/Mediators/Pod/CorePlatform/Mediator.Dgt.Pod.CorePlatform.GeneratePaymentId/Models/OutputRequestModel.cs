using System.Collections.Generic;
using Mediator.Dgt.Pod.CorePlatform.GeneratePaymentId.Helpers;

namespace Mediator.Dgt.Pod.CorePlatform.GeneratePaymentId.Models
{
    internal class OutputRequest
    {
        internal static Dictionary<string, string> Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>()
            {
                { "type" , inputRequest.Type},
            };

            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "identifier", inputRequest.Identifier);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "sheba", inputRequest.Iban);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "depositNumber", inputRequest.DepositNumber);
            CommonHelper.AddOnNotNullOrWhiteSpace(queryString, "depositAccountNumber", inputRequest.DepositAccountNumber);

            return queryString;
        }
    }
}