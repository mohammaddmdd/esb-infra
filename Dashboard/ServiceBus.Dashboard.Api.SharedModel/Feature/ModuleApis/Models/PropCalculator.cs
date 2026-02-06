using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Exceptions;
using System.Text.RegularExpressions;
using System.Xml;
using System;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Reflection;
using System.IO;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Reflection.Metadata;
using AutoFixture;
using AutoFixture.Kernel;
using ServiceBus.ApiGateway.Core.Infra.Utility;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Models
{
    public static class PropCalculator
    {
        private static Regex paramRegex = new Regex("\\@\\([a-zA-Z0-9._]*\\)|\\@[a-zA-Z0-9._@:]*\\([a-zA-Z0-9._@:()]*\\)");
        public static void ValidateEsbJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new EntityNotFoundException($"فرمت json صحیح نیست.", typeof(ModuleApiProp), "");

            bool isSuccOk = false, messageOk = false, rsCodeOk = false, resultDataOk = false;
            var oJ = GetProps(json, null);
            foreach (var item in oJ)
            {
                if (item.ToLower() == "issuccess")
                    isSuccOk = true;
                else if (item.ToLower() == "message")
                    messageOk = true;
                else if (item.ToLower() == "rscode")
                    rsCodeOk = true;
                else if (item.ToLower().StartsWith("resultdata") || item.ToLower().StartsWith("errorlist"))
                    resultDataOk = true;
                else
                    throw new EntityNotFoundException("فرمت json ورودی صحیح نیست. فقط مقادیر مجاز در روت قابل استفاده است.", typeof(ModuleApiProp), item);
            }

            if (!isSuccOk || !messageOk || !rsCodeOk)
                throw new EntityNotFoundException($"فرمت json صحیح نیست. {(!isSuccOk ? "isSuccees" : "")} {(!messageOk ? "message" : "")} {(!rsCodeOk ? "rsCode" : "")} وجود ندارد", typeof(ModuleApiProp), "");
        }


        public static List<string> GetProps(string input, DllsForCompileOptions dllsForCompile = null)
        {
            try
            {
                input = input.Trim();
                if (input.StartsWith("<"))
                    input = input.XmlStringToJsonString();
                else if (!input.StartsWith("{"))
                    input = input.GetValueFromCSharp(dllsForCompile);


                var match = paramRegex?.Matches(input);
                if (match.Count > 0)
                    for (int i = 0; i < match.Count; i++)
                        input = input.Replace(match[i].Value, "0");

                List<string> props = new List<string>();
                var oJ = (JObject)JsonConvert.DeserializeObject(input);

                foreach (var item in oJ)
                {
                    props.AddRange(CalcParamName(item));
                }

                return props;
            }
            catch
            {
                return new List<string>() { input };
            }
        }

        public static List<string> CalcParamName(KeyValuePair<string, JToken> input)
        {
            if (input.Value?.Type == JTokenType.Object)
            {
                List<string> props = new List<string>();
                foreach (var item in (JObject)input.Value)
                    props.AddRange(CalcParamName(new KeyValuePair<string, JToken>($"{input.Key}.{item.Key.Split('.').LastOrDefault()}", item.Value)));
                return props;
            }

            return new List<string> { input.Key };
        }



        public static object GetValueFromJson(string json, List<string> valuePaths)
        {
            object result = null;
            foreach (var item in valuePaths)
            {
                try
                {
                    JObject jsonObject = JObject.Parse(json.ToLower());
                    if (valuePaths.Contains("["))
                        result = jsonObject.SelectTokens(item.ToLower())?.Values<object>().ToList();//"Param3[*].p31[*].p311"
                    else
                        result = jsonObject.SelectToken(item.ToLower())?.Value<object>();
                }
                catch (Exception ex)
                {

                }

                if (result != null)
                    break;
            }

            return result;
        }

        public static object GetValueFromXml(string xml, List<string> valuePaths)
        {
            object result = null;
            try
            {
                XmlDocument xmlDoc;
                var namespaceList = new Dictionary<string, string>();
                xml = xml.ToLower();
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


                xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(xml);
                XmlNamespaceManager nameSpaceManager = new XmlNamespaceManager(xmlDoc.NameTable);

                foreach (var item in namespaceList)
                    nameSpaceManager.AddNamespace(item.Key, item.Value);

                try
                {

                    foreach (var item in valuePaths)
                    {
                        try
                        {
                            if (item.Contains("["))
                                result = xmlDoc.SelectNodes(item.ToLower(), nameSpaceManager)?.Cast<XmlNode>().Select(a => a.InnerText);//"/person/boy[@age=12]/food"
                            else
                                result = xmlDoc.SelectSingleNode(item.ToLower(), nameSpaceManager)?.InnerText;//"/person/girl"

                        }
                        catch (Exception ex)
                        {
                        }

                        if (result != null)
                            break;
                    }
                }
                catch (Exception ex)
                {
                }
            }
            catch
            {
            }

            return result;
        }


        public static string GetValueFromCSharp(this string input, DllsForCompileOptions dllsForCompile)
        {
            var assemblyName = GetMainAssembly(input);
            var result = input.ToSafeDll(dllsForCompile, false);
            Assembly assembly = Assembly.Load(result.dll);

            Type type = assembly.GetType(assemblyName);
            //object instance = Activator.CreateInstance(type);

            Fixture fixture = new Fixture();
            //var sut = fixture.Create(instance, new SpecimenContext(fixture));
            var sut = new SpecimenContext(fixture).Resolve(type);

            //if (Directory.Exists(tempPath))
            //    Directory.Delete(tempPath, true);

            return JsonConvert.SerializeObject(sut);
        }

        public static string GetMainAssembly(string input)
        {
            string assembly = string.Empty;
            bool isAssemblyOk = false;

            var lines = input.Split(new string[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
            foreach (var line in lines)
            {
                if (line.ToLower().Contains("namespace"))
                    assembly = line.Replace("namespace", "").Replace(";", "").Trim();

                if (line.ToLower().Contains("public class") && !isAssemblyOk)
                {
                    assembly = $"{assembly}.{line.Replace("public class", "").Trim()}";
                    assembly = assembly.Split(":")[0].Trim();
                    isAssemblyOk = true;
                }

                //if (line.Contains("["))
                //    input = input.Replace(line, "");

                //if (line.Contains("using System.Linq;"))
                //    input = input.Replace("using System.Linq;", "");
                //if (line.Contains("using System.ComponentModel.DataAnnotations;"))
                //    input = input.Replace("using System.ComponentModel.DataAnnotations;", "");
                //if (line.Contains("using ServiceBus.ApiGateway.Core.Business.Helper;"))
                //    input = input.Replace("using ServiceBus.ApiGateway.Core.Business.Helper;", "");

            }

            return assembly;
        }
    }
}
