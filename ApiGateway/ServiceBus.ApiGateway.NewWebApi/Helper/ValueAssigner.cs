using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Xml;

namespace ServiceBus.ApiGateway.NewWebApi.Helper
{
    public class ValueAssigner
    {
        private readonly ILogger<ValueAssigner> _logger;

        public ValueAssigner(ILogger<ValueAssigner> logger)
        {
            _logger = logger;
        }

        public object GetValueFromJson(string json, List<string> valuePaths)
        {
            JObject jObject = null;
            object result = null;
            foreach (var item in valuePaths)
            {
                try
                {
                    if (jObject == null)
                        jObject = JObject.Parse(json);

                    result = jObject.SelectToken(item.ToLower())?.Value<string>();
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex.Message);
                }

                if (result != null)
                    break;
            }

            return result;
        }

        public object GetValueFromXml(string xml, List<string> valuePaths)
        {

            var namespaceList = new Dictionary<string, string>();
            var xmlTemplate = xml;
            var namespaces = new Regex("(?<=xmlns:)(.*?)(?==)")
               .Matches(xml);

            foreach (Match item in namespaces)
            {
                var match = new Regex($"(?<={item}=\")(.*?)(?=\")")
                    .Match(xmlTemplate);

                if (namespaceList.ContainsKey(item.ToString()))
                {
                    if (namespaceList[item.ToString()] != match.ToString())
                        xml = xml.Replace("xmlns:" + item + "=\"" + match.ToString() + "\"", "");
                    else
                        xmlTemplate = xmlTemplate.Replace("xmlns:" + item + "=\"" + match.ToString() + "\"", "");
                    continue;
                }

                namespaceList.Add(item.ToString(), match.ToString());
            }

            namespaces = new Regex($"(?<=xmlns=\")(.*?)(?=\")")
             .Matches(xml);
            foreach (Match item in namespaces)
                xml = (xml.Replace(item.ToString(), "")).Replace(" xmlns=\"\"", "");

            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xml);
            var nameSpaceManager = new XmlNamespaceManager(xmlDoc.NameTable);

            foreach (var item in namespaceList)
                nameSpaceManager.AddNamespace(item.Key, item.Value);

            object result = null;
            foreach (var item in valuePaths)
            {
                try
                {
                    result = xmlDoc.SelectSingleNode(item.ToLower(), nameSpaceManager)?.InnerText;//"/person/girl"
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex.Message);
                }

                if (result != null)
                    break;
            }
            return result;
        }

        //public object GetValueFromXml(string xml, List<string> valuePaths)
        //{
        //    var xmlDoc = new XmlDocument();
        //    xmlDoc.LoadXml(xml);
        //    var nameSpaceManager = new XmlNamespaceManager(xmlDoc.NameTable);

        //    var namespaces = new Regex("(?<=xmlns:)(.*?)(?==)").Matches(xml);

        //    foreach (Match item in namespaces)
        //    {
        //        Regex regx = new Regex($"(?<={item}=\")(.*?)(?=\")");
        //        var match = regx.Match(xml);
        //        nameSpaceManager.AddNamespace(item.ToString(), match.ToString());
        //    }

        //    object result = null;

        //    foreach (var item in valuePaths)
        //    {
        //        try
        //        {
        //             result = xmlDoc.SelectSingleNode(item.ToLower(), nameSpaceManager)?.InnerText;//"/person/girl"
        //        }
        //        catch (Exception ex)
        //        {
        //            _logger.LogWarning(ex.Message);
        //        }

        //        if (result != null)
        //            break;
        //    }

        //    return result;
        //}

    }
}
