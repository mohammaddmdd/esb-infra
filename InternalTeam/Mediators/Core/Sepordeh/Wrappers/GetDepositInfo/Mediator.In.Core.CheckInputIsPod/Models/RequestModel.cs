namespace Mediator.In.Core.CheckInputIsPod.Models
{
    public interface IRequestBody { }
    public class RequestModel: IRequestBody
    {
        public string Iban { get; set; }
        public string IbanNumber { get; set; }
        public string DepositNumber { get; set; }

        internal bool HasOnlyOneValidProp()
        {
            int errorCountOnParam = 0;

            CheckPropHasValue(DepositNumber, ref errorCountOnParam);
            CheckPropHasValue(Iban, ref errorCountOnParam);

            return errorCountOnParam > 1;
        }

        internal void CleanIban()
        {
            if (string.IsNullOrWhiteSpace(Iban) && !string.IsNullOrWhiteSpace(IbanNumber))
            {
                Iban = IbanNumber;
            }
        }

        public static void CheckPropHasValue(string input, ref int errorCount)
        {
            if (!string.IsNullOrWhiteSpace(input))
                errorCount++;
        }
    }
}
