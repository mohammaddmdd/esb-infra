
namespace Mediator.Dgt.Pod.SSO.GetListKeys.Helpers;

public class CommonHelper
{
    public static void AddOnNotNullOrEmpty(Dictionary<string, string> dictionary, string propertyName, string data)
    {
        if (!string.IsNullOrEmpty(data))
            dictionary.Add(propertyName, data);
    }
}