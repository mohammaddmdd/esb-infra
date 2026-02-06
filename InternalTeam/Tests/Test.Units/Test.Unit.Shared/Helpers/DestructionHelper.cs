using Test.Unit.Shared.Models;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Xml;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using System.IO;
using System.Xml.Linq;

namespace Test.Unit.Shared.Helpers
{
    public static class DestructionHelper
    {
        /// <summary>
        /// This method destructs valid model via destruction settings you have been prepared
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="model">ValidModel</param>
        /// <param name="destructionSettings">ListOfDestructingActionsOnPoperties</param>
        /// <returns>DestructedJson</returns>
        public static string DestructObject<T>(T model, List<DestructionSetting> destructionSettings)
        {
            try
            {
                var serializedObject = JsonConvert.SerializeObject(model);
                var jObject = serializedObject.ToSafeJObject(false);

                foreach (var destructionSetting in destructionSettings)
                {
                    if (destructionSetting.Destruction != null)
                    {
                        var newValue = destructionSetting.Destruction(jObject[destructionSetting.PropertyName]);
                        var splittedProperties = destructionSetting.PropertyName.Split('.').ToList();

                        if (splittedProperties.Count > 1)
                        {
                            var parent = jObject.SelectToken(ExtractParent(splittedProperties));
                            var child = splittedProperties.Last();
                            parent[child] = newValue is System.Collections.IList ? JArray.FromObject(newValue) : newValue;
                        }
                        else
                        {
                            jObject[destructionSetting.PropertyName] = newValue is System.Collections.IList ? JArray.FromObject(newValue) : newValue;
                        }
                    }
                    else
                    {
                        var prop = jObject.SelectToken(destructionSetting.PropertyName);
                        prop?.Parent?.Remove();
                    }
                }
                return jObject.ToString();
            }
            catch (Exception ex)
            {
                throw new MediatorException(ex.Message, 0);
            }
        }

        /// <summary>
        /// This method destructs valid Json via destruction settings you have been prepared
        /// </summary>
        /// <param name="jsonModel">ValidJson</param>
        /// <param name="settings">ListOfDestructingActionsOnPoperties</param>
        /// <returns>DestructedJson</returns>
        public static string DestructJson(string jsonModel, List<DestructionSetting> settings)
        {
            try
            {
                var separator = $"_{Guid.NewGuid()}_";
                //jsonModel = jsonModel.Replace(".", separator);
                return DestructJsonAndReplaceSeparator(jsonModel, settings, separator).Replace(separator, ".");
            }
            catch (Exception ex)
            {
                throw new MediatorException(ex.Message, 0);
            }
        }

        /// <summary>
        /// This method destructs valid Xml via destruction settings you have been prepared
        /// </summary>
        /// <param name="xmlModel">ValidXml</param>
        /// <param name="settings">ListOfDestructingActionsOnPoperties</param>
        /// <returns>DestructedXml</returns>
        public static string DestructXml(string xmlModel, List<DestructionSetting> settings)
        {
            try
            {
                var separator = $"_{Guid.NewGuid()}_";
                var colonSeparator = Guid.NewGuid().ToString();

                var document = new XmlDocument();
                var reg = Regex.Replace(xmlModel, @"\.(?=[^<>]*>)", separator);
                reg = Regex.Replace(reg, @":(?=[^<>]*>)", colonSeparator);
                document.LoadXml(reg);

                var documentSerialize = JsonConvert.SerializeXmlNode(document);
                var destructObject = DestructJsonAndReplaceSeparator(documentSerialize, settings, separator, colonSeparator);
                var deserializeNode = JsonConvert.DeserializeXNode(destructObject).ToString();
                return deserializeNode.Replace(separator, ".").Replace(colonSeparator, ":");
            }
            catch (Exception ex)
            {
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region Siagh

        public static string DestructSiaghXml(string xmlModel, List<DestructionSetting> settings)
        {
            try
            {
                using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xmlModel));
                var inputElements = XElement.Load(stream);
                return DestructJsonAndReplaceSeparator(inputElements.Value, settings);
            }
            catch (Exception ex)
            {
                throw new MediatorException(ex.Message, 0);
            }
        }

        #endregion

        #region PrivateMethods

        private static string DestructJsonAndReplaceSeparator(string documentSerialize, List<DestructionSetting> settings, string separator = null, string colonSeparator = null)
        {
            var documentSerializeObject = JObject.Parse(documentSerialize);

            foreach (var setting in settings)
            {

                var propertyNameCharCount = setting.PropertyName.Where(x => x == '<').Count();

                for (int i = 0; i < propertyNameCharCount; i++)
                {
                    if (setting.PropertyName.Contains('<'))
                        setting.PropertyName = ConfigurationPropertyName(setting.PropertyName, separator, colonSeparator);
                }


                if (setting.Destruction != null)
                {
                    var destructDocument = setting.Destruction(documentSerializeObject[setting.PropertyName]);
                    var splittedPropertyName = setting.PropertyName.Split('.').ToList();

                    if (splittedPropertyName.Count > 1)
                    {
                        var parent = documentSerializeObject.SelectToken(ExtractParent(splittedPropertyName));
                        var child = splittedPropertyName.Last();
                        parent[child] = destructDocument;
                    }
                    else
                    {
                        documentSerializeObject[setting.PropertyName] = destructDocument;
                    }
                }
                else
                {
                    var propertyNameToken = documentSerializeObject.SelectToken(setting.PropertyName);
                    propertyNameToken.Parent.Remove();
                }
            }
            return documentSerializeObject.ToString();
        }

        private static string ConfigurationPropertyName(string propertyName, string separator, string colonSeparator)
        {
            var startIndex = propertyName.IndexOf('<');
            var endIndex = propertyName.IndexOf('>');
            var outputstring = propertyName.Substring(startIndex + 1, endIndex - startIndex - 1);
            var newOutPutString = outputstring.Replace(".", separator);
            newOutPutString = colonSeparator != null ? newOutPutString.Replace(":", colonSeparator) : newOutPutString;
            propertyName = propertyName.Remove(startIndex, outputstring.Length + 2);
            return propertyName.Insert(startIndex, newOutPutString);

        }

        private static string ExtractParent(List<string> splittedChild)
        {
            var cloned = new string[splittedChild.Count];
            var cloneList = new List<string>();

            if (splittedChild.Count > 1)
            {
                splittedChild.CopyTo(cloned);
                cloneList = cloned.ToList();
                cloneList.RemoveAt(cloneList.Count - 1);
            }

            return string.Join(".", cloneList);
        }

        private static JObject ToSafeJObject(this string serialData, bool toLowerKeys = true, Dictionary<string, string> dictionary = null)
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
                throw;
            }
        }

        private static void PropertiesToLowerMapping(this JObject jsonObject, Dictionary<string, string> dictionary)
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

        private static void PropertiesSafeToLower(this JObject jsonObject)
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

        private static void PropertiesSafeToLowerByMapping(this JObject jsonObject, Dictionary<string, string> dictionary)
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

        #endregion
    }
}
