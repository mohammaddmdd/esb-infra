namespace Mediator.Dgt.Pod.CorePlatform.SettlementWithoutConfirm.Helpers
{
    public static class CommonHelper
    {
        public static void AddOnNotNullOrEmpty(Dictionary<string, string> dictionary, string propertyName, string data)
        {
            if (!string.IsNullOrEmpty(data))
                dictionary.Add(propertyName, data);
        }

    }
}