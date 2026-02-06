using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.RequestHandler
{
	public class RequestCacheHandler : IRequestCacheHandler
	{
		private readonly IRequestManager _requestManager;
		private readonly ILogger _logger;
		public RequestCacheHandler(IRequestManager requestManager, ILogger<RequestCacheHandler> logger)
		{
			_requestManager = requestManager;
			_logger = logger;
		}

		public async Task<RequestCacheKeys> CalculateCacheKey(RequestResponseModel requestResponse)
		{
			_logger.LogDebug("CalculateCacheKey.");

			var res = new RequestCacheKeys();
			var esbKeyPattern = string.Empty;
			if (Enum.TryParse(requestResponse.RequestHeaders.FirstOrDefault(f => f.Key == "UseCache").Value?.FirstOrDefault(), out UseCache useCache))
			{
				var clientCacheKey = requestResponse.RequestHeaders.FirstOrDefault(f => f.Key == "CacheKey").Value?.FirstOrDefault();
				var clientExpireTime = requestResponse.RequestHeaders.FirstOrDefault(f => f.Key == "ExpireTime").Value?.FirstOrDefault();
				var acceptResponse = requestResponse.RequestHeaders.FirstOrDefault(f => f.Key == "AcceptResponse").Value?.FirstOrDefault();

				var key = string.Empty;

				if (!string.IsNullOrWhiteSpace(clientCacheKey) && clientCacheKey.Length <= 500)
					key = CacheKeys.GenerateCacheItemKey($"Client({requestResponse.Client.Id})", clientCacheKey);

				if (string.IsNullOrWhiteSpace(key))
				{
					esbKeyPattern = GenerateEsbPattern(requestResponse);

					if (!string.IsNullOrWhiteSpace(esbKeyPattern))
					{
						key = CacheKeys.GenerateCacheItemKey($"CacheId({requestResponse.Module.RequestModuleApi.CacheId})", esbKeyPattern);
						clientExpireTime = requestResponse.Module.RequestModuleApi.CacheExpireTime;
						acceptResponse = requestResponse.Module.RequestModuleApi.CacheValidResponse;
					}
				}

				res.ClientKeys = new RequestcacheKeyItem
				{
					UseCache = useCache,
					Key = key,
					ExpireTime = string.IsNullOrWhiteSpace(clientExpireTime) ? requestResponse.Module.RequestModuleApi.CacheExpireTime : clientExpireTime,
					AcceptResponse = string.IsNullOrWhiteSpace(acceptResponse) ? requestResponse.Module.RequestModuleApi.CacheValidResponse : acceptResponse
				};
			}

			if (string.IsNullOrWhiteSpace(esbKeyPattern))
				esbKeyPattern = GenerateEsbPattern(requestResponse);

			res.EsbKeys = new RequestcacheKeyItem
			{
				UseCache = UseCache.WithCache,
				Key = !string.IsNullOrWhiteSpace(esbKeyPattern) ? CacheKeys.GenerateCacheItemKey($"CacheId({requestResponse.Module.RequestModuleApi.CacheId})", esbKeyPattern) : null,
				ExpireTime = requestResponse.Module.RequestModuleApi.CacheExpireTime,
				AcceptResponse = requestResponse.Module.RequestModuleApi.CacheValidResponse
			};

			return res;
		}

		public async Task<bool> GetCacheRequest(RequestResponseModel requestResponse, RequestCacheKeys keys)
		{
			_logger.LogDebug("GetCacheRequest.");

			var res = false;

			string cacheKey;
			if (keys.ClientKeys != null)
				cacheKey = keys.ClientKeys.Key;
			else
				cacheKey = keys.EsbKeys.Key;

			var esbCacheItem = await _requestManager.GetCachedRequest(cacheKey);
			if (esbCacheItem != null)
			{
				ResponseMessage responseMessage = ResponseMessage.Set(esbCacheItem.Response, esbCacheItem.Content_Type, (int)esbCacheItem.StatusCode, esbCacheItem.Headers);
				responseMessage.Headers.Add("CacheDateTime", new string[] { GetLongPersianDate(esbCacheItem.CacheDateTime) });
				requestResponse.EsbResponseMessage = responseMessage;
				res = true;
			}

			return res;
		}

		public async Task SetCacheResponse(RequestResponseModel requestResponse, RequestCacheKeys keys)
		{
			_logger.LogDebug("SetCacheResponse Start.");

			var needStoreEsbCache = false;

			if (keys.ClientKeys == null || keys.ClientKeys.Key != keys.EsbKeys.Key)
				needStoreEsbCache = true;

			if (!string.IsNullOrWhiteSpace(requestResponse.ResponseBody))
			{
				if (keys.ClientKeys != null && CheckValidResponse(keys.ClientKeys.AcceptResponse, requestResponse.EsbResponseMessage.Content, requestResponse.EsbResponseMessage.HttpStatusCode))
				{
					var esbCacheItemModel = EsbCacheItemModel.Create(requestResponse, ConvertExpTimePatternToTimeSpan(keys.ClientKeys.ExpireTime ?? requestResponse.Module.RequestModuleApi.CacheExpireTime), keys.ClientKeys.Key, needStoreEsbCache);
					await _requestManager.SetRequestCache(esbCacheItemModel);
					requestResponse.EsbCacheItemModel.Add(esbCacheItemModel);
				}

				if (needStoreEsbCache && keys.EsbKeys.Key != null && CheckValidResponse(keys.EsbKeys.AcceptResponse, requestResponse.EsbResponseMessage.Content, requestResponse.EsbResponseMessage.HttpStatusCode))
				{
					var esbCacheItemModel = EsbCacheItemModel.Create(requestResponse, ConvertExpTimePatternToTimeSpan(keys.EsbKeys.ExpireTime ?? requestResponse.Module.RequestModuleApi.CacheExpireTime), keys.EsbKeys.Key, false);
					await _requestManager.SetRequestCache(esbCacheItemModel);
					requestResponse.EsbCacheItemModel.Add(esbCacheItemModel);
				}
			}

			_logger.LogDebug("SetCacheResponse End.");
		}

		public async Task CacheRequestNotFound(RequestResponseModel requestResponse)
		{
			var message = await _requestManager.GetResultMessageByRsCode(1122);
			ResponseMessage responseMessage = ResponseMessage.Set(SetUnsuccessfulResult(message.FaMessage, message.RsCode), "application/json", (int)HttpStatusCode.OK, null);
			requestResponse.EsbResponseMessage = responseMessage;
		}

		private string GenerateEsbPattern(RequestResponseModel requestResponse)
		{
			try
			{
				var strBody = string.Empty;

				var apiCacheItems = requestResponse.Module.RequestModuleApi.ModuleApiCacheItems.Select(s => s.InputSelectorString).OrderBy(q => q).ToList();
				strBody = requestResponse.RequestBodyBytes.ConvertToString();
				var objSerialize = JsonXmlPathReaderHelper.GetValueByListSelectorFromJson(strBody, apiCacheItems);

				return string.Join("#", objSerialize.Where(m => !string.IsNullOrWhiteSpace(m.Key) && !string.IsNullOrWhiteSpace(m.Value.ToSafeString())).Select(a => a.Key + "-" + a.Value));
			}
			catch (Exception ex)
			{
				_logger.LogWarning($"Not found ModuleApiCacheItem for ModuleApiId:({requestResponse.Module.RequestModuleApi.Id})");
				return null;
			}
		}

		private bool CheckValidResponse(string pattern, string response, int httpStatusCode)
		{
			try
			{
				_logger.LogInformation($"CacheValidResponse. pattern is:{pattern}");

				var normalizedPattrn = pattern.Trim().Replace("(", "{{param}}")
					.Replace(")", "{{param}}")
					.Replace("||", "{{param}}")
					.Replace("&&", "{{param}}");

				var items = normalizedPattrn
				.Split(new string[] { "{{param}}" }, StringSplitOptions.RemoveEmptyEntries)
				.Select(a => new
				{
					item = a,
					res = a.ToLower().Contains("httpstatuscode")
							? a.ToLower().Replace("httpstatuscode:", "").Contains(httpStatusCode.ToString())
							: response.Replace(" ", "").Contains(a.Replace(" ", ""))
				});

				pattern = items.Aggregate(pattern, (current, item) => current.Replace(item.item, item.res.ToString()));

				pattern = pattern.Replace("&&", " And ").Replace("||", " Or ");

				var dt = new DataTable();
				var res = (bool)dt.Compute(pattern, "");
				if (!res)
					_logger.LogInformation("CacheValidResponse is false.");

				return res;
			}
			catch (Exception ex)
			{
				throw ServiceBusServerException.ErrorInCacheValidResponse($"{pattern} - {ex.Message}");
			}
		}

		private TimeSpan ConvertExpTimePatternToTimeSpan(string expireTime)
		{
			try
			{
				_logger.LogInformation($"ConvertExpTimePatternToTimeSpan. expireTime is:{expireTime}");

				var items = expireTime.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries);
				int year = 0, month = 0, week = 0, day = 0, hour = 0, minute = 0, second = 0, millisecond = 0;

				foreach (var item in items)
				{
					if (item.EndsWith("y"))
						year = Convert.ToInt32(item.Replace("y", ""));
					else if (item.EndsWith("M"))
						month = Convert.ToInt32(item.Replace("M", ""));
					else if (item.EndsWith("W"))
						week = Convert.ToInt32(item.Replace("W", ""));
					else if (item.EndsWith("d"))
						day = Convert.ToInt32(item.Replace("d", ""));
					else if (item.EndsWith("H"))
						hour = Convert.ToInt32(item.Replace("H", ""));
					else if (item.EndsWith("m"))
						minute = Convert.ToInt32(item.Replace("m", ""));
					else if (item.EndsWith("ms"))
						millisecond = Convert.ToInt32(item.Replace("ms", ""));
					else if (item.EndsWith("s"))
						second = Convert.ToInt32(item.Replace("s", ""));
				}

				return new TimeSpan((year * 365) + (month * 30) + (week * 7) + day, hour, minute, second, millisecond);
			}
			catch (Exception ex)
			{
				throw ServiceBusClientException.ErrorInSettings($"{expireTime} - {ex.Message}");
			}
		}

		private string SetUnsuccessfulResult(string message, int rsCode)
		{
			string result = new
			{
				IsSuccess = false,
				RsCode = rsCode,
				Message = message
			}.ToJson();
			return result;
		}

		private string GetLongPersianDate(DateTime date)
		{
			PersianCalendar pc = new PersianCalendar();

			string persianDate =
				pc.GetYear(date).ToString("000#") + "/" +
				pc.GetMonth(date).ToString("0#") + "/" +
				pc.GetDayOfMonth(date).ToString("0#") + " " +
				pc.GetHour(date).ToString("0#") + ":" +
				pc.GetMinute(date).ToString("0#") + ":" +
				pc.GetSecond(date).ToString("0#");

			return persianDate;
		}

	}
}
