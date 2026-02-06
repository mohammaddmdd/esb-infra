namespace Mediator.Dgt.Pod.CorePlatform.ShaparakIssueDocument.Helpers
{
    public static class CommonHelper
    {
        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, int? data)
        {
            if (data != null)
                dictionary.Add(propertyName, data.ToString());
        }

        public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (data != null)
            {
                if (dictionary.ContainsKey(propertyName))
                    dictionary.Remove(propertyName);
                dictionary.Add(propertyName, data);
            }
        }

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
