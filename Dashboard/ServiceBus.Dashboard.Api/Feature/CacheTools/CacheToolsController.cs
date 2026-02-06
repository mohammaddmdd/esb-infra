using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Dashboard.Feature.Deployment;
using ServiceBus.ApiGateway.Infra.Cache.JsonConverterStrategies;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.Dashboard.Api.Helpers;
using ServiceBus.Dashboard.Api.SharedModel.Feature.CacheTools.Models;
using ServiceBus.Dashboard.Core.Business.Services;
using ServiceBus.ORMProvider.Interfaces;
using System.Data;
using System.Net;
using System.Text.RegularExpressions;
using static ServiceBus.Dashboard.Api.SharedModel.Feature.CacheTools.Models.CacheToolModels;

namespace ServiceBus.Dashboard.Api.Feature.CacheTools
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class CacheToolsController : DashboardApiController
	{
		private readonly IInfraCacheService cacheService;
		private readonly IRequestCacheService requestService;
		private readonly BaseContext context;
		private const string _redis = "Redis";
		private const string _database = "Database";
		//private readonly IDataBaseEngineHandler _dataBaseEngineHandler;
		private readonly IConfiguration _configuration;

		public CacheToolsController(
			ILogger<CacheToolsController> logger,
			IInfraCacheService cacheService,
			IRequestCacheService requestService,
			IHttpContextAccessor httpContextAccessor,
			IRoleService roleService,
			ICurrentUser currentUser,
			DeploymentOption deploymentOption,
			//IDataBaseEngineHandler dataBaseEngineHandler,
			IConfiguration configuration,
			BaseContext context) : base(logger, httpContextAccessor, roleService, currentUser, deploymentOption)
		{
			this.cacheService = cacheService;
			this.requestService = requestService;
			this.context = context;
			//_dataBaseEngineHandler = dataBaseEngineHandler;
			_configuration = configuration;
		}


		[HttpPost, Route("GetKeysByPattern")]
		[ProducesResponseType(typeof(KeysAndDataResult), StatusCodes.Status200OK)]
		public async Task<KeysAndDataResult> GetKeysByPattern([FromBody] CacheToolModels.GetKeysByPatternInputModel inputModel, [FromHeader] string dashboardVersion)
		{
			CheckDeploymentAccess(dashboardVersion);

			var result = new KeysAndDataResult();
			if (inputModel.RedisType == RedisType.Infra)
			{
				var keys = await cacheService.ExecuteAsync(inputModel.Pattern);
				result.Keys = keys;
				result.KeyWithData = new List<KeyWithData>();

				if (inputModel.IsFetchData)
					foreach (var item in keys)
						await AddDataToItem(result, item, _redis, inputModel.RedisType);
				else
					result.KeyWithData.AddRange(keys.Select(key => new KeyWithData { Key = key, InsertDate = null, Value = null, ProviderType = _redis }));

			}
			else if (inputModel.RedisType == RedisType.Service_Redis)
			{
				var keys = await requestService.ExecuteAsync(inputModel.Pattern);
				result.Keys = keys;
				result.KeyWithData = new List<KeyWithData>();

				if (inputModel.IsFetchData)
					foreach (var item in keys)
						await AddDataToItem(result, item, _redis, inputModel.RedisType);
				else
					result.KeyWithData.AddRange(keys.Select(key => new KeyWithData { Key = key, InsertDate = null, Value = null, ProviderType = _redis }));
			}
			else if (inputModel.RedisType == RedisType.Service_Db)
			{
				//var requestCaches = await context.RequestCaches.Where(s => inputModel.Pattern != null ? s.CacheKey.Contains(inputModel.Pattern.Replace("*", string.Empty)) : s.CacheKey != null).ToListAsync();
				var requestCaches = await context.RequestCaches
					.Where(s => inputModel.Pattern != null ? s.CacheKey.Contains(inputModel.Pattern.Replace("*", string.Empty)) : s.CacheKey != null)
					.GroupBy(s => s.CacheKey)
					.Select(s => s.First())
					.ToListAsync();

				result.Keys = new List<string>(requestCaches.Select(s => s.CacheKey));
				result.KeyWithData = new List<KeyWithData>();

				if (inputModel.IsFetchData)
					foreach (var item in requestCaches)
					{
						result.KeyWithData.Add(new KeyWithData
						{
							Key = item.CacheKey,
							Value = new
							{
								RequestId = item.RequestId,
								Content_Type = item.ContentType,
								Headers = item.ResponsHeader,
								Response = item.ResponseBody,
								StatusCode = (HttpStatusCode)item.HttpStatusCode,
								ExpireDateTime = item.ExpireDateTime
							}.ToJson(),
							InsertDate = item.CreatedAt,
							ProviderType = _database
						});
					}
				else
					result.KeyWithData.AddRange(result.Keys.Select(key => new KeyWithData { Key = key, InsertDate = null, Value = null, ProviderType = _database }));
			}

			return result;
		}

		[HttpDelete, Route("DeleteExpireRequestCaches")]
		[ProducesResponseType(StatusCodes.Status200OK)]
		public async Task DeleteExpireRequestCaches()
		{
			var deleteRecords = await context.RequestCaches.Where(s => s.ExpireDateTime < DateTime.Now).ExecuteDeleteAsync();

			//var dbType = _configuration.GetSection("ConnectionStrings").GetValue<string>("DbType");
			//if (dbType.ToUpper() == "ORACLE")
			//{
			//    var command = BuildRemoveStateCommand(null, dbType, false);
			//    var res = await _dataBaseEngineHandler.ComputeAsync(command);
			//}
			//else if (dbType.ToUpper() == "SQL")
			//{
			//    var requestCaches = context.RequestCaches.Where(s => s.ExpireDateTime < DateTime.Now).ToList();
			//    if (requestCaches.Count > 0)
			//    {
			//        context.RequestCaches.RemoveRange(requestCaches);
			//        await context.SaveChangesAsync(true);
			//    }
			//}
		}

		private async Task AddDataToItem(KeysAndDataResult result, string item, string providerType, RedisType redisType)
		{
			try
			{
				string dataValue = string.Empty;
				if (redisType == RedisType.Infra)
					dataValue = await cacheService.GetStringByAnyType(item);
				else if (redisType == RedisType.Service_Redis)
					dataValue = await requestService.GetStringByAnyType(item);

				var baseModel = GetBaseModel(dataValue);
				result.KeyWithData.Add(new KeyWithData
				{
					Key = item,
					Value = dataValue,
					InsertDate = baseModel?.InsertDate,
					ProviderType = providerType
				});
			}
			catch (System.Exception ex)
			{

			}

		}

		private static BaseRedisInputModel GetBaseModel(string dataValue)
		{
			try
			{
				return dataValue == null ? new BaseRedisInputModel { InsertDate = null } : JsonConvert.DeserializeObject<BaseRedisInputModel>(dataValue);
			}
			catch
			{
				return new BaseRedisInputModel { InsertDate = null };
			}
		}


		[HttpPost, Route("DelKeys")]
		[ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
		public async Task<IEnumerable<string>> DelKeys([FromBody] DelKeyModel delKeyModel, [FromHeader] string dashboardVersion)
		{
			CheckDeploymentAccess(dashboardVersion);

			if (!(delKeyModel.RedisType == RedisType.Infra || delKeyModel.RedisType == RedisType.Service_Db || delKeyModel.RedisType == RedisType.Service_Redis))
				return new List<string>();

			if (delKeyModel.keys == null || delKeyModel.keys.Count() == 0)
				return new List<string>();

			if (delKeyModel.RedisType == RedisType.Infra)
				return await DeleteFromInfraCache(delKeyModel.keys);

			var deleteRecords = await context.RequestCaches.Where(r => delKeyModel.keys.Contains(r.CacheKey)).ExecuteDeleteAsync();

			List<string> deletedKeys = new List<string>();
			if (delKeyModel.RedisType == RedisType.Service_Redis)
				deletedKeys = await DeleteFromServiceCache(delKeyModel.keys);
			return deletedKeys;

			//    if(delKeyModel.RedisType == RedisType.Service_Db)
			//    { 
			//        var dbType = _configuration.GetSection("ConnectionStrings").GetValue<string>("DbType");
			//        if (dbType.ToUpper() == "ORACLE")
			//        {
			//            var f = await context.RequestCaches.Where(t => delKeyModel.keys.Contains(t.CacheKey)).ExecuteDeleteAsync();

			//            //var lst = new List<object>();
			//            //lst.Add(new { CacheKey = item });

			//            //var command = BuildRemoveStateCommand(lst, dbType, true);
			//            //var res = await _dataBaseEngineHandler.ComputeAsync(command);
			//        }
			//        else if (dbType.ToUpper() == "SQL")
			//        {
			//            var f = await context.RequestCaches.Where(t => delKeyModel.keys.Contains(t.CacheKey)).ExecuteDeleteAsync();

			//            //var requestCaches = context.RequestCaches.Where(s => s.CacheKey == item).ToList();
			//            //if (requestCaches.Count > 0)
			//            //{
			//            //    context.RequestCaches.RemoveRange(requestCaches);
			//            //    await context.SaveChangesAsync(true);//todo :ask
			//            //}
			//        }
			//    }


		}

		private async Task<IEnumerable<string>> DeleteFromInfraCache(IEnumerable<string> keys)
		{
			List<string> deletedKeys = new List<string>();
			foreach (var item in keys)
				if (await cacheService.DeleteKey(item))
					deletedKeys.Add(item);

			return deletedKeys;
		}

		private async Task<List<string>> DeleteFromServiceCache(IEnumerable<string> keys)
		{
			List<string> deletedKeys = new List<string>();
			foreach (var item in keys)
				if (await requestService.DeleteKey(item))
					deletedKeys.Add(item);

			return deletedKeys;
		}

		private DbRequestModel BuildRemoveStateCommand(List<object> paramList, string dbType, bool isRemoveSelected)
		{
			return new DbRequestModel(
			   null,
			   dbType,
			   OrmType.Dapper.ToString(),
			   "ESBDB",
			   CommandType.Text,
			   DbCommandOperator.ExecuteAsyncList.ToString(),
			   GetBuildRemoveStateCommandText(dbType, isRemoveSelected),
			   120,
			   null,
			   null,
			   null,
			   2,
			   useSingletonConnection: true,
			   paramList
			);
		}

		private string GetBuildRemoveStateCommandText(string dbKind, bool isRemoveSelected)
		{
			if (isRemoveSelected)
				return
				  $@"DELETE FROM dbo.requestcaches
                       WHERE CacheKey = :CacheKey";
			else
				return
				$@"DELETE from dbo.requestcaches 
                        where ExpireDateTime < CURRENT_DATE";
		}

		[HttpPost, Route("GetRecordedStepData")]
		[ProducesResponseType(typeof(GetRecordedStepDataResult), StatusCodes.Status200OK)]
		public async Task<GetRecordedStepDataResult> GetRecordedStepData([FromBody] GetRecordedStepDataDto model)
		{
			var dataBaseName = model.DataBaseName.ToLowerInvariant();
			if (string.IsNullOrWhiteSpace(dataBaseName))
				return new GetRecordedStepDataResult(model.RequestId, model.Path, null, $"Requested data is not valid.");

			try
			{
				var extractRecordedData = await ExtractRecordedDataFromRequestedDataBase(dataBaseName, model.RequestId, model.Path);
				if (string.IsNullOrWhiteSpace(extractRecordedData))
					throw new Exception("No match DataValue was found by requested RequestId");

				var responseData = CalculateResponseData(model.RequestId, model.Path, extractRecordedData);
				if (string.IsNullOrWhiteSpace(responseData))
					throw new Exception("No match DataValue was found by requested Path");

				return new GetRecordedStepDataResult(model.RequestId, model.Path, responseData, null);
			}
			catch (Exception ex)
			{
				return new GetRecordedStepDataResult(model.RequestId, model.Path, null, $"Error retrieving data: {ex.Message}");
			}
		}

		private async Task<string> ExtractRecordedDataFromRequestedDataBase(string dataBaseName, string requestId, string path)
		{
			var recordedData = string.Empty;

			switch (dataBaseName)
			{
				case "redis":
					recordedData = await GetRecordedDataValueFromRedis(requestId, path);
					break;

				// Future destinations can be added here

				default:
					throw new Exception("There is not any supporting data base with requested DataBaseName");
			}

			return recordedData;
		}

		private async Task<string> GetRecordedDataValueFromRedis(string requestId, string path)
		{
			var redisKey = CacheKeys.RecordModuleApiStepData(requestId);

			//Get Exsiting keys 
			List<string> keys = await cacheService.ExecuteAsync(redisKey);
			if (keys == null || !keys.Any())
				throw new Exception("There is not any Matched RedisKey with requested RequestId.");
			if (keys.Count() > 1)
				throw new Exception($"Requested RequestId is matched with more than one RedisKey. Existing RedisKey Count is {keys.Count()}");

			//Get data from redis by found RedisKey
			return await cacheService.GetStringByAnyType(keys.FirstOrDefault());
		}

		private string CalculateResponseData(string requestId, string path, string recordedData)
		{
			// Deserialize RecordedData to expected object
			var items = JsonConvert.DeserializeObject<List<(string Key, string Value)>>(
				recordedData,
				new JsonSerializerSettings { Converters = { new TupleListConverter() } });

			//Return all of request's recorded datas
			if (string.IsNullOrWhiteSpace(path))
				return items.ToJson();

			var targetObjectName = ExtractObjectNameFromRequestedPath(path);
			if (string.IsNullOrWhiteSpace(targetObjectName))
				throw new Exception("Your requested Path is not match with expected pattern.");

			//The requested Path has target object name 
			if (RecordStepDataModel.Contains(targetObjectName))
			{
				path = RemoveObjectNameFromRequestedPath(path, targetObjectName);
			}
			else
			{
				targetObjectName = string.Empty;
			}

			//Entered path is looking for duplicate paths 
			if (HasRequestedPathAnyIndexNumber(path, out var pathWithoutIndex, out var indexNumber))
				return FindDuplicatedPathDataByIndex(pathWithoutIndex, indexNumber, items, targetObjectName);

			else
				return FindDataFromRecordedDataByRequestedPath(items, path);
		}

		private string FindDataFromRecordedDataByRequestedPath(List<(string Key, string Value)> items,
			string path,
			string targetObjectName = "")
		{
			var results = items
					.Where(p => p.Key.Equals(path))
					.Select(p => p.Value)
					.ToList();

			if (results == null || !results.Any())
				throw new Exception("No match RecordedDataPath was found by requested Path.");

			if (results.Count() > 1)
				throw new Exception($"There is more than one RecordedDataPath found by your requested Path. Existing RecordedDataPath by requested Path Count is {results.Count()}");

			if (string.IsNullOrWhiteSpace(targetObjectName))
				return results.FirstOrDefault();

			return FindRequestedObjectValueFromRecordedData(targetObjectName, results.FirstOrDefault());
		}

		private string FindDuplicatedPathDataByIndex(string basePath,
			int index,
			List<(string Key, string Value)> deserializedData,
			string targetObjectName = "")
		{
			//ToDo : Maybe this ia a statement that cause finding paths with containing path
			var duplicatedItems = deserializedData
				.Where(p => p.Key.Equals(basePath))
				.ToList();

			if (duplicatedItems == null || !duplicatedItems.Any())
				throw new Exception("No match RecordedDataPath was found by requested Path.");
			if (index < 0 || index > duplicatedItems.Count)
				throw new Exception("Requested Index is not valid.");
			if (string.IsNullOrWhiteSpace(targetObjectName))
				return duplicatedItems[index].Value;

			return FindRequestedObjectValueFromRecordedData(targetObjectName, duplicatedItems[index].Value);
		}

		private bool HasRequestedPathAnyIndexNumber(string path, out string basePath, out int index)
		{
			// Initialize out parameters
			basePath = path;
			index = -1;

			// Regex pattern to match [number] in path segments
			var pattern = @"^(.*?)(\[(\d+)\])(.*)$";
			var match = Regex.Match(path, pattern);

			if (!match.Success)
				return false;

			// Set out parameters
			basePath = match.Groups[1].Value + match.Groups[4].Value;
			index = int.Parse(match.Groups[3].Value);

			return index >= 0 ? true : false;
		}

		public static string ExtractObjectNameFromRequestedPath(string fullName)
		{
			int lastDotIndex = fullName.LastIndexOf('.');
			return lastDotIndex >= 0 && lastDotIndex < fullName.Length - 1
				? fullName.Substring(lastDotIndex + 1)
				: fullName;
		}

		public static string RemoveObjectNameFromRequestedPath(string path, string objectName)
		{
			if (string.IsNullOrEmpty(path) || string.IsNullOrEmpty(objectName))
				return path;

			// Check if the original string actually ends with the extracted part
			if (!path.EndsWith(objectName))
				return path;

			// Find the position where the extracted part starts
			int extractedPartStartIndex = path.LastIndexOf(objectName);

			// If the extracted part is at the very end
			if (extractedPartStartIndex == path.Length - objectName.Length)
			{
				// Now find the last dot before the extracted part
				int lastDotIndex = path.LastIndexOf('.', extractedPartStartIndex - 1);

				if (lastDotIndex != -1)
					return path.Substring(0, lastDotIndex);
				else
					// If there's no dot before the extracted part, return empty or handle accordingly
					return string.Empty;
			}

			return path;
		}

		private string FindRequestedObjectValueFromRecordedData(string objectName,
			string recordedData)
		{
			// Deserialize RecordedData to RecordStepDataModel
			var recordStepDataModel = JsonConvert.DeserializeObject<RecordStepDataModel>(recordedData);

			var resultValue = recordStepDataModel.GetPropertyValueAsJson(objectName);
			return !string.IsNullOrEmpty(resultValue) ? resultValue : null;
		}
	}
}


