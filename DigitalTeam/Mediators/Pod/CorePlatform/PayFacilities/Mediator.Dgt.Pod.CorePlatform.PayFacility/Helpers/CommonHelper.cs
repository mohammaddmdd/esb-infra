namespace Mediator.Dgt.Pod.CorePlatform.PayFacility.Helpers
{
    public static class CommonHelper
    {
        public static void AddOnNotNullWithStringComparison(Dictionary<string, string> dictionary, string key, string value, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            if (value != null)
            {
                var removeItem = dictionary.Keys.FirstOrDefault(k => string.Equals(k, key, comparison));
                if (!string.IsNullOrWhiteSpace(removeItem))
                    dictionary.Remove(removeItem);
                dictionary.Add(key, value);
            }
        }
    }
}