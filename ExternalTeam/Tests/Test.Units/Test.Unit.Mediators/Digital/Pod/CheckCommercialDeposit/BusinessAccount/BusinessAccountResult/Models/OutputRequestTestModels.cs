using System;

namespace Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountResult.Models
{
    public class OutputRequestTest
    {
        public string Iban { get; set; }

        public static OutputRequestTest Set(string iban)
        {
            if (string.IsNullOrEmpty(iban)) return null;

            return new OutputRequestTest
            {
                Iban = iban.Replace("IR", "", StringComparison.OrdinalIgnoreCase)
            };
        }
    }
}
