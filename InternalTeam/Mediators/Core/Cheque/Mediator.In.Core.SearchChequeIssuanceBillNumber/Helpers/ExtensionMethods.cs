namespace Mediator.In.Core.SearchChequeIssuanceBillNumber.Helpers
{
    public static class ExtensionMethods
    {
        public static bool? ToNullableBool(this string obj)
        {
            bool? result;
            result = bool.TryParse(obj, out bool res) ? (bool?)res : null;
            return result;
        }
    }
}