using System;

namespace Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountOrder.Models
{
    public class OutputRequestTest
    {
        public string Iban { get; set; }

        internal static OutputRequestTest Set(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest()
            {
                Iban = inputRequest.ShebaID.Replace("IR", "", StringComparison.OrdinalIgnoreCase)
            };
        }
    }
}
