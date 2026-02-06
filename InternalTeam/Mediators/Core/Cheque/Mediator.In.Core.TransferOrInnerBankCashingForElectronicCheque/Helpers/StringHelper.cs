namespace Mediator.In.Core.TransferOrInnerBankCashingForElectronicCheque.Helpers
{
    public static class StringHelper
    {
        public static bool IsNumeric(this string value)
        {
            return int.TryParse(value, out _);
        }
    }
}
