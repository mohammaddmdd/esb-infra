

namespace Mediator.Dgt.Pod.PodSpace.CreateFolder.Helpers;

public class CommonHelper
{
    public static void AddOnNotNullOrEmpty(List<KeyValuePair<string, string>> keyValuePairs, string propertyName, string data)
    {
        if (!string.IsNullOrEmpty(data))
            keyValuePairs.Add(new KeyValuePair<string, string>(propertyName, data));
    }

    public static void AddOnNotNull(List<KeyValuePair<string, string>> keyValuePairs, string propertyName, bool? data)
    {
        if (data != null)
            keyValuePairs.Add(new KeyValuePair<string, string>(propertyName, data.ToString()));
    }

}
