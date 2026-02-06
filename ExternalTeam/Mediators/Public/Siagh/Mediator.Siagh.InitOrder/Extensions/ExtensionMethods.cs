namespace Mediator.Siagh.InitOrder.Extensions
{
    public static class ExtensionMethods
    {
        public static bool IsXml(this string input)
        {
            return !string.IsNullOrEmpty(input) && input.Trim().StartsWith('<');
        }

        public static bool IsPodIban(this string iban, string podIbanPattern)
        {
            return iban.Substring(2, 8) == podIbanPattern;
        }
    }
}
