using System;

namespace Mediator.Ex.Dgt.BusinessAccount.Order.Models
{
    public class OutputRequest
    {
        public string Iban { get; set; }

        internal static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest()
            {
                Iban = inputRequest.ShebaID.Replace("IR","",StringComparison.OrdinalIgnoreCase)
            };
        }
    }
}
