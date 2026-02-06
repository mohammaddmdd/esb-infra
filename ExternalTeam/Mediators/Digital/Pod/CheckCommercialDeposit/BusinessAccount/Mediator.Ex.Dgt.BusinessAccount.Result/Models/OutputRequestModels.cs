using System;

namespace Mediator.Ex.Dgt.BusinessAccount.Result.Models
{
    public class OutputRequest
    {
        public string Iban { get; set; }

        public static OutputRequest Set(string iban)
        {
            if (string.IsNullOrEmpty(iban)) return null;

            return new OutputRequest
            {
                Iban = iban.Replace("IR","",StringComparison.OrdinalIgnoreCase)
            };
        }
    }
}
