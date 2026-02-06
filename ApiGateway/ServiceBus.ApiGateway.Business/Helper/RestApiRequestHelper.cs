using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Serialization.Json;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Business.Helper
{
    public class RestApiRequestHelper : IRedirectRequestHelper
    {
        public byte[] GetEndPointRequestBody(byte[] requestBodyBytes, List<SoapModuleApiReplaceItemModel> soapModuleApiReplaceItems, string soapTargetNamespace, string methodName)
        {
            var requestBody = requestBodyBytes.ConvertToString();
            string postValues = string.Empty;

            if (string.IsNullOrEmpty(requestBody))
            {
                requestBody = "\"\"";
            }

            var xml = XDocument.Load(JsonReaderWriterFactory.CreateJsonReader(
               requestBody.ConvertToBytes(), new XmlDictionaryReaderQuotas()));

            soapModuleApiReplaceItems.ForEach(replaceItem =>
            {
                List<XElement> elements = xml.Root.XPathSelectElements("./" + replaceItem.ItemRoute).ToList();
                elements.ForEach(element =>
                {
                    element.Name = replaceItem.ReplaceName;
                });
            });

            foreach (var node in xml.Root.Nodes())
            {
                postValues += node;
            }

            string endPointRequestBody = $@"<?xml version=""1.0"" encoding=""utf-8""?>
                                    <soap:Envelope xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance""
                                    xmlns:xsd=""http://www.w3.org/2001/XMLSchema""
                                    xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"">
                                    <soap:Body>
                                    <{methodName.TrimStart('/')} xmlns=""{soapTargetNamespace}"">
                                        {postValues}
                                    </{methodName.TrimStart('/')}>
                                    </soap:Body>
                                </soap:Envelope>";

            return endPointRequestBody.ConvertToBytes();
        }

        public MediaTypeHeaderValue GetEndPointRequestContentType(string requestContentType)
        {
            MediaTypeHeaderValue mediaTypeHeaderValue = new MediaTypeHeaderValue("text/xml");
            return mediaTypeHeaderValue;
        }

        public string GetResponse(string endPointResponse, string outputTag, List<string> listClassNames)
        {
            listClassNames?.ForEach(i =>
            {
                endPointResponse = Regex.Replace(endPointResponse, "<" + i + ">", "<" + i + " json:Array='true'>");
            });

            endPointResponse = Regex.Replace(endPointResponse, "<" + outputTag, "<" + outputTag + " xmlns:json='http://james.newtonking.com/projects/json' ");

            var response = string.Empty;
            if (!string.IsNullOrEmpty(endPointResponse))
            {
                var xmlDoc = new XmlDocument();
                endPointResponse = Regex.Replace(endPointResponse, @"(\sxmlns=[""][^""]*[""])", "", RegexOptions.IgnoreCase | RegexOptions.Multiline);
                xmlDoc.LoadXml(endPointResponse);

                var faultNode = xmlDoc.SelectSingleNode(@".//*[local-name(.)='faultstring']");
                if (faultNode != null)
                {
                    throw ServiceBusServerException.EndPointSendException(faultNode.InnerText);
                }

                var resultNode = xmlDoc.SelectSingleNode($@".//*[local-name(.)='{outputTag}']");
                if (resultNode != null)
                {
                    if (resultNode.Attributes != null)
                    {
                        resultNode.Attributes.RemoveAll();
                        RemoveAttributes(resultNode.ChildNodes);
                        if (resultNode.NodeType == XmlNodeType.Element)
                        {
                            if (resultNode.OwnerDocument != null)
                                resultNode.Attributes.Append(resultNode.OwnerDocument.CreateAttribute("xmlns:json"));

                            resultNode.Attributes["xmlns:json"].Value = "http://james.newtonking.com/projects/json";
                        }
                    }

                    try
                    {
                        response = JsonConvert.SerializeXmlNode(resultNode, Newtonsoft.Json.Formatting.None, true);
                        response = Regex.Replace(response, @"(\{\""[^\""]+\""\:\[)", "[");
                        response = Regex.Replace(response, @"(\]\})", "]");
                    }
                    catch (Exception ex)
                    {
                        ex.Data.Add("xmlNode", resultNode.InnerText);
                        ex.Data.Add("jsonText", response);
                        ex.Data.Add("Message", "Error in convert xml to json");
                        throw;
                    }
                }
            }

            if (!string.IsNullOrEmpty(response))
            {
                response = JToken.Parse(response).ToString();
            }

            return response;
        }

        private void RemoveAttributes(XmlNodeList nodes)
        {
            foreach (XmlNode node in nodes)
            {
                if (node.Attributes != null)
                    if (!node.Attributes.Cast<XmlAttribute>().Any(a => a.Name.ToLower().Equals("json:array")))
                        node.Attributes?.RemoveAll();

                RemoveAttributes(node.ChildNodes);
            }
        }


        public HttpRequestMessage CreateHttpRequest(EndPointModel endPointModel, string httpMethod, ModuleType moduleType)
        {
            HttpRequestMessage httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod(httpMethod),
                RequestUri = new Uri(endPointModel.EndPointUri.TrimEnd('/'))
            };

            return httpRequest;
        }
    }
}





//public string GetResponse(string endPointResponse, string outputTag, List<string> listClassNames)
//{
//    listClassNames?.ForEach(i =>
//    {
//        endPointResponse = Regex.Replace(endPointResponse, "<" + i + " .*?>", "<" + i + " json:Array='true'>");
//        endPointResponse = Regex.Replace(endPointResponse, "<" + i + ">", "<" + i + " json:Array='true'>");
//    });
//    endPointResponse = Regex.Replace(endPointResponse, "<" + outputTag + ".*?>", "<" + outputTag + " xmlns:json='http://james.newtonking.com/projects/json'>");

//    string response = string.Empty;
//    if (!string.IsNullOrEmpty(endPointResponse))
//    {
//        XmlDocument xmlDoc = new XmlDocument();
//        endPointResponse = Regex.Replace(endPointResponse, @"(\sxmlns=[""][^""]*[""])", "", RegexOptions.IgnoreCase | RegexOptions.Multiline);
//        xmlDoc.LoadXml(endPointResponse);

//        XmlNode faultNode = xmlDoc.SelectSingleNode(@".//*[local-name(.)='faultstring']");
//        if (faultNode != null)
//        {
//            throw ServiceBusServerException.EndPointSendException(faultNode.InnerText);
//        }

//        XmlNode resultNode = xmlDoc.SelectSingleNode($@".//*[local-name(.)='{outputTag}']");
//        RemoveAttributes(resultNode.ChildNodes);

//        try
//        { 
//            if (resultNode != null)
//            {
//                response = JsonConvert.SerializeXmlNode(resultNode, Newtonsoft.Json.Formatting.None, true);
//                if (Regex.IsMatch(response, @"(\{\""[^\""]+\""\:\[)"))
//                {
//                    response = Regex.Replace(response, @"(\{\""[^\""]+\""\:\[)", "[");
//                    response = Regex.Replace(response, @"(\]\})", "]");
//                }
//            }
//        }
//        catch (Exception ex)
//        {
//            ex.Data.Add("xmlNode", resultNode.InnerText);
//            ex.Data.Add("jsonText", response);
//            ex.Data.Add("Message", "Error in convert xml to json");
//            throw;
//        }
//    }

//    if (!string.IsNullOrEmpty(response))
//    {
//        response = JToken.Parse(response).ToString();
//    }

//    return response;
//}


//private void RemoveAttributes(XmlNodeList nodes)
//{
//    foreach (XmlNode node in nodes)
//    {
//        if (node.Attributes != null)
//        {
//            for (var i = 0; i < node.Clone().Attributes.Count; i++)
//            {
//                if (node.Attributes[i].Name != "json:Array")
//                {
//                    node.Attributes.Remove(node.Attributes[i]);
//                }
//            }
//        }

//        RemoveAttributes(node.ChildNodes);
//    }
//}
