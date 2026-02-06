using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Core.Business.Helper
{
    public static class BusinessRuleExtentionMethods
    {

        #region Internal

        public static bool CalculateJson(this RuleEngineInternalModel model, string jsonString, InputPlace place, bool isJsonFromXml)
        {
            try
            {
                var selectorPathList = model.Items.Where(w => w.InputPlace == place)
                    .Select(s => s.InputSelectorString).Distinct().ToList();

                if (selectorPathList.Any())
                {
                    var response = JsonXmlPathReaderHelper.GetValueByPathSelectorFromJson(jsonString, selectorPathList, isJsonFromXml);
                    if (response.IsSuccess)
                    {
                        foreach (var item in response.Result)
                        {
                            var selectorList = model.Items.Where(w => w.InputSelectorString == item.Key && w.InputPlace == place).ToList();
                            foreach (var selector in selectorList)
                                selector.Values = item.Value;
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"{ex.Message} CalcJsonInternal");
                return false;
            }

        }

        public static bool CalculateHeader(this RuleEngineInternalModel model, Dictionary<string, string[]> headers)
        {
            try
            {
                var selectorPathList = model.Items.Where(w => w.InputPlace == InputPlace.Header)
                    .Select(s => s.InputSelectorString).Distinct().ToList();

                if (selectorPathList.Any())
                {
                    var response = HeaderHelper.GetHeaderValuesByKeys(headers, selectorPathList);
                    if (response.IsSuccess)
                    {
                        foreach (var item in response.Result)
                        {
                            var selectorList = model.Items.Where(w => w.InputSelectorString == item.Key && w.InputPlace == InputPlace.Header).ToList();
                            foreach (var selector in selectorList)
                                selector.Values = item.Value;
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"{ex.Message} CalcHeaderInternal");
                return false;
            }
        }

        public static bool CalculateQueryString(this RuleEngineInternalModel model, Uri uri)
        {
            try
            {
                var selectorPathList = model.Items.Where(w => w.InputPlace == InputPlace.QueryString)
                    .Select(s => s.InputSelectorString).Distinct().ToList();

                if (selectorPathList.Any())
                {
                    var response = QueryStringHelper.GetQueryStringValuesByKeys(uri, selectorPathList);
                    if (response.IsSuccess)
                    {
                        foreach (var item in response.Result)
                        {
                            var selectorList = model.Items.Where(w => w.InputSelectorString == item.Key && w.InputPlace == InputPlace.QueryString).ToList();
                            foreach (var selector in selectorList)
                                selector.Values = item.Value;
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"{ex.Message} CalcQueryStringInternal");
                return false;
            }
        }

        public static bool CalculateOauthToken(this RuleEngineInternalModel model ,Dictionary<string,object> tokenPayload)
        {
            try
            {

                var selectorPathList = model.Items.Where(w => w.InputPlace == InputPlace.OAuth)
                  .Select(s => s.InputSelectorString).Distinct().ToList();


                if (selectorPathList.Any())
                {
                    var response = JsonXmlPathReaderHelper.GetValueByPathSelectorFromJson(tokenPayload.ToJson(), selectorPathList, false);
                    if (response.IsSuccess)
                    {
                        foreach (var item in response.Result)
                        {
                            var selectorList = model.Items.Where(w => w.InputSelectorString == item.Key && w.InputPlace == InputPlace.OAuth).ToList();
                            foreach (var selector in selectorList)
                                selector.Values = item.Value;
                        }
                    }
                }

                return true;

            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"CalcOauthInternal: {ex.Message}");
                return false;
            }

        }
        #endregion

        #region Service

        public static bool CalculateJson(this RuleEngineServiceModel model, string jsonString, InputPlace place, bool isJsonFromXml)
        {
            try
            {
                var selectorPathList = model.Items.Where(w => w.InputPlace == place)
                    .Select(s => s.InputSelectorString).Distinct().ToList();

                if (selectorPathList.Any())
                {
                    var response = JsonXmlPathReaderHelper.GetValueByPathSelectorFromJson(jsonString, selectorPathList, isJsonFromXml);
                    if (response.IsSuccess)
                    {
                        foreach (var item in response.Result)
                        {
                            var selectorList = model.Items.Where(w => w.InputSelectorString == item.Key && w.InputPlace == place).ToList();
                            foreach (var selector in selectorList)
                                selector.Values = item.Value;
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"{ex.Message} CalcJsonInternal");
                return false;
            }

        }

        public static bool CalculateHeader(this RuleEngineServiceModel model, Dictionary<string, string[]> headers)
        {
            try
            {
                var selectorPathList = model.Items.Where(w => w.InputPlace == InputPlace.Header)
                    .Select(s => s.InputSelectorString).Distinct().ToList();

                if (selectorPathList.Any())
                {
                    var response = HeaderHelper.GetHeaderValuesByKeys(headers, selectorPathList);
                    if (response.IsSuccess)
                    {
                        foreach (var item in response.Result)
                        {
                            var selectorList = model.Items.Where(w => w.InputSelectorString == item.Key && w.InputPlace == InputPlace.Header).ToList();
                            foreach (var selector in selectorList)
                                selector.Values = item.Value;
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"{ex.Message} CalcHeaderInternal");
                return false;
            }
        }

        public static bool CalculateQueryString(this RuleEngineServiceModel model, Uri uri)
        {
            try
            {
                var selectorPathList = model.Items.Where(w => w.InputPlace == InputPlace.QueryString)
                    .Select(s => s.InputSelectorString).Distinct().ToList();

                if (selectorPathList.Any())
                {
                    var response = QueryStringHelper.GetQueryStringValuesByKeys(uri, selectorPathList);
                    if (response.IsSuccess)
                    {
                        foreach (var item in response.Result)
                        {
                            var selectorList = model.Items.Where(w => w.InputSelectorString == item.Key && w.InputPlace == InputPlace.QueryString).ToList();
                            foreach (var selector in selectorList)
                                selector.Values = item.Value;
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"{ex.Message} CalcQueryStringInternal");
                return false;
            }
        }

        public static bool CalculateOauthToken(this RuleEngineServiceModel model, Dictionary<string, object> tokenPayload)
        {
            try
            {
                var selectorPathList = model.Items.Where(w => w.InputPlace == InputPlace.OAuth)
                  .Select(s => s.InputSelectorString).Distinct().ToList();

                if (selectorPathList.Any())
                {
                    var response = JsonXmlPathReaderHelper.GetValueByPathSelectorFromJson(tokenPayload.ToJson(), selectorPathList, false);
                    if (response.IsSuccess)
                    {
                        foreach (var item in response.Result)
                        {
                            var selectorList = model.Items.Where(w => w.InputSelectorString == item.Key && w.InputPlace == InputPlace.OAuth).ToList();
                            foreach (var selector in selectorList)
                                selector.Values = item.Value;
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"CalcOauthInternal: {ex.Message}");
                return false;
            }
        }


        #endregion


        #region OutPutFilter

        public static bool CalculateJson(this RuleEngineOutPutFilterModel model, string jsonString, bool isJsonFromXml)
        {
            try
            {
                var selectorPathList = model.Items
                    .Select(s => s.InputSelectorString).Distinct().ToList();

                if (selectorPathList.Any())
                {
                    var response = JsonXmlPathReaderHelper.GetValueByPathSelectorFromJson(jsonString, selectorPathList, isJsonFromXml);
                    if (response.IsSuccess)
                    {
                        foreach (var item in response.Result)
                        {
                            var selectorList = model.Items.Where(w => w.InputSelectorString == item.Key).ToList(); 
                            foreach (var selector in selectorList)
                                selector.Values = item.Value;
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"{ex.Message} CalcJsonOutPutFilter");
                return false;
            }

        }

        public static bool CalculateJsonExpectedValue(this RuleEngineOutPutFilterModel model, string jsonString)
        {
            try
            {
                var jsonObj = JObject.Parse(jsonString);
                foreach (var item in model.Items)
                {
                    var tempExpectedValues = new List<string>();
                    if (item.InputPlace == InputPlace.Body || item.InputPlace == InputPlace.ClientEntity)
                    {
                        for (int i = 0; i < item.ExpectedValues.Count; i++)
                        {
                            var value = jsonObj.GetValue(item.ExpectedValues[i].Trim(), StringComparison.InvariantCultureIgnoreCase);
                            if (value != null)
                            {
                                if (value.Type == JTokenType.Array)
                                {
                                    if (item.OperatorInputType == BusinessRuleTemplateInputType.List)
                                        tempExpectedValues.AddRange(value.ToObject<List<string>>());
                                    else
                                        tempExpectedValues.Add(item.ExpectedValues[i]);
                                }
                                else
                                    tempExpectedValues.Add(value.ToString());
                            }
                            //else
                            //    tempExpectedValues.Add(item.ExpectedValues[i]);

                        }
                        item.ExpectedValues = tempExpectedValues.Distinct().Where(x => !string.IsNullOrEmpty(x.Trim())).ToList();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"{ex.Message} CalcJsonExpectedValueOutPutFilter");
                return false;
            }
        }

        public static bool CalculateHeaderExpectedValue(this RuleEngineOutPutFilterModel model, Dictionary<string, string[]> headers)
        {
            try
            {
                foreach (var item in model.Items)
                {
                    if (item.InputPlace == InputPlace.Header)
                        for (int i = 0; i < item.ExpectedValues.Count; i++)
                        {
                            var key = headers.Keys.FirstOrDefault(x => x.ToLower() == item.ExpectedValues[i].ToLower());
                            if (!string.IsNullOrEmpty(key))
                                item.ExpectedValues[i] = headers[key].FirstOrDefault();
                            else
                                item.ExpectedValues[i] = null;
                        }
                }
                return true;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"{ex.Message} CalcHeaderExpectedValueOutPutFilter");
                return false;
            }
        }

        public static bool CalculateQueryStringExpectedValue(this RuleEngineOutPutFilterModel model, NameValueCollection queryString)
        {
            try
            {
                foreach (var item in model.Items)
                {
                    if (item.InputPlace == InputPlace.QueryString)
                        for (int i = 0; i < item.ExpectedValues.Count; i++)
                        {
                            var key = queryString.AllKeys.FirstOrDefault(x => x.ToLower() == item.ExpectedValues[i].ToLower());

                            if (!string.IsNullOrEmpty(key))
                                item.ExpectedValues[i] = queryString.GetValues(key).FirstOrDefault();
                            else
                                item.ExpectedValues[i] = null;
                        }
                }
                return true;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"{ex.Message} CalcQueryStringOutPutFilter");
                return false;
            }
        }

        public static bool CalculateOauthTokenExpectedValue(this RuleEngineOutPutFilterModel model, Dictionary<string, object> tokenPayload)
        {
            try
            {
                //var response = JsonXmlPathReaderHelper.GetValueByPathSelectorFromJson(tokenPayload.ToJson(), selectorPathList, false);
                foreach (var item in model.Items)
                {
                    if (item.InputPlace == InputPlace.OAuth)
                        for (int i = 0; i < item.ExpectedValues.Count; i++)
                        {
                            var key = tokenPayload.Keys.FirstOrDefault(x => x.ToLower() == item.ExpectedValues[i].ToLower());
                            if (!string.IsNullOrEmpty(key))
                                item.ExpectedValues[i] = tokenPayload[key].ToSafeString();
                            else
                                item.ExpectedValues[i] = null;
                        }
                }
                return true;
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error(ex, $"CalcOauthOutPutFilter: {ex.Message}");
                return false;
            }

        }
        #endregion
    }
}
