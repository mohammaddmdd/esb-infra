using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace JsonConfigFileBuilder.Codes
{
    public class FileGenerator
    {
        public string GenerateJsonContent(string newFileContent, string liveFileContent)
        {
            var newData = newFileContent.JsonDeserialize<JObject>();
            var liveData = liveFileContent.JsonDeserialize<JObject>();

            MediatorOptionsCleaner.Clean(newData);
            CopyLiveValues(newData, liveData);

            return newData.ToJson();
        }

        private void CopyLiveValues(JObject newData, JObject liveData)
        {
            foreach (var x in newData)
            {
                var pureKey = Regex.Replace(x.Key, "^#", "");
                var signedKey = $"#{pureKey}";

                if (liveData[x.Key] != null)//live and new has same keys - both with sharp or both without sharp
                {
                    Copy(x.Key, newData, x.Key, liveData);
                }
                else if (liveData[signedKey] != null)// live key has Sharp Sign - new has NOT sharp
                {
                    Copy(x.Key, newData, signedKey, liveData);
                }
                else if (liveData[pureKey] != null)//live data has NOT sharp sign - new data has sign
                {
                    Copy(x.Key, newData, pureKey, liveData);
                }
                else  //live data has not key
                    DefaultValueAppender.AddDefaultValueToNewItems(x.Key, newData);
            }
        }

        private void Copy(string newKey, JToken newConfig, string liveKey, JToken liveConfig)
        {
            if (newConfig[newKey].Type == JTokenType.Object)
                CopyLiveValues((JObject)(newConfig[newKey]), (JObject)(liveConfig[liveKey]));
            else
            {
                if (!JToken.DeepEquals(newConfig[newKey], liveConfig[liveKey]))
                {
                    switch (newConfig[newKey].Type)
                    {
                        case JTokenType.Array:
                            var current = newConfig[newKey] as JArray;
                            var model = liveConfig[liveKey] as JArray;
                            var plus = new JArray(current.Except(model, new JTokenEqualityComparer()));
                            if (plus.HasValues)
                            {
                                var value = plus.ToString().Replace("\"", "");
                                value = Regex.Replace(value, @"\s+", string.Empty);
                                var fields = value.Substring(1, value.Length - 2);
                                fields.Split(',').ToList().ForEach(s => model.Add($"{s}--{DefaultValues.Added}"));
                                newConfig[newKey] = model;
                            };
                            break;
                        default:
                            newConfig[newKey] = liveConfig[liveKey];
                            break;
                    }
                }
                else
                    newConfig[newKey] = liveConfig[liveKey];
            }
        }
    }
}

