using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace JsonConfigFileBuilder.Codes
{
    internal class DefaultValueAppender
    {
        public static void AddDefaultValueToNewItems(string key, JToken newData)
        {
            switch (newData[key].Type)
            {
                case JTokenType.Object:
                    ExtractAndAddDefault((JObject)(newData[key]));
                    break;
                case JTokenType.Array:
                    var value = newData[key].ToString().Replace("\\", "");
                    value = Regex.Replace(value, @"\s+", string.Empty);

                    newData[key] = JToken.Parse(value) /*$"{value}-{DefaultValues.Added}"*/;
                    break;
                default:
                    if (newData[key].ToString() != DefaultValues.Added)
                        newData[key] += $"-{DefaultValues.Added}";
                    break;
            }
        }

        private static void ExtractAndAddDefault(JObject newData)
        {
            foreach (var item in newData)
                AddDefaultValueToNewItems(item.Key, newData);
        }
    }
}