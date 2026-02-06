using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Mediator.Infra.GlobalFunctions
{
    public class GlobalFuncHandler
    {

        private DispatcherMessage _dispatcherMessage; ILogger _logger; IRequestManager _requestManager; IBackendCacheService _cacheService;
        public GlobalFuncHandler(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            _dispatcherMessage = dispatcherMessage;
            _logger = logger;
            _requestManager = requestManager;
            _cacheService = cacheService;
        }

        public void Execute()
        {
            (bool IsSuccess, string Message, object) response;
            switch (_dispatcherMessage.GlobalFunctionMethodName)
            {
                case "FillContent":
                    response = (true, "", FillContent((string)_dispatcherMessage.GlobalFunctionInputParams[0]));
                    break;
                default:
                    response = (false, "MethodNotFound", null);
                    break;
            }

            _dispatcherMessage.GlobalFunctionResponse = response;
        }
        private object GetPropValue(string propName)
        {
            if (!_dispatcherMessage.ApiProps.ContainsKey(propName))
                return null;

            return _dispatcherMessage.ApiProps[propName];
        }
        private string FillContent(string content)
        {
            var matches = iteratorRegex
                .Matches(content);

            foreach (var item in matches)
            {
                var iterationalContent = item
                    .ToString()
                    .Replace("@iterator{{", "")
                    .TrimEnd('}');

                var splitterMatch = splitterRegex
                    .Match(iterationalContent);
                var splitter = splitterMatch.ToString()
                    .Replace("@splitter(", "")
                    .TrimEnd(')');
                if (!string.IsNullOrEmpty(splitterMatch.ToString()))
                    iterationalContent = iterationalContent.Replace(splitterMatch.ToString(), "");

                var iteralionalParams = paramRegex
                    .Matches(iterationalContent)
                    .Select(a => a.ToString().Replace("@(", "").TrimEnd(')'))
                    .ToList();
               
                var props = _dispatcherMessage.ApiProps.Select((a, index) => new
                {
                    Count = (a.Value is List<string>) ? ((a.Value as List<string>)?.Count ?? 0) :
                    a.Value is string ? 1 : 0,
                    a.Key,
                    Values = (a.Value is List<string>) ? ((List<string>)a.Value) :
                    (a.Value is string ? new List<string>() { a.Value.ToSafeString() }.ToList() :
                    new List<string>() { "" }.ToList()),
                }).Where(a => iteralionalParams.Contains(a.Key));

                var firstPropValues = props.Where(a => iteralionalParams.Contains(a.Key))
                    .Where(a => a.Count == props.Max(b => b.Count))
                    .FirstOrDefault()?.Values;
                var iteratedContents = new List<string>();


                for (int i = 0; i < firstPropValues.Count; i++)
                {
                    var generatedContent = iterationalContent;

                    for (int j = 0; j < iteralionalParams.Count; j++)
                    {
                        var propName = iteralionalParams[j];
                        if (!props.Any(a => a.Key == propName))
                        {
                            generatedContent = generatedContent.Replace($"@({propName})", "");
                            continue;
                        }
                        else
                        {
                            var prop = props.FirstOrDefault(a => a.Key == propName);
                           
                            //if (prop.Values.Count - 1 < j)
                            //{
                            //    generatedContent = generatedContent.Replace($"@({propName})", "");
                            //    continue;
                            //}

                            generatedContent = generatedContent.Replace($"@({propName})", prop.Values[i]);
                        }
                    }

                    iteratedContents.Add(generatedContent);
                }

                content = content.Replace(item.ToString(), string.Join(splitter, iteratedContents));
            }

            var contentParams = paramRegex
               .Matches(content)
               .Select(a => a.ToString().Replace("@(", "").TrimEnd(')'))
               .ToList();

            foreach (var item in contentParams)
                content = content.Replace($"@({item})", GetPropValue(item).ToSafeString());

            contentParams = msgRegex
                 .Matches(content)
                 .Select(a => a.ToString().Replace("@msg(", "").TrimEnd(')'))
                 .ToList();

            foreach (var item in contentParams)
                content = content.Replace($"@msg({item})", GetResultMessage(item));

            contentParams = msgcRegex
                  .Matches(content)
                  .Select(a => a.ToString().Replace("@msgc(", "").TrimEnd(')'))
                  .ToList();

            foreach (var item in contentParams)
                content = content.Replace($"@msgc({item})", GetResultMessageRsCode(item).ToSafeString());


            return content;
        }

        private string GetResultMessage(string input)
        {
            var rsMsgInputArray = input.SplitString("::");
            if (rsMsgInputArray.Length == 2)
                return _requestManager.GetThirdPartyResultMessages(rsMsgInputArray[0], rsMsgInputArray[1]).Result.FaMessage;
            else
                return _requestManager.GetResultMessageByRsCode(rsMsgInputArray[0].ToSafeInt()).Result.FaMessage;
        }

        private string GetResultMessageRsCode(string input)
        {
            var rsMsgInputArray = input.SplitString("::");
            if (rsMsgInputArray.Length == 1)
            {
                _logger.LogWarning("invalid sourceName for rsCode");
                return input;
            }

            return _requestManager.GetThirdPartyResultMessages(rsMsgInputArray[0], rsMsgInputArray[1]).Result.RsCode.ToSafeString();
        }


        private Regex paramRegex = new Regex("(?=@\\()(.*?)(?<=\\))");
        private Regex msgRegex = new Regex("(?=@msg\\()(.*?)(?<=\\))");
        private Regex msgcRegex = new Regex("(?=@msgc\\()(.*?)(?<=\\))");
        private Regex iteratorRegex = new Regex("(?=@iterator{{)((.|\n|\t)*?)(?<=}})");
        private Regex splitterRegex = new Regex("(?=@splitter\\()(.*?)(?<=\\))");
    }
}
