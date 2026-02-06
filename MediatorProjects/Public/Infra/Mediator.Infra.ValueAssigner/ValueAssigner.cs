using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml;

namespace Mediator.Infra.ValueAssigner
{
    public class ValueAssigner
    {
        private DispatcherMessage _dispatcherMessage; ILogger _logger; IRequestManager _requestManager; IBackendCacheService _cacheService;
        public ValueAssigner(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            _dispatcherMessage = dispatcherMessage;
            _logger = logger;
            _requestManager = requestManager;
            _cacheService = cacheService;
        }

        public void Execute()
        {
            _dispatcherMessage.XmlDoc = null;
            _dispatcherMessage.JsonObject = null;

            foreach (var item in _dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[_dispatcherMessage.MediatorIndex].ModuleApiStepPropMappings)
            {
                switch (item.ValuePlace.ToLower())
                {
                    case "requestbody":
                        if (item.ContentType == "application/json")
                            _dispatcherMessage.ApiProps[item.PropName] = GetValueFromJson(_dispatcherMessage.BodyBytes.ConvertToString(), item.PropValuePaths);
                        else
                            _dispatcherMessage.ApiProps[item.PropName] = GetValueFromXml(_dispatcherMessage.BodyBytes.ConvertToString(), item.PropValuePaths);

                        break;
                    case "requestquerystring":
                        var value = GetValueFromQueryString(item.PropValuePaths);
                        _dispatcherMessage.ApiProps[item.PropName] = value;

                        break;
                    case "requestheader":
                        _dispatcherMessage.ApiProps[item.PropName] = GetValueFromHeaders(item.PropValuePaths, _dispatcherMessage.RequestHeaders);

                        break;
                    case "responsebody":
                        if (item.ContentType == "application/json")
                            _dispatcherMessage.ApiProps[item.PropName] = GetValueFromJson(_dispatcherMessage.EndPointResponse, item.PropValuePaths);
                        else
                            _dispatcherMessage.ApiProps[item.PropName] = GetValueFromXml(_dispatcherMessage.EndPointResponse, item.PropValuePaths);

                        break;
                    case "responseheader":
                        _dispatcherMessage.ApiProps[item.PropName] = GetValueFromHeaders(item.PropValuePaths, _dispatcherMessage.ResponseHeaders);

                        break;
                    case "redisservice":
                        _dispatcherMessage.ApiProps[item.PropName] = GetValueFromServiceCache(item.PropValuePaths);

                        break;
                    case "redis":
                        _dispatcherMessage.ApiProps[item.PropName] = GetValueFromRedis(item.PropValuePaths);
                        break;
                    case "appsettings":
                        _dispatcherMessage.ApiProps[item.PropName] = GetValueFromAppsettings(item.PropValuePaths);
                        break;
                    case "staticvalue":
                        _dispatcherMessage.ApiProps[item.PropName] = GetValueFromStaticValue(item.PropValuePaths);
                        break;

                    case "internaloperations":
                        _dispatcherMessage.ApiProps[item.PropName] = GetValueFromOperation(item.PropValuePaths);
                        break;
                    default:
                        break;
                }
            }
        }
        string GetValueFromStaticValue(List<string> valuePaths)
        {
            _logger.LogInformation($"TryToGetValueFromStaticValue: {valuePaths.ToJson()}");

            string result = null;
            foreach (var item in valuePaths)
            {
                try
                {
                    if (item.StartsWith("@"))
                    {
                        result = CalculateContent(item);
                        if (!string.IsNullOrWhiteSpace(result.ToSafeString()))
                            break;

                        continue;
                    }
                    else
                        result = _dispatcherMessage.StaticValues[item];
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"GetValueFromStaticValue failed. path: {item}.");
                }

                if (!string.IsNullOrWhiteSpace(result.ToSafeString()))
                    break;
            }

            return result;
        }

