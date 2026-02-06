namespace Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Helpers
{
    public class CommonHelper
    {
   
        public static void AddOnNotNullOrWhiteSpace(List<KeyValuePair<string, string>> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrWhiteSpace(data))
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data));
        }

        public static void AddOnNotNull(List<KeyValuePair<string, string>> dictionary, string propertyName, List<string> data)
        {
            if ((data?.Any()).GetValueOrDefault(false))
                dictionary.Add(new KeyValuePair<string, string>(propertyName, string.Join($"&{propertyName}=", data)));
        }

    }
}
