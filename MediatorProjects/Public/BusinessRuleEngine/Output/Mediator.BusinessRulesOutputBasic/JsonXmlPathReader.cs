using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.BusinessRulesOutputBasic
{
    public static class JsonXmlPathReader
    {
        private static  ILogger _logger;
        static JsonXmlPathReader()
        {

        }
        public static (bool IsSuccess, Dictionary<string, List<object>> Result) GetValueByPathSelectorFromJson(string serialData, List<string> pathKeyList, bool fromXml = false)
        {
            if (string.IsNullOrEmpty(serialData) || pathKeyList == null || !pathKeyList.Any())
            {
                _logger.LogWarning("serialDataOrPathSelector Empty");
                return (false, null);
            }

            JContainer json;
            var isArrayInput = false;
            serialData = serialData?.Trim();
            if (serialData.StartsWith("["))
            {
                json = serialData.ToSafeJArray();
                isArrayInput = true;
            }
            else
            {
                json = serialData.ToSafeJObject();

                if (fromXml && json != null && json.Children().Count() == 1)
                {
                    if (json.First?.First is JArray castModel)
                    {
                        json = castModel;
                        isArrayInput = true;
                    }
                }
            }

            if (json == null)
            {
                _logger.LogWarning("Body Bad Json Format");
                return (false, null);
            }

            var resultDic = new Dictionary<string, List<object>>();
            try
            {
                foreach (var path in pathKeyList)
                {
                    var key = $"{(isArrayInput ? "[*]." : "")}{path}";
                    if (isArrayInput || path.Contains("*"))
                    {
                        var values = json.SelectTokens(key)?.ToList();

                        if (values == null || !values.Any())
                        {
                            _logger.LogWarning($"selector: {path} NotFoundValue");
                            continue;
                        }
                        resultDic.Add(path, values.Select(JToken.FromObject).Cast<object>().ToList());
                    }
                    else
                    {
                        var value = json.SelectToken(key);
                        if (value == null)
                        {
                            _logger.LogWarning($"selector: {path} NotFoundValue");
                            continue;
                        }

                        resultDic.Add(path,
                            value.Type == JTokenType.Array
                                ? new List<object>(JToken.FromObject(value))
                                : new List<object> { JToken.FromObject(value) });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.Message} Bad Key Format");
                return (false, null);
            }

            return (true, resultDic);
        }

        public static (bool IsSuccess, string Result) GetNewJsonByPathSelectorFromJson(string serialData, List<string> pathKeyList, bool isBlackList, ILogger logger, bool fromXml = false)
        {
            _logger = logger; 
            if (string.IsNullOrEmpty(serialData) || pathKeyList == null || !pathKeyList.Any())
            {
                _logger.LogWarning("serialDataOrPathSelector Empty");
                return (false, null);
            }

            JContainer json;
            JContainer result;
            var dictionary = new Dictionary<string, string>();
            var isArrayInput = false;
            serialData = serialData?.Trim();
            if (serialData.StartsWith("["))
            {
                json = serialData.ToSafeJArray(true, dictionary);
                isArrayInput = true;
            }
            else
            {
                json = serialData.ToSafeJObject(true, dictionary);

                if (fromXml && json != null && json.Children().Count() == 1)
                {
                    if (json.First?.First is JArray castModel)
                    {
                        json = castModel;
                        isArrayInput = true;
                    }
                }
            }

            if (json == null)
            {
                _logger.LogWarning("Body Bad Json Format");
                return (false, null);
            }

            if (!isBlackList)
            {
                JContainer temp = isArrayInput ? JObject.FromObject(json.First()) : json;

                pathKeyList = temp.Descendants().Where(w => w.Type == JTokenType.Property)
                    .Select(s => Regex.Replace(s.Path, @"(?<=\[)(.*?)(?=\])", "*"))
                    .Distinct()
                    .Except(pathKeyList)
                    .ToList();

                //var deleteList = pathKeyList.Where(key => pathKeyList.Any(a => a.Contains($"{key}["))).ToList();
                //pathKeyList = pathKeyList.Except(deleteList).ToList();
            }

            try
            {
                pathKeyList = pathKeyList.OrderByDescending(o => Regex.Matches(o, ".").Count).ToList();
                foreach (var path in pathKeyList)
                {
                    var key = $"{(isArrayInput ? "[*]." : "")}{path}";
                    if (isArrayInput || path.Contains("*"))
                    {
                        var values = json.SelectTokens(key)?.ToList();

                        if (values == null || !values.Any())
                        {
                            _logger.LogWarning($"selector: {path} NotFoundValue");
                            continue;
                        }

                        foreach (var value in values)
                            value.Parent.Remove();
                    }
                    else
                    {
                        var value = json.SelectToken(key);
                        if (value == null)
                        {
                            _logger.LogWarning($"selector: {path} NotFoundValue");
                            continue;
                        }

                        value.Parent.Remove();
                    }
                }

                if (isArrayInput)
                {
                    var newArray = new JArray();

                    foreach (var item in json)
                    {
                        var temp = (JObject)item;
                        temp.PropertiesToLowerMapping(dictionary);
                        newArray.Add(temp);
                    }
                    result = JArray.FromObject(newArray);
                }
                else
                {
                    var temp = JObject.FromObject(json);
                    temp.PropertiesToLowerMapping(dictionary);
                    result = temp;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.Message} Bad Key Format");
                return (false, null);
            }

            return (true, result.ToString(Formatting.None));
        }
        public static Dictionary<string, object> GetValueByListSelectorFromJson(string serialData, List<string> pathKeyList, bool fromXml = false)
        {
            if (string.IsNullOrEmpty(serialData) || pathKeyList == null || !pathKeyList.Any())
            {
                _logger.LogWarning("serialDataByListSelector Empty");
                return null;
            }

            JContainer json;
            var isArrayInput = false;
            serialData = serialData?.Trim();
            if (serialData.StartsWith("["))
            {
                json = serialData.ToSafeJArray();
                isArrayInput = true;
            }
            else
            {
                json = serialData.ToSafeJObject();

                if (fromXml && json != null && json.Children().Count() == 1)
                {
                    if (json.First?.First is JArray castModel)
                    {
                        json = castModel;
                        isArrayInput = true;
                    }
                }
            }

            if (json == null)
            {
                _logger.LogWarning("Body Bad Json Format");
                return null;
            }

            var resultDic = new Dictionary<string, object>();
            try
            {
                foreach (var path in pathKeyList)
                {
                    var key = $"{(isArrayInput ? "[*]." : "")}{path}";
                    if (isArrayInput || path.Contains("*"))
                    {
                        var values = json.SelectTokens(key);

                        if (values == null || !values.Any())
                        {
                            _logger.LogWarning($"selector: {path} NotFoundValue");
                            continue;
                        }
                        resultDic.Add(path, values.Select(JToken.FromObject).Cast<object>());
                    }
                    else
                    {
                        var value = json.SelectToken(key);
                        if (value == null)
                        {
                            _logger.LogWarning($"selector: {path} NotFoundValue");
                            continue;
                        }
                        resultDic.Add(path, value);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.Message} Bad Key Format");
                return null;
            }

            if (!resultDic.Any())
            {
                throw ServiceBusServerException.ErrorInMappingInputs();
            }

            return resultDic;
        }

        public static void PropertiesToLowerMapping(this JObject jsonObject, Dictionary<string, string> dictionary)
        {
            var properties = jsonObject.Properties().ToList();
            foreach (var property in properties)
            {
                switch (property.Value.Type)
                {
                    case JTokenType.Object:
                        PropertiesToLowerMapping((JObject)property.Value, dictionary);
                        break;
                    case JTokenType.Array:
                        {
                            var arr = JArray.Parse(property.Value.ToString());
                            foreach (var pr in arr)
                            {
                                if (pr is JObject jObject)
                                    PropertiesToLowerMapping(jObject, dictionary);
                            }

                            property.Value = arr;
                            break;
                        }
                }
                if (dictionary.TryGetValue(property.Name, out var key))
                    property.Replace(new JProperty(key, property.Value));
            }
        }

        public static void PropertiesSafeToLower(this JObject jsonObject)
        {
            var properties = jsonObject.Properties().ToList();
            foreach (var property in properties)
            {
                switch (property.Value.Type)
                {
                    case JTokenType.Object:
                        PropertiesSafeToLower((JObject)property.Value);
                        break;
                    case JTokenType.Array:
                        {
                            var arr = JArray.Parse(property.Value.ToString());
                            foreach (var pr in arr)
                            {
                                if (pr is JObject jObject)
                                    PropertiesSafeToLower(jObject);
                            }

                            property.Value = arr;
                            break;
                        }
                }
                property.Replace(new JProperty(property.Name.ToLower(), property.Value));
            }
        }

        public static void PropertiesSafeToLowerByMapping(this JObject jsonObject, Dictionary<string, string> dictionary)
        {
            var properties = jsonObject.Properties().ToList();
            foreach (var property in properties)
            {
                switch (property.Value.Type)
                {
                    case JTokenType.Object:
                        PropertiesSafeToLowerByMapping((JObject)property.Value, dictionary);
                        break;
                    case JTokenType.Array:
                        {
                            var arr = JArray.Parse(property.Value.ToString());
                            foreach (var pr in arr)
                            {
                                if (pr is JObject jObject)
                                    PropertiesSafeToLowerByMapping(jObject, dictionary);
                            }

                            property.Value = arr;
                            break;
                        }
                }

                var propName = property.Name.ToLower();
                property.Replace(new JProperty(propName, property.Value));
                if (!dictionary.ContainsKey(propName))
                    dictionary.Add(propName, property.Name);
            }
        }

        public static JObject ToSafeJObject(this string serialData, bool toLowerKeys = true, Dictionary<string, string> dictionary = null)
        {
            try
            {
                var o = JObject.Parse(serialData);
                if (toLowerKeys && dictionary == null)
                    o.PropertiesSafeToLower();
                else if (toLowerKeys)
                    o.PropertiesSafeToLowerByMapping(dictionary);
                return o;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.Message} ToSafeJObject");
                return null;
            }
        }

        public static JArray ToSafeJArray(this string serialData, bool toLowerKeys = true, Dictionary<string, string> dictionary = null)
        {
            try
            {
                var arr = JArray.Parse(serialData);

                if (!toLowerKeys) return arr;

                if (dictionary == null)
                    foreach (var obj in arr)
                        ((JObject)obj).PropertiesSafeToLower();
                else
                    foreach (var obj in arr)
                        ((JObject)obj).PropertiesSafeToLowerByMapping(dictionary);


                return arr;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.Message} ToSafeJArray");
                return null;
            }
        }

        public static XElement RemoveXmlNamespacesToLower(this XElement xElement)
        {
            if (xElement.HasElements)
                return new XElement(xElement.Name.LocalName.ToLower(), xElement.Elements().Select(RemoveXmlNamespacesToLower));

            var element = new XElement(xElement.Name.LocalName.ToLower())
            {
                Value = xElement.Value
            };

            return element;
        }

        public static XDocument ToXDocumentRemoveRoot(this XElement xElement)
        {
            try
            {
                var x = XDocument.Load(xElement.CreateReader());
                XElement firstChild = x.Root.Elements().First();
                XDocument output = new XDocument(firstChild);



                return new XDocument(output);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        public static string XmlStringToJsonString(this string xml)
        {
            try
            {
                var x = XElement.Parse(xml).RemoveXmlNamespacesToLower();
                return JsonConvert.SerializeXNode(x, Formatting.None, true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ex.Message} XmlToJson");
                return null;
            }
        }

    }
}