        string GetValueFromOperation(List<string> valuePaths)
        {
            var param = $"{{{valuePaths.First()}}}";
            var result = "";
            switch (valuePaths.First())
            {
                case "AddedDatetimeYears":
                    result = param.ReplaceAddedDatetimeYears();
                    break;
                case "AddedDatetimeMonths":
                    result = param.ReplaceAddedDatetimeMonths();
                    break;
                case "AddedDatetimeDays":
                    result = param.ReplaceAddedDatetimeDays();
                    break;
                case "AddedDatetimeHours":
                    result = param.ReplaceAddedDatetimeHours();
                    break;
                case "AddedDatetimeMinutes":
                    result = param.ReplaceAddedDatetimeMinutes();
                    break;
                case "AddedDatetimeSeconds":
                    result = param.ReplaceAddedDatetimeSeconds();
                    break;
                case "AddedDatetimeMiliseconds":
                    result = param.ReplaceAddedDatetimeMiliseconds();
                    break;
                case "AddedDatetimePersianYears":
                    result = param.ReplaceAddedDatetimePersianYears();
                    break;
                case "AddedDatetimePersianMonths":
                    result = param.ReplaceAddedDatetimePersianMonths();
                    break;
                case "AddedDatetimePersianDays":
                    result = param.ReplaceAddedDatetimePersianDays();
                    break;
                case "AddedDatetimePersianHours":
                    result = param.ReplaceAddedDatetimePersianHours();
                    break;
                case "AddedDatetimePersianMinutes":
                    result = param.ReplaceAddedDatetimePersianMinutes();
                    break;
                case "AddedDatetimePersianSeconds":
                    result = param.ReplaceAddedDatetimePersianSeconds();
                    break;
                case "AddedDatetimePersianMiliseconds":
                    result = param.ReplaceAddedDatetimePersianMiliseconds();
                    break;
                case "GetRequestId":
                    result = param.Replace("GetRequestId", _dispatcherMessage.RequestId);
                    break;
                case "GetTid":
                    result = param.Replace("GetTid", _dispatcherMessage.GetTransactionIdVer02().Result.TransactionId);
                    break;
                case "GetReqTid":
                    result = param.Replace("GetReqTid", _dispatcherMessage.GetTransactionIdVer02().Result.RequestTransactionId);
                    break;
            }

            return result.TrimStart('{').TrimEnd('}');
        }

        string GetValueFromQueryString(List<string> valuePaths)
        {
            _logger.LogInformation($"TryToGetValueFromQueryString: {valuePaths.ToJson()}");

            string result = null;
            foreach (var item in valuePaths)
            {
                try
                {
                    if (item.StartsWith("@"))
                    {
                        result = CalculateContent(item);
                        if (!string.IsNullOrWhiteSpace(result.ToSafeString()))
                            break;

                        continue;
                    }
                    else
                        result = HttpUtility.ParseQueryString(_dispatcherMessage.RequestResponse.RequestUri.Query)
                            .GetValues(item)?.FirstOrDefault()?.ToSafeString();

                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"GetValueFromQueryString failed. path: {item}.");
                }
                if (!string.IsNullOrWhiteSpace(result.ToSafeString()))
                    break;
            }

