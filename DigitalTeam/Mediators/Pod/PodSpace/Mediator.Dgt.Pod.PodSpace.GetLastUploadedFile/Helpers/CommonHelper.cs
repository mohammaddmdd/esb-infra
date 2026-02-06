using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Shared;

namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Helpers;

public class CommonHelper
{
    public static void AddOnNotNullOrEmpty(Dictionary<string, string> dictionary, string propertyName, string data)
    {
        if (!string.IsNullOrEmpty(data))
            dictionary.Add(propertyName, data);
    }

    public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, bool? data)
    {
        if (data != null)
            dictionary.Add(propertyName, data.ToString());
    }


    public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, int? data)
    {
        if (data != null)
            dictionary.Add(propertyName, data.ToString());
    }

    public static void AddOnNotNull(Dictionary<string, string> dictionary, string propertyName, List<string> data)
    {
        if ((data?.Any()).GetValueOrDefault(false))
            dictionary.Add(propertyName, string.Join($"&{propertyName}=", data));
    }

}
