using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Threading.Tasks;
using Simulator.Shared.Extensions;
using Simulator.Shared.Enums;
using Newtonsoft.Json;
using System.Collections.Generic;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Interfaces;

namespace Simulator.Shared.Helpers
{
    public class ConditionHelper : IConditionHelper
    {
        public async Task<bool> EvaluateCondition(Condition condition, IHeaderDictionary headers, string contents, string queryString, List<string> exceptionHeaders = null)
        {
            if (condition.Operator == null)
                return GetExpressionResult(condition, headers, contents, queryString, exceptionHeaders);
            else
                return await GetOperatorResult(condition, headers, contents, queryString, exceptionHeaders);
        }

        #region PrivateMethods

        private async Task<bool> GetOperatorResult(Condition condition, IHeaderDictionary headers, string contents, string queryString, List<string> exceptionHeaders = null)
        {
            if (condition.Conditions != null)
            {
                if (condition.Operator == Operator.AND)
                {
                    var flag = true;
                    foreach (var cnd in condition.Conditions)
                    {
                        flag &= await EvaluateCondition(cnd, headers, contents, queryString, exceptionHeaders);
                    }
                    return flag;
                }

                if (condition.Operator == Operator.OR)
                {
                    var flag = false;
                    foreach (var cnd in condition.Conditions)
                    {
                        flag |= await EvaluateCondition(cnd, headers, contents, queryString, exceptionHeaders);
                    }
                    return flag;
                }
            }

            return await EvaluateCondition(condition, headers, contents, queryString, exceptionHeaders);
        }

        private bool GetExpressionResult(Condition condition, IHeaderDictionary headers, string contents, string queryString, List<string> exceptionHeaders = null)
        {
            if (condition.KeyCell == KeyCell.Header)
            {
                var header = JsonConvert.DeserializeObject<Dictionary<string, string>>(condition.KeyValue);
                if (exceptionHeaders != null && exceptionHeaders.Any())
                {
                    foreach (var item in exceptionHeaders)
                    {
                        if (header.ContainsKey(item))
                            header.Remove(item);
                    }
                }
                var headerKeys = header.Keys;
                var headerValues = header.Values;

                //var header = condition.KeyValue.Split(':');
                //var headerKey = header.FirstOrDefault();
                //var headerValue = header.LastOrDefault();
                //if (string.IsNullOrWhiteSpace(headerValue))
                //    return true;

                //list1.Intersect(list2).Count() == list1.Count()

                //if (!headers.Any() ||
                //    !(condition.IgnoreCase.Value ? headers.Keys.Select(k => k.ToLower()).Contains(headerKey.ToLower()) : headers.ContainsKey(headerKey)))
                //    return false;

                //if (!headers.Any() ||
                //    !(condition.IgnoreCase.Value ? headerKeys.Select(h => h.ToLower()).Intersect(headers.Keys.Select(h => h.ToLower())).Count() == headerKeys.Count() :
                //    headerKeys.Intersect(headers.Keys).Count() == headerKeys.Count()))
                //    return false;
                if (condition.IsInclusive.HasValue && condition.IsInclusive.Value)
                {
                    if (!headers.Any() ||
                    !(condition.IgnoreCase.GetValueOrDefault(true) ? headerKeys.All(h => headers.Keys.Select(h => h.ToLower()).Contains(h.ToLower())) :
                        headerKeys.All(h => headers.Keys.Contains(h))))
                        return false;

                    var headerResult = true;
                    foreach (var key in headerKeys)
                    {
                        var reqHeadVal = headers[key][0];
                        var headVal = header[key];
                        headerResult &= condition.IgnoreCase.GetValueOrDefault(true) ? reqHeadVal.Contains(headVal, StringComparison.OrdinalIgnoreCase) : reqHeadVal.Contains(headVal);
                    }
                    return headerResult;
                }
                else
                {
                    if (!headers.Any())
                        return true;

                    if (!(condition.IgnoreCase.GetValueOrDefault(true) ? headerKeys.Any(h => headers.Keys.Select(h => h.ToLower()).Contains(h.ToLower())) :
                        headerKeys.Any(h => headers.Keys.Contains(h))))
                        return true;

                    var headerResult = true;
                    foreach (var key in headerKeys)
                    {
                        var reqHeadVal = headers[key][0];
                        var headVal = header[key];
                        headerResult &= condition.IgnoreCase.GetValueOrDefault(true) ? !reqHeadVal.Contains(headVal, StringComparison.OrdinalIgnoreCase) : !reqHeadVal.Contains(headVal);
                    }
                    return headerResult;
                }
            }

            if (condition.KeyCell == KeyCell.QueryString)
            {
                if (condition.IsInclusive.HasValue && condition.IsInclusive.Value)
                {
                    if (string.IsNullOrWhiteSpace(condition.KeyValue))
                        return false;
                    return condition.IgnoreCase.GetValueOrDefault(true) ? queryString.Contains(condition.KeyValue?.RemoveExtraCharacter(), StringComparison.OrdinalIgnoreCase) : queryString.Contains(condition.KeyValue?.RemoveExtraCharacter());
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(condition.KeyValue))
                        return true;
                    return condition.IgnoreCase.GetValueOrDefault(true) ? !queryString.Contains(condition.KeyValue?.RemoveExtraCharacter(), StringComparison.OrdinalIgnoreCase) : !queryString.Contains(condition.KeyValue?.RemoveExtraCharacter());
                }
            }

            if (condition.IsInclusive.HasValue && condition.IsInclusive.Value)
            {
                if (string.IsNullOrWhiteSpace(condition.KeyValue))
                    return false;
                var result = condition.IgnoreCase.GetValueOrDefault(true) ? contents.Contains(condition.KeyValue?.RemoveExtraCharacter(), StringComparison.OrdinalIgnoreCase) : contents.Contains(condition.KeyValue?.RemoveExtraCharacter());
                if (!result && !string.IsNullOrWhiteSpace(condition.PlainText))
                    result = condition.IgnoreCase.GetValueOrDefault(true) ? contents.Contains(condition.PlainText?.RemoveExtraCharacter(), StringComparison.OrdinalIgnoreCase) : contents.Contains(condition.PlainText?.RemoveExtraCharacter());

                return result;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(condition.KeyValue))
                    return true;
                var result = condition.IgnoreCase.GetValueOrDefault(true) ? !contents.Contains(condition.KeyValue?.RemoveExtraCharacter(), StringComparison.OrdinalIgnoreCase) : !contents.Contains(condition.KeyValue?.RemoveExtraCharacter());

                if (!result && !string.IsNullOrWhiteSpace(condition.PlainText))
                    result = condition.IgnoreCase.GetValueOrDefault(true) ? contents.Contains(condition.PlainText?.RemoveExtraCharacter(), StringComparison.OrdinalIgnoreCase) : contents.Contains(condition.PlainText?.RemoveExtraCharacter());

                return result;
            }
        }

        #endregion
    }
}
