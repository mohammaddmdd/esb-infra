
namespace Mediator.Dgt.PodNotinou.InquiryEventsFire.Helpers;

public class CommonHelper
{
    public static void AddOnNotNullOrEmpty(Dictionary<string, string> dictionary, string data, string propertyName)
    {
        if (!string.IsNullOrEmpty(data))
            dictionary.Add(propertyName, data);
    }

    public static void AddOnNotNullOrEmpty(Dictionary<string, string> dictionary, long? data, string propertyName)
    {
        if (data != null)
            dictionary.Add(propertyName, data.ToString());
    }
}
