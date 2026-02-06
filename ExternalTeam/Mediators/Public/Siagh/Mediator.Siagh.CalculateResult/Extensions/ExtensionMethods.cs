namespace Mediator.Siagh.CalculateResult.Extensions
{
    public static class ExtensionMethods
    {
        public static string ToSoap(this string response)
        {
            return $"<SignedOutput>{response}</SignedOutput>";
        }

        public static bool IsXml(this string input)
        {
            return !string.IsNullOrEmpty(input) && input.Trim().StartsWith('<');
        }
    }
}
