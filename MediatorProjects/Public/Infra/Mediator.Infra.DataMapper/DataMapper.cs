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

namespace Mediator.Infra.DataMapper
{
    public class DataMapper
    {
        ModuleApiStepDataMappingModel _dataMapping;
        private DispatcherMessage _dispatcherMessage; ILogger _logger; IRequestManager _requestManager; IBackendCacheService _cacheService;
        public DataMapper(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            _dispatcherMessage = dispatcherMessage;
            _logger = logger;
            _requestManager = requestManager;
            _cacheService = cacheService;

            _dataMapping = _dispatcherMessage.RequestResponse.Module.RequestModuleApi.ModuleApiSteps[dispatcherMessage.MediatorIndex].ModuleApiStepDataMapping;

        }
        public void Execute()
        {
            if (!string.IsNullOrWhiteSpace(_dataMapping.ContentType))
                _dispatcherMessage.ContentType = _dataMapping.ContentType;

            if (_dataMapping.MappingArea.ToLower() == "urlencodedparam")
                _dispatcherMessage.UrlEncodeParams = FillUrlEncodedParams(_dataMapping.ContentArray, _dispatcherMessage.UrlEncodeParams, _dataMapping.MergeContent);
            else
            {
                var filledContent = _requestManager.CallGlobalFunction("FillContent", _dispatcherMessage, _dataMapping.Content).Result.response.ToSafeString();
                switch (_dataMapping.MappingArea.ToLower())
                {
                    case "responsebody":
                        if (_dataMapping.ContentType == "application/json" && _dataMapping.MergeContent)
                            _dispatcherMessage.EndPointResponse = _dispatcherMessage.EndPointResponse.MergeJsonContent(filledContent);
                        else
                            _dispatcherMessage.EndPointResponse = filledContent;



                        break;
                    case "bodybyte":
                        if (_dataMapping.ContentType == "application/json" && _dataMapping.MergeContent)
                            _dispatcherMessage.SecondaryBodyBytes = _dispatcherMessage.SecondaryBodyBytes.ConvertToString().MergeJsonContent(filledContent)
                                     .ConvertToBytes();
                        else
                            _dispatcherMessage.SecondaryBodyBytes = filledContent.ConvertToBytes();

                        break;
                    case "urlencodedparamstring":
                        _dispatcherMessage.X_Www_Form_Urlencoded_Content = filledContent;

                        break;
                    case "queuerequest":
                        _dispatcherMessage.QueueRequest = filledContent.JsonDeserialize<ExternalQueueRequestModel>();
                        break;
                    case "dbrequest":
                        _dispatcherMessage.DbRequest = filledContent.JsonDeserialize<DbRequestModel>();
                        break;
                    default:
                        break;
                }
            }
            if (_dataMapping?.Headers != null)
                FillHeaders();
        }



        private List<KeyValuePair<string, string>> FillUrlEncodedParams(Dictionary<string, string> contentArray, List<KeyValuePair<string, string>> currentContent, bool merge)
        {
            if (!merge)
                currentContent = new List<KeyValuePair<string, string>>();
            else
                currentContent.RemoveAll(a => contentArray.Keys.Contains(a.Key));

            foreach (var param in contentArray)
                currentContent.Add(new KeyValuePair<string, string>(param.Key, _requestManager.CallGlobalFunction("FillContent", param.Value).Result.response.ToSafeString()));

            return currentContent;
        }



        private void FillHeaders()
        {
            foreach (var item in _dataMapping.Headers)
                if (_dataMapping.MappingArea != "ResponseBody")
                    if (_dispatcherMessage.RequestHeaders.Any(a => a.Key.ToLower() == item.Key.ToLower()))
                        _dispatcherMessage.RequestHeaders[item.Key] = new string[] { _dispatcherMessage.ApiProps[item.Key].ToString() };
                    else
                        _dispatcherMessage.RequestHeaders.TryAdd(item.Key, new string[] { _dispatcherMessage.ApiProps[item.Key].ToString() });
                else if (_dispatcherMessage.ResponseHeaders.Any(a => a.Key.ToLower() == item.Key.ToLower()))
                    _dispatcherMessage.ResponseHeaders[item.Key] = new string[] { _dispatcherMessage.ApiProps[item.Key].ToString() };
                else
                    _dispatcherMessage.ResponseHeaders.TryAdd(item.Key, new string[] { _dispatcherMessage.ApiProps[item.Key].ToString() });
        }
    }
}
