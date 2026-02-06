using System.Collections.Generic;
using System.Linq;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment.NCU.Version;

public class KeyValueItem
{
    public string Key { get; set; }
    public string Value { get; set; }
}

public static class KeyValueItemExtentions
{
    public static List<KeyValueItem> ToKeyValueItems(this Dictionary<string, object> dic)
    {
        return new List<KeyValueItem>(dic.Select(m => new KeyValueItem { Key = m.Key, Value = m.Value.ToString() })).ToList();
    }

    public static Dictionary<string, object> ToDictionary(this List<KeyValueItem> items)
    {
        return items.ToDictionary(k => k.Key, v => (object)v.Value);
    }
}
