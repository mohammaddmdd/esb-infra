
namespace Mediator.In.Core.ReturnChequeIssuance.Helpers;

internal static class ExtensionMethods
{
    internal static void AddOnNotNullWithStringComparison(this Dictionary<string, string> dictionary, string key, string value, StringComparison comparison)
    {
        var removeItem = dictionary.Keys.FirstOrDefault(k => string.Equals(k, key, comparison));
        if (!string.IsNullOrWhiteSpace(removeItem))
            dictionary.Remove(removeItem);

        dictionary.Add(key, value);
    }
}
