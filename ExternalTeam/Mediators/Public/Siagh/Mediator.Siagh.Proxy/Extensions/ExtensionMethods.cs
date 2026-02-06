
namespace Mediator.Siagh.Proxy.Extensions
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

        public static string ToSoap(this string response)
        {
            return $"<SignedOutput>{response}</SignedOutput>";
        }
    }
}