            return result;
        }

        string GetValueFromHeaders(List<string> valuePaths, Dictionary<string, string[]> headers)
        {
            _logger.LogInformation($"TryToGetValueFromHeaders: {valuePaths.ToJson()}");

            string result = null;
            foreach (var item in valuePaths)
            {
                try
                {
                    if (item.StartsWith("@"))
                    {
                        result = CalculateContent(item);
                        if (!string.IsNullOrWhiteSpace(result.ToSafeString()))
                            break;

                        continue;
                    }
                    else
                        result = headers?.GetValueOrDefault(item)?.Aggregate((a, b) => a + ";" + b) ?? "";
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"GetValueFromHeaders failed. path: {item}.");
                }

                if (!string.IsNullOrWhiteSpace(result.ToSafeString()))
                    break;
            }

            return result;
        }

        string GetValueFromAppsettings(List<string> valuePaths)
        {
            _logger.LogInformation($"TryToGetValueFromAppsettings: {valuePaths.ToJson()}");

            string result = null;
            foreach (var item in valuePaths)
            {
                try
                {
                    if (item.StartsWith("@"))
                    {
                        result = CalculateContent(item);
                        if (!string.IsNullOrWhiteSpace(result.ToSafeString()))
                            break;

                        continue;
                    }
                    else
                        result = _dispatcherMessage.ApiOptions[item];
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"GetValueFromAppsettings failed. path: {item}.");
                }
                if (!string.IsNullOrWhiteSpace(result.ToSafeString()))
                    break;
            }

            return result;
        }

        string GetValueFromServiceCache(List<string> valuePaths)
        {
            _logger.LogInformation($"TryToGetValueFromServiceCache: {valuePaths.ToJson()}");

            string result = null;
            foreach (var item in valuePaths)
            {
                try
                {
                    if (item.StartsWith("@"))
                    {
                        result = CalculateContent(item);
                        if (!string.IsNullOrWhiteSpace(result.ToSafeString()))
                            break;

                        continue;
                    }
                    else
                        result = _requestManager.GetCachedRequest(item).GetAwaiter().GetResult().Response;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"GetValueFromServiceCache failed. path: {item}.");
                }

                if (!string.IsNullOrWhiteSpace(result.ToSafeString()))
                    break;
            }

            return result;
        }

        string GetValueFromRedis(List<string> valuePaths)
        {
            _logger.LogInformation($"TryToGetValueFromRedis: {valuePaths.ToJson()}");

            string result = null;
            foreach (var item in valuePaths)
            {
                try
                {
                    if (item.StartsWith("@"))
                    {
                        result = CalculateContent(item);
                        if (!string.IsNullOrWhiteSpace(result.ToSafeString()))
                            break;

                        continue;
                    }
                    else
                        result = _cacheService.GetKey<string>(item).GetAwaiter().GetResult();

                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"GetValueFromRedis failed. path: {item}.");
                }

                if (!string.IsNullOrWhiteSpace(result.ToSafeString()))
                    break;
            }

            return result;
        }

        object GetValueFromJson(string json, List<string> valuePaths)
        {
            _logger.LogInformation($"TryToGetValueFromJson: {valuePaths.ToJson()}");
            object result = null;
            foreach (var item in valuePaths)
            {
                try
                {
                    if (item.StartsWith("@"))
                    {
                        result = CalculateContent(item);
                        if (!string.IsNullOrWhiteSpace(result.ToSafeString()))
                            break;

                        continue;
                    }
                    else
                    {
                        if (_dispatcherMessage.JsonObject == null)
                            _dispatcherMessage.JsonObject = JObject.Parse(json.ToLower());

                        if (valuePaths.Contains("["))
                            result = _dispatcherMessage.JsonObject.SelectTokens(item.ToLower())?.Values<object>().ToList();//"Param3[*].p31[*].p311"
                        else
                        {
                            result = _dispatcherMessage.JsonObject.SelectToken(item.ToLower())?.Value<object>();
                            if (string.IsNullOrWhiteSpace(result.ToSafeString()))
                                continue;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"GetValueFromJson Failed. json: {json}, valuePath: {item}");
                }

                if (result != null)
                    break;
            }

            return result;
        }

        object GetValueFromXml(string xml, List<string> valuePaths)
        {
            _logger.LogInformation($"TryToGetValueFromXml: {valuePaths.ToJson()}");

            object result = null;
            try
            {
                if (_dispatcherMessage.XmlDoc == null)
                {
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

                    namespaces = new Regex($"(?<=xmlns=\")(.*?)(?=\")")
                        .Matches(xml);
                    foreach (Match item in namespaces)
                        xml = (xml.Replace(item.ToString(), "")).Replace(" xmlns=\"\"", "");

                    _dispatcherMessage.XmlDoc = new XmlDocument();
                    _dispatcherMessage.XmlDoc.LoadXml(xml);
                    _dispatcherMessage.NameSpaceManager = new XmlNamespaceManager(_dispatcherMessage.XmlDoc.NameTable);

                    foreach (var item in namespaceList)
                        _dispatcherMessage.NameSpaceManager.AddNamespace(item.Key, item.Value);
                }

                foreach (var item in valuePaths)
                {
                    try
                    {
                        if (item.StartsWith("@"))
                        {
                            result = CalculateContent(item);
                            if (!string.IsNullOrWhiteSpace(result.ToSafeString()))
                                break;

                            continue;
                        }
                        else
                        {
                            if (item.Contains("["))
                                result = _dispatcherMessage.XmlDoc.SelectNodes(item.ToLower(), _dispatcherMessage.NameSpaceManager)?.Cast<XmlNode>().Select(a => a.InnerText).ToList();//"/person/boy[@age=12]/food"
                            else
                            {
                                result = _dispatcherMessage.XmlDoc.SelectSingleNode(item.ToLower(), _dispatcherMessage.NameSpaceManager)?.InnerText;//"/person/girl"

                                if (string.IsNullOrWhiteSpace(result.ToSafeString()))
                                    continue;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, $"GetValueFromJson Failed. xml: {xml}, valuePath: {item}");
                    }

                    if (result != null)
                        break;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"GetValueFromJson Failed. xml: {xml}, valuePath: {valuePaths.ToJson()}");
            }
            return result;
        }

        private string CalculateContent(string content) =>
            _requestManager.CallGlobalFunction("FillContent", _dispatcherMessage, content).Result.response.ToSafeString();
        
    }
}
