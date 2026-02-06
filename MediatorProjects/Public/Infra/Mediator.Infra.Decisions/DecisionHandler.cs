using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.Infra.Decisions
{
    public class DecisionHandler
    {
        private DispatcherMessage _dispatcherMessage; ILogger _logger; IRequestManager _requestManager; IBackendCacheService _cacheService; List<ModuleApiStepDecisionModel> _decisions;
        public DecisionHandler(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            _dispatcherMessage = dispatcherMessage;
            _logger = logger;
            _requestManager = requestManager;
            _cacheService = cacheService;
            _decisions = _dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[_dispatcherMessage.MediatorIndex].ModuleApiStepDecisions
                .OrderBy(m => m.Index).ToList();
        }

        public void Execute()
        {
            foreach (var item in _decisions)
            {
                var res = ValidateDecision(item);
                if (res)
                    switch (item.Kind)
                    {
                        case "GoTo":
                            _dispatcherMessage.MediatorIndex = item.GotoIndex;
                            return;
                        case "Return":

                            var filledContent = _requestManager.CallGlobalFunction("FillContent", _dispatcherMessage, item.Response).Result.response.ToSafeString();
                            if (item.ContentType == "application/json" && item.MergeContent)
                                _dispatcherMessage.EndPointResponse = _dispatcherMessage.EndPointResponse.MergeJsonContent(filledContent);
                            else
                                _dispatcherMessage.EndPointResponse = filledContent;

                            _dispatcherMessage.ContentType = item.ContentType;
                            _dispatcherMessage.StatusCode = item.HttpStatusCode;
                            _dispatcherMessage.FlowState = false;
                            return;
                        default:
                            break;
                    }
            }
        }

        private bool ValidateDecision(ModuleApiStepDecisionModel decision)
        {
            switch (decision.ParamType)
            {
                case "Number":
                    return ExecNumberDecision(decision);
                case "DateTime":
                    return ExecDatetimeDecision(decision);
                case "String":
                    return ExecStringDecision(decision);
                default:
                    break;
            }

            return false;
        }

        private bool ExecDatetimeDecision(ModuleApiStepDecisionModel decision)
        {
            DateTime? param = Convert.ToDateTime(_dispatcherMessage.ApiProps[decision.Parameter]?.ToString());
            var value = Convert.ToDateTime(decision.Value.ToString());
            List<DateTime> paramArray = new List<DateTime>();
            if (_dispatcherMessage.ApiProps[decision.Parameter] is List<string>)
            {
                paramArray = (_dispatcherMessage.ApiProps[decision.Parameter] as List<string>).Select(a => Convert.ToDateTime(a)).ToList();
                param = paramArray.Any() ? paramArray.First() : (DateTime?)null;
            }
            switch (decision.Condition)
            {
                case "Equal":
                    return param == value;
                case "NotEqual":
                    return param != value;

                case "IsNull":
                    return param == null;
                case "NotNull":
                    return param != null;

                case "GreaterThan":
                    return param > value;
                case "GreaterThanEqual":
                    return param >= value;
                case "LessThan":
                    return param < value;
                case "LessThanEqual":
                    return param <= value;
                case "StringContains":
                case "StartWith":
                case "EndWith":
                case "IsNullOrWhiteSpace":
                case "IsNotNullOrWhiteSpace":
                case "ArrayConsistOf":
                case "ArrayNotConsistOf":
                case "Regex":

                    return false;

                default:
                    return false;

            }
        }

        private bool ExecStringDecision(ModuleApiStepDecisionModel decision)
        {
            var param = _dispatcherMessage.ApiProps[decision.Parameter]?.ToString().ToLower();
            string value = string.Empty;
            if (!string.IsNullOrWhiteSpace(decision.Value) && decision.Value.StartsWith("@"))
                value = CalculateContent(decision.Value).ToLower();
            else
                value = decision.Value?.ToLower();

            List<string> paramArray = new List<string>();
            if (_dispatcherMessage.ApiProps[decision.Parameter] is List<string>)
            {
                paramArray = _dispatcherMessage.ApiProps[decision.Parameter] as List<string>;
                param = paramArray.Any() ? paramArray.First().ToLower() : null;
            }
            switch (decision.Condition)
            {
                case "Equal":
                    return param == value;
                case "NotEqual":
                    return param != value;

                case "IsNull":
                    return param == null;
                case "NotNull":
                    return param != null;
                case "StringContains":
                    return param.Contains(value);
                case "StartWith":
                    return param.StartsWith(value);
                case "EndWith":
                    return param.EndsWith(value);

                case "IsNullOrWhiteSpace":
                    return string.IsNullOrWhiteSpace(param);
                case "IsNotNullOrWhiteSpace":
                    return !string.IsNullOrWhiteSpace(param);
                case "ArrayConsistOf":
                    return paramArray.Any(a => a == value);
                case "ArrayNotConsistOf":
                    return !paramArray.Any(a => a == value);
                case "GreaterThan":
                case "GreaterThanEqual":
                case "LessThan":
                case "LessThanEqual":
                case "Regex":
                    return false;

                default:
                    return false;

            }
        }

        private bool ExecNumberDecision(ModuleApiStepDecisionModel decision)
        {
            long? param = _dispatcherMessage.ApiProps[decision.Parameter]?.ToString().ToSafeLong();
            var value = decision.Value.ToSafeLong();
            List<long?> paramArray = new List<long?>();
            if (_dispatcherMessage.ApiProps[decision.Parameter] is List<string>)
            {
                paramArray = (_dispatcherMessage.ApiProps[decision.Parameter] as List<string>).Select(a => a?.ToSafeLong()).ToList();
                param = paramArray.Any() ? paramArray.First() : null;
            }


            switch (decision.Condition)
            {
                case "Equal":
                    return param == value;
                case "NotEqual":
                    return param != value;
                case "GreaterThan":
                    return param > value;
                case "GreaterThanEqual":
                    return param >= value;
                case "LessThan":
                    return param < value;
                case "LessThanEqual":
                    return param <= value;
                case "ArrayConsistOf":
                    return paramArray.Any(a => a == value);
                case "ArrayNotConsistOf":
                    return !paramArray.Any(a => a == value);
                case "IsNull":
                    return param == null;
                case "NotNull":
                    return param != null;
                case "StringContains":
                case "StartWith":
                case "EndWith":
                case "IsNullOrWhiteSpace":
                case "IsNotNullOrWhiteSpace":
                case "Regex":
                    return false;
                default:
                    return false;
            }
        }

        private string CalculateContent(string content) =>
            _requestManager.CallGlobalFunction("FillContent", _dispatcherMessage, content).Result.response.ToSafeString();
    }
}
