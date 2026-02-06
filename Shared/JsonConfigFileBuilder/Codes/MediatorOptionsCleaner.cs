using Newtonsoft.Json.Linq;

namespace JsonConfigFileBuilder.Codes
{
    internal class MediatorOptionsCleaner
    {
        public static void Clean(JObject newData)
        {
            if (newData["RequestManagerOptions"]?["MediatorOptions"] != null)
                Clear((JObject)newData["RequestManagerOptions"]["MediatorOptions"]);
        }

        private static void Clear(JObject mediatorData)
        {
            foreach (var item in mediatorData)
            {
                switch (item.Value.Type)
                {
                    case JTokenType.Object:
                        Clear((JObject)(mediatorData[item.Key]));
                        break;
                    case JTokenType.Array:
                        mediatorData[item.Key] = new JArray();
                        break;
                    default:
                        mediatorData[item.Key] = DefaultValues.Added;
                        break;
                }
            }
        }
    }
}