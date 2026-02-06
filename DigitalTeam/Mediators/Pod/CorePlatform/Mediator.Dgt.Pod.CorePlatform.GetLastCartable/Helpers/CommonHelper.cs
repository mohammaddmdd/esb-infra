namespace Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Helpers;

public class CommonHelper
{
 
    public static void AddOnNotNullOrWhiteSpace(Dictionary<string, string> dictionary, string propertyName, string data)
    {
        if (!string.IsNullOrWhiteSpace(data))
            dictionary.Add(propertyName, data);
    }

}
