namespace Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Helpers
{
    public class CommonHelper
    {
        public static void AddOnNotNullOrEmpty(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrWhiteSpace(data))
                dictionary.Add(propertyName, data);
        }
    }
}
