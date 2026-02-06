namespace Mediator.Dgt.Pod.CorePlatform.UnBlockCredit.Helpers
{
    public class CommonHelper
    {
     
        public static void AddOnNotNullOrWhiteSpace(List<KeyValuePair<string, string>> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrWhiteSpace(data))
                dictionary.Add(new KeyValuePair<string, string>(propertyName, data));
        }

    }
}
