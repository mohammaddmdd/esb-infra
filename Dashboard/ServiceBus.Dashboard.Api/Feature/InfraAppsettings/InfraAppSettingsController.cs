using Apache.NMS;
using AutoMapper;
using JsonFlatten;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Infra.Zookeeper;
using ServiceBus.Dashboard.Api.Exceptions;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment.NCU.Commands;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment.NCU.Version;
using ServiceBus.Dashboard.Api.SharedModel.Feature.InfraAppSettings.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.InfraAppSettings.Models;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using System.Configuration;
using System.Diagnostics;
using System.IO.Compression;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace ServiceBus.Dashboard.Api.Feature.InfraAppsettings
{
	[Route("api/[controller]")]
	[ApiController]
	[Authorize]
	public class InfraAppSettingsController : ControllerBase
	{
		private readonly ILogger<InfraAppSettingsController> logger;
		private readonly InfraAppSettingHandler _infraAppSettingHandler;
		private readonly IConfiguration configuration;

		public InfraAppSettingsController(
			ILogger<InfraAppSettingsController> logger,
			InfraAppSettingHandler infraAppSettingHandler,
			IConfiguration configuration)
		{
			this.logger = logger;
			_infraAppSettingHandler = infraAppSettingHandler;
			this.configuration = configuration;
		}


		//[ProducesResponseType(typeof(IEnumerable<InfraAppSettingDto>), StatusCodes.Status200OK)]
		//[HttpGet]
		//public async Task<IEnumerable<InfraAppSettingDto>> GetInfraAppSettings()
		//{

		//	var appSettings = await infraAppSettingService.GetInfraAppSettingListAsync(appName: "ESB");

		//	return mapper.Map<IEnumerable<InfraAppSettingDto>>(appSettings);
		//}


		//[ProducesResponseType(typeof(InfraAppSettingsModel), StatusCodes.Status200OK)]
		//[HttpGet("GetTreeDataList")]
		//public async Task<InfraAppSettingsModel> GetTreeDataList()
		//{
		//	var stopWatch = Stopwatch.StartNew();

		//	var infraTreeViews = new InfraAppSettingsModel();
		//	//stopWatch.Start();
		//	var appSettings = await infraAppSettingService.GetInfraAppSettingListAsync(appName: "ESB");
		//	//stopWatch.Stop();
		//	//var a = stopWatch.ElapsedMilliseconds;

		//	appSettings = appSettings
		//		.OrderBy(x => x.Path)
		//		.ThenBy(x => x.Id)
		//		.ToList();

		//	var pathList = appSettings.Select(m => new { m.Path, m.Default_Value, m.Id, m.Using_Version }).ToList();
		//	foreach (var item in pathList)
		//		ConvertToTree(item.Path, item.Default_Value, null, infraTreeViews.InfraAppSettingsTreeModels, id: item.Id, version: item.Using_Version);

		//	infraTreeViews.App_Name = "ESB";
		//	infraTreeViews.InfraAppSettingsTreeModels = infraTreeViews.InfraAppSettingsTreeModels.OrderBy(s => s.Path).ToList();
		//	return infraTreeViews;
		//}


		//[ProducesResponseType(typeof(InfraAppSettingsModel), StatusCodes.Status200OK)]
		//[HttpGet("getData/{appName}/{fromVersion}")]
		//public async Task<InfraAppSettingsModel> GetData([FromRoute] string appName, [FromRoute] string fromVersion)
		//{
		//	var from_Version = _infraAppSettingHandler.GetVersionFile(fromVersion.ToString());
		//	var infraTreeViews = new InfraAppSettingsModel();
		//	List<InfraAppSetting> appSettings = await infraAppSettingService.GetInfraAppSettingListAsync(appName.ToUpper(), from_Version);

		//	foreach (var item in appSettings.Select(m => new { m.Path, m.Default_Value, m.Id, m.Using_Version }).ToList())
		//	{
		//		ConvertToTree(item.Path, item.Default_Value, null, infraTreeViews.InfraAppSettingsTreeModels, id: item.Id, version: item.Using_Version);
		//	}
		//	infraTreeViews.App_Name = appName.ToUpper();
		//	infraTreeViews.InfraAppSettingsTreeModels = infraTreeViews.InfraAppSettingsTreeModels.OrderBy(s => s.Path).ToList();
		//	return infraTreeViews;
		//}

		//[ProducesResponseType(typeof(InfraAppSettingsModel), StatusCodes.Status200OK)]
		//[HttpGet("getDataAllVersions/{appName}")]
		//public async Task<InfraAppSettingsModel> GetDataAllVersions([FromRoute] string appName)
		//{
		//	var infraTreeViews = new InfraAppSettingsModel();
		//	var _appsettings = _infraAppSettingHandler.GetInfraDownloadAppSettings(appName, 0, 0, string.Empty);
		//	if (_appsettings == null)
		//		logger.LogError($"AppSettings {appName} is empty.");

		//	var GroupByMultipleKeysMS = _appsettings.GroupBy(x => new { x.Path })
		//					.Select(g => new
		//					{
		//						Path = g.Key.Path,
		//						Value = g.OrderByDescending(x => x.Version).FirstOrDefault().Value,
		//						Id = g.OrderByDescending(x => x.Version).FirstOrDefault().Id
		//					});

		//	foreach (var item in GroupByMultipleKeysMS.ToList())
		//	{
		//		ConvertToTree(item.Path, item.Value.ToString(), null, infraTreeViews.InfraAppSettingsTreeModels, id: item.Id);
		//	}
		//	infraTreeViews.App_Name = appName.ToUpper();
		//	infraTreeViews.InfraAppSettingsTreeModels = infraTreeViews.InfraAppSettingsTreeModels.OrderBy(s => s.Path).ToList();
		//	return infraTreeViews;
		//}


		//[ProducesResponseType(typeof(InfraAppSettingsModel), StatusCodes.Status200OK)]
		//[HttpPost("getDataBySearch")]
		//public async Task<InfraAppSettingsModel> GetDataBySearch([FromBody] FilterDataModel model)
		//{
		//	long from_Version = 0;
		//	long to_Version = 0;

		//	//if (string.IsNullOrWhiteSpace(model.Search))
		//	//    throw new Exception("لطفا فیلد جست و جو را وارد کنید!");

		//	//if (string.IsNullOrWhiteSpace(model.ToVersion) && string.IsNullOrWhiteSpace(model.FromVersion)
		//	//     && model.ToVersion != "-1" && model.FromVersion != "-1")
		//	//    to_Version = _infraAppSettingHandler.GetVersionFile(Assembly.GetExecutingAssembly()?.GetName()?.Version?.ToString());

		//	if (!string.IsNullOrWhiteSpace(model.FromVersion) && model.FromVersion != "-1")
		//		from_Version = _infraAppSettingHandler.GetVersionFile(model.FromVersion);

		//	if (!string.IsNullOrWhiteSpace(model.ToVersion) && model.ToVersion != "-1")
		//		to_Version = _infraAppSettingHandler.GetVersionFile(model.ToVersion);


		//	if (!string.IsNullOrWhiteSpace(model.ToVersion) && !string.IsNullOrWhiteSpace(model.FromVersion)
		//		&& model.ToVersion != "-1" && model.FromVersion != "-1" && to_Version < from_Version)
		//		throw new Exception("از ورژن نباید کوچکتر از تا ورژن باشد.");

		//	var infraTreeViews = new InfraAppSettingsModel();
		//	var _appsettings = _infraAppSettingHandler.GetInfraDownloadAppSettings(model.AppName.ToUpper(), from_Version, to_Version, string.Empty, model.Search?.ToLower());
		//	if (_appsettings == null)
		//		logger.LogError($"AppSettings {model.AppName}-from: {model.FromVersion}-to:{model.ToVersion} is empty.");

		//	var GroupByMultipleKeysMS = _appsettings.GroupBy(x => new { x.Path })
		//					.Select(g => new
		//					{
		//						Path = g.Key.Path,
		//						Value = g.OrderByDescending(x => x.Version).FirstOrDefault().Value,
		//						Version = g.OrderByDescending(x => x.Version).FirstOrDefault().Version,
		//						Id = g.OrderByDescending(x => x.Version).FirstOrDefault().Id
		//					});

		//	foreach (var item in GroupByMultipleKeysMS.ToList())
		//	{
		//		ConvertToTree(item.Path, item.Value.ToString(), null, infraTreeViews.InfraAppSettingsTreeModels, id: item.Id, version: item.Version);
		//	}
		//	infraTreeViews.App_Name = model.AppName.ToUpper();
		//	infraTreeViews.InfraAppSettingsTreeModels = infraTreeViews.InfraAppSettingsTreeModels.OrderBy(s => s.Path).ToList();
		//	return infraTreeViews;
		//}


		//[ProducesResponseType(typeof(InfraAppSettingsModel), StatusCodes.Status200OK)]
		//[HttpGet("downloadDataBySearch/{appName}/{key}")]
		//public async Task<FileResult> DownloadDataBySearch([FromRoute] string appName, [FromRoute] string key)
		//{
		//	long from_Version = 0;
		//	long to_Version = 0;

		//	var _appsettings = _infraAppSettingHandler.GetInfraDownloadAppSettings(appName.ToUpper(), from_Version, to_Version, string.Empty, key?.ToLower());


		//	var GroupByMultipleKeysMS = _appsettings.GroupBy(x => new { x.Path })
		//				.Select(g => new
		//				{
		//					g.Key.Path,
		//					g.OrderByDescending(x => x.Version).LastOrDefault().Value,
		//				}).ToDictionary(s => s.Path, t => t.Value);

		//	var byteArray = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(GroupByMultipleKeysMS.Unflatten(), Formatting.Indented));
		//	var stream = new MemoryStream(byteArray);
		//	stream.Position = 0;
		//	return File(stream, "text/json");

		//}

		//[ProducesResponseType(typeof(InfraAppSettingsModel), StatusCodes.Status200OK)]
		//[HttpPost("getData")]
		//public async Task<InfraAppSettingsModel> GetData([FromBody] FilterDataModel model)
		//{

		//	long from_Version = 0;
		//	long to_Version = 0;

		//	//if (string.IsNullOrWhiteSpace(model.ToVersion) && string.IsNullOrWhiteSpace(model.FromVersion)
		//	//     && model.ToVersion != "-1" && model.FromVersion != "-1")
		//	//    throw new Exception("لطفا یک ورژن را انتخاب کنید!");

		//	if (!string.IsNullOrWhiteSpace(model.FromVersion) && model.FromVersion != "-1")
		//		from_Version = _infraAppSettingHandler.GetVersionFile(model.FromVersion);

		//	if (!string.IsNullOrWhiteSpace(model.ToVersion) && model.ToVersion != "-1")
		//		to_Version = _infraAppSettingHandler.GetVersionFile(model.ToVersion);


		//	if (!string.IsNullOrWhiteSpace(model.ToVersion) && !string.IsNullOrWhiteSpace(model.FromVersion)
		//		&& model.ToVersion != "-1" && model.FromVersion != "-1" && to_Version < from_Version)
		//		throw new Exception("از ورژن نباید کوچکتر از تا ورژن باشد.");

		//	var infraTreeViews = new InfraAppSettingsModel();
		//	var _appsettings = _infraAppSettingHandler.GetInfraDownloadAppSettings(model.AppName.ToUpper(), from_Version, to_Version, string.Empty);
		//	if (_appsettings == null)
		//		logger.LogError($"AppSettings {model.AppName}-from: {model.FromVersion}-to:{model.ToVersion} is empty.");

		//	var GroupByMultipleKeysMS = _appsettings.GroupBy(x => new { x.Path })
		//					.Select(g => new
		//					{
		//						Path = g.Key.Path,
		//						Value = g.OrderByDescending(x => x.Version).FirstOrDefault().Value,
		//						Version = g.OrderByDescending(x => x.Version).FirstOrDefault().Version,
		//						Id = g.OrderByDescending(x => x.Version).FirstOrDefault().Id
		//					});

		//	foreach (var item in GroupByMultipleKeysMS.ToList())
		//	{
		//		ConvertToTree(item.Path, item.Value.ToString(), null, infraTreeViews.InfraAppSettingsTreeModels, id: item.Id, version: item.Version);
		//	}
		//	infraTreeViews.App_Name = model.AppName.ToUpper();
		//	infraTreeViews.InfraAppSettingsTreeModels = infraTreeViews.InfraAppSettingsTreeModels.OrderBy(s => s.Path).ToList();
		//	return infraTreeViews;
		//}

		//[ProducesResponseType(typeof(InfraAppSettingDto), StatusCodes.Status200OK)]
		//[HttpGet("GetInfraAppSetting/{appName}/{key}/{id}")]
		//public async Task<InfraAppSettingDto> GetInfraAppSetting([FromRoute] string appName, [FromRoute] string key, [FromRoute] Guid id)
		//{
		//	InfraAppSetting appSetting = await infraAppSettingService.GetInfraAppSettingWithDetailsAsync(appName, key, id);
		//	return mapper.Map<InfraAppSettingDto>(appSetting);
		//}

		//[HttpPost]
		//[ProducesResponseType(typeof(InfraAppSettingDto), StatusCodes.Status200OK)]
		//public async Task<InfraAppSettingDto> AddInfraAppSetting([FromBody] InfraAppSettingCreateDto command)
		//{
		//	var version = _infraAppSettingHandler.GetVersionFile(command.Using_Version.ToString());
		//	command.Using_Version = version.ToString();

		//	InfraAppSetting appSetting = mapper.Map<InfraAppSetting>(command);
		//	await infraAppSettingService.AddInfraAppSettingAsync(appSetting);
		//	return mapper.Map<InfraAppSettingDto>(appSetting);
		//}


		//[HttpPut]
		//[ProducesResponseType(typeof(InfraAppSettingDto), StatusCodes.Status200OK)]
		//public async Task<InfraAppSettingDto> UpdateInfraAppSetting([FromBody] InfraAppSettingDto command)
		//{
		//	var version = _infraAppSettingHandler.GetVersionFile(command.Using_Version.ToString());
		//	command.Using_Version = version.ToString();

		//	InfraAppSetting appSetting = mapper.Map<InfraAppSetting>(command);
		//	appSetting.Id = command.Id;
		//	InfraAppSetting appSettings = await infraAppSettingService.UpdateInfraAppSettingAsync(appSetting);
		//	return mapper.Map<InfraAppSettingDto>(appSettings);
		//}

		//[ProducesResponseType(StatusCodes.Status200OK)]
		//[HttpDelete("{InfraAppSettingId}")]
		//public async Task DeleteInfraAppSetting([FromRoute] Guid infraAppSettingId)
		//{
		//	await infraAppSettingService.DeleteInfraAppSettingAsync(infraAppSettingId);
		//}

		//[ProducesResponseType(typeof(InfraAppSettingsDto), StatusCodes.Status200OK)]
		//[HttpGet("InfraAppSettingValues/{InfraAppSettingId}")]
		//public async Task<InfraAppSettingsDto> GetInfraAppSettingValues([FromRoute] Guid infraAppSettingId)
		//{
		//	var InfraAppSettingsDto = new InfraAppSettingsDto();

		//	var infraAppSetting = await infraAppSettingService.GetInfraAppSetting(infraAppSettingId);
		//	List<InfraAppSettingValue> infraAppSettingValues = await infraAppSettingService.GetInfraAppSettingValueListAsync(infraAppSettingId);
		//	InfraAppSettingsDto.InfraAppSettingValues = mapper.Map<List<InfraAppSettingValueDto>>(infraAppSettingValues);
		//	InfraAppSettingsDto.InfraAppSetting = mapper.Map<InfraAppSettingDto>(infraAppSetting);

		//	return InfraAppSettingsDto;
		//}


		//[ProducesResponseType(typeof(List<InfraAppSettingValueUserDto>), StatusCodes.Status200OK)]
		//[HttpGet("InfraAppSettingValueUser/{node}")]
		//public async Task<List<InfraAppSettingValueUserDto>> GetInfraAppSettingValueUser([FromRoute] string node)
		//{
		//	var InfraAppSettingValueUserDto = new List<InfraAppSettingValueUserDto>();
		//	List<InfraAppSettingValueUserModel> infraAppSettingValues = await infraAppSettingService.GetInfraAppSettingValueUser(node);
		//	InfraAppSettingValueUserDto = mapper.Map<List<InfraAppSettingValueUserDto>>(infraAppSettingValues);

		//	return InfraAppSettingValueUserDto;
		//}

		//[ProducesResponseType(typeof(InfraAppSettingValueDto), StatusCodes.Status200OK)]
		//[HttpGet("{infraAppSettingValueId}/")]
		//public async Task<InfraAppSettingValueDto> GetInfraAppSettingValueDetails([FromRoute] Guid infraAppSettingValueId)
		//{
		//	InfraAppSettingValue moduleApiAppSettings = await infraAppSettingService.GetInfraAppSettingValueWithDetailsAsync(infraAppSettingValueId);
		//	return mapper.Map<InfraAppSettingValueDto>(moduleApiAppSettings);
		//}

		//[HttpPost("InfraAppSettingValue/{InfraAppSettingId}")]
		//[ProducesResponseType(StatusCodes.Status200OK)]
		//public async Task AddInfraAppSettingValue([FromRoute] Guid InfraAppSettingId, [FromBody] InfraAppSettingValueDto command)
		//{
		//	InfraAppSettingValue infraAppSettingValue = mapper.Map<InfraAppSettingValue>(command);
		//	await infraAppSettingService.AddInfraAppSettingValueAsync(InfraAppSettingId, infraAppSettingValue);
		//}

		//[HttpPut("InfraAppSettingValue")]
		//[ProducesResponseType(StatusCodes.Status200OK)]
		//public async Task UpdateInfraAppSettingValue([FromBody] InfraAppSettingValueDto command)
		//{
		//	InfraAppSettingValue infraAppSettingValue = mapper.Map<InfraAppSettingValue>(command);
		//	await infraAppSettingService.UpdateInfraAppSettingValueAsync(infraAppSettingValue);
		//}

		//[ProducesResponseType(StatusCodes.Status200OK)]
		//[HttpDelete("{infraAppSettingId}/InfraAppSettingValues/{infraAppSettingValueId}")]
		//public async Task DeleteInfraAppSettingValue([FromRoute] Guid infraAppSettingId, [FromRoute] Guid infraAppSettingValueId)
		//{
		//	await infraAppSettingService.DeleteInfraAppSettingValueAsync(infraAppSettingId, infraAppSettingValueId);
		//}

		//[ProducesResponseType(StatusCodes.Status200OK)]
		//[HttpDelete("InfraAppSettingValues/{infraAppSettingValueId}")]
		//public async Task DeleteInfraAppSettingValue([FromRoute] Guid infraAppSettingValueId)
		//{
		//	await infraAppSettingService.DeleteInfraAppSettingValueAsync(infraAppSettingValueId);
		//}

		//[HttpGet("{appName}/{usingVersion}/{nodeKey}/downloadAppsettingFile")]
		//[ProducesResponseType(StatusCodes.Status200OK)]
		//public async Task<FileResult> DownloadAppsettingFile([FromRoute] string appName, [FromRoute] string usingVersion, [FromRoute] string nodeKey)
		//{
		//	var _appsettings = _infraAppSettingHandler.GetInfraAppSettings(appName.ToUpper(), usingVersion, nodeKey, _env.IsDevelopment());
		//	if (_appsettings == null)
		//	{
		//		logger.LogError($"AppSettings {appName}-{usingVersion} is empty.");
		//		throw new ExceptionHandler(HttpStatusCode.BadRequest, $"AppSettings {appName}-{usingVersion} is empty.");
		//	}

		//	var byteArray = Encoding.UTF8.GetBytes(_appsettings.ToString());
		//	var stream = new MemoryStream(byteArray);
		//	stream.Position = 0;
		//	return File(stream, "text/json");
		//}

		//[HttpGet("{appName}/{usingVersion}/{nodeKey}/downloadAppsettingZipFile")]
		//[ProducesResponseType(StatusCodes.Status200OK)]
		//public async Task<FileResult> DownloadAppsettingZipFile([FromRoute] string appName, [FromRoute] string usingVersion, [FromRoute] string nodeKey)
		//{
		//	var _appsettings = _infraAppSettingHandler.GetInfraDownloadAppSettings(appName.ToUpper(), usingVersion, nodeKey);
		//	if (_appsettings == null)
		//	{
		//		logger.LogError($"AppSettings {appName}-{usingVersion} is empty.");
		//		throw new ExceptionHandler(HttpStatusCode.BadRequest, $"AppSettings {appName}-{usingVersion} is empty.");
		//	}
		//	var results = _appsettings.GroupBy(p => p.Version,
		//									   (key, g) => new { Version = key, KeyValues = g.ToDictionary(s => s.Path, v => v.Value).Unflatten().ToString() });

		//	var zipName = $"InfraAppSettings-{DateTime.Now.ToString("yyyy_MM_dd-HH_mm_ss")}.zip";
		//	using (MemoryStream ms = new MemoryStream())
		//	{
		//		using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
		//		{
		//			results.ToList().ForEach(file =>
		//			{
		//				var entry = zip.CreateEntry($"{appName}-{file.Version}.json");
		//				using (var fileStream = new MemoryStream(Encoding.UTF8.GetBytes(file.KeyValues.ToString())))
		//				using (var entryStream = entry.Open())
		//				{
		//					fileStream.CopyTo(entryStream);
		//				}
		//			});
		//		}
		//		return File(ms.ToArray(), "application/zip", zipName);
		//	}
		//}

		//[HttpPost("Get-AppSettings")]
		//[ProducesResponseType(StatusCodes.Status200OK)]
		//public async Task<List<InfraAppSettingsResponse>> GetAppSettings([FromBody] InfraAppSettingsRequest models)
		//{
		//	var response = new List<InfraAppSettingsResponse>();
		//	foreach (var item in models.AppNames)
		//	{
		//		var dic = new Dictionary<string, object>();
		//		var _appsettings = _infraAppSettingHandler.GetInfraDownloadAppSettings(item.ToUpper(), models.Version, string.Empty);
		//		if (_appsettings == null)
		//		{
		//			logger.LogError($"AppSettings {item}-{models.Version} is empty.");
		//			continue;
		//		}

		//		var GroupByMultipleKeysMS = _appsettings.GroupBy(x => new { x.Path })
		//						.Select(g => new
		//						{
		//							Path = g.Key.Path,
		//							Value = g.OrderByDescending(x => x.Version).FirstOrDefault().Value
		//						});
		//		GroupByMultipleKeysMS.ToList().ForEach(m => dic.Add(m.Path, m.Value));
		//		response.Add(new InfraAppSettingsResponse { AppName = item, KeyValues = dic });
		//	}

		//	return response;
		//}

		//[HttpPost("Get-AppSetting")]
		//[ProducesResponseType(StatusCodes.Status200OK)]
		//public async Task<InfraAppSettingsResponse> GetAppSetting([FromBody] InfraAppSettingsSingleRequest models)
		//{
		//	var response = new InfraAppSettingsResponse();
		//	var _appsettings = _infraAppSettingHandler.GetInfraAppSettingForVersion(models.AppName.ToUpper(), models.Node);
		//	if (_appsettings == null)
		//	{
		//		logger.LogError($"AppSettings {models.AppName}-{models.Node} is empty.");
		//		throw new ExceptionHandler(HttpStatusCode.BadRequest, $"AppSettings {models.AppName}-{models.Node} is empty.");
		//	}

		//	var GroupByMultipleKeysMS = _appsettings.GroupBy(x => new { x.Path })
		//					  .Select(g => new
		//					  {
		//						  g.Key.Path,
		//						  g.OrderByDescending(x => x.Version).LastOrDefault().Value,
		//					  }).ToDictionary(s => s.Path, t => t.Value);

		//	response.AppName = models.AppName;
		//	response.KeyValues = GroupByMultipleKeysMS;

		//	return response;
		//}

		//[HttpPost("Get-AppSetting-Compare")]
		//[ProducesResponseType(StatusCodes.Status200OK)]
		//public async Task<List<InfraAppSettingsResponseModel>> GetAppSettingCompare([FromBody] InfraAppSettingsComapre model)
		//{
		//	var bankVersoin = await context.BankVersions.Where(s => s.Bank_Name == model.Environment).MaxAsync(s => s.Using_Version);
		//	var to_Version = _infraAppSettingHandler.GetVersionFile(model.Version);
		//	return _infraAppSettingHandler.GetAppSettingsCompare(model.AppName.ToUpper(), bankVersoin, to_Version, model.Environment);
		//	//return await infraAppSettingService.GetInfraAppSettingCompareAsync(model.AppName.ToUpper(), to_Version, model.Environment);
		//}

		//[HttpPost("Update-AppSetting-Compare")]
		//[ProducesResponseType(StatusCodes.Status200OK)]
		//public async Task UpdateAppSettingCompare([FromBody] InfraAppSettingsUpdateComapre model)
		//{
		//	await infraAppSettingService.UpdateInfraAppSettingCompareAsync(model.InfraAppSettingId, model.Environment, model.NodeKey, model.Value);
		//}

		//[HttpPut("Update-AppSetting")]
		//[ProducesResponseType(StatusCodes.Status200OK)]
		//public async Task UpdateAppSetting(UpdateInfraAppSetting command)
		//{
		//	var version = _infraAppSettingHandler.GetVersionFile(_nodeControlManager.GetNodeInfo().appVersion);
		//	await infraAppSettingService.UpdateAppSettingAsync(command, version);
		//}

		//[HttpPut("{appName}/{usingVersion}/uploadAppsettingFile")]
		//[ProducesResponseType(StatusCodes.Status200OK)]
		//public async Task UploadAppsettingFile([FromRoute] string appName, [FromRoute] string usingVersion, [FromForm] UploadFileCommand command)
		//{
		//	string fileString = string.Empty;
		//	using (StreamReader streamReader = new StreamReader(command.file.OpenReadStream()))
		//	{
		//		fileString = await streamReader.ReadToEndAsync();
		//	}
		//	await infraAppSettingService.UploadAsync(appName, usingVersion, fileString);
		//}

		//[ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
		//[HttpPost("EncryptRsa")]
		//public async Task<string> EncryptRsa([FromBody] TextCommand command)
		//{
		//	return await infraAppSettingService.EncryptRsaAsync(command.Text);
		//}

		//[ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
		//[HttpPost("DecryptRsa")]
		//public async Task<string> DecryptRsa([FromBody] TextCommand command)
		//{
		//	return await infraAppSettingService.DecryptRsaAsync(command.Text);
		//}

		//[HttpPost("SendQueue")]
		//[ProducesResponseType(StatusCodes.Status200OK)]
		//public async Task SendQueue(List<string> nodeKeys)
		//{
		//	foreach (var item in nodeKeys)
		//	{
		//		var reqId = Guid.NewGuid().ToString();

		//		var mod = new NodeChangeStateCommand
		//		{
		//			IsUpdateAppSetting = true,
		//			NodeKey = item
		//		};

		//		var model = new QueueMessage()
		//		{
		//			ClientId = 0,
		//			CoRelationId = reqId,
		//			CreateDateTime = DateTime.Now,
		//			DataKind = 0,
		//			DataKindName = "0",
		//			MessageBody = JsonConvert.SerializeObject(mod),
		//			TimeOut = new TimeSpan(0, 2, 0),
		//			QueueName = item,
		//			RequestId = reqId,
		//			MsgPriority = MsgPriority.Highest,
		//		};

		//		_dynamicHandler.CreateSession(item, AcknowledgementMode.ClientAcknowledge);
		//		_dynamicHandler.CreateProducer(item, MsgDeliveryMode.NonPersistent);
		//		await _dynamicHandler.SendAsync(model);
		//	}
		//}

		//[ProducesResponseType(StatusCodes.Status200OK)]
		//[HttpGet("version")]
		//public async Task<List<string>> GetVersions()
		//{
		//	return await infraAppSettingService.GetAllVersionsAsync();
		//}

		[ProducesResponseType(StatusCodes.Status200OK)]
		[HttpPost("ExportInfraSettingsToZookeeper")]
		public async Task<IActionResult> ExportInfraSettingsToZookeeper([FromHeader] string zookeeperUrl, [FromHeader] string dbType, [FromHeader] string connectionString, [FromHeader] bool isOverride = false)
		{
			var dbAppsettings = _infraAppSettingHandler.ExportSettingsToZookeeper(dbType, connectionString);
			var settings = dbAppsettings.GroupBy(m => new { m.App_Name, m.Path });


			var zookeeper = new ZooKeeperClient(zookeeperUrl, 9999999);

			foreach (var item in settings)
			{
				var orig = item.FirstOrDefault();
				await zookeeper.SavePathValue(orig.Path, orig.Default_Value, (NodeType)Enum.Parse(typeof(NodeType), orig.App_Name, ignoreCase: true), null, isOverride);

				var perNodes = item.Where(m => !string.IsNullOrWhiteSpace(m.Node_Key) && !string.IsNullOrWhiteSpace(m.Bank_Name));
				foreach (var itemNode in perNodes)
					await zookeeper.SavePathValue(itemNode.Path, itemNode.Value, (NodeType)Enum.Parse(typeof(NodeType), itemNode.App_Name, ignoreCase: true), itemNode.Node_Key, isOverride);
			}

			return Ok("OK");
		}

		[ProducesResponseType(StatusCodes.Status200OK)]
		[HttpGet("GetChildsAppsettings")]
		public async Task<IActionResult> GetChildsAppsettings([FromQuery] string configName)
		{
			var lastPart = configName?.Split('/')?.LastOrDefault();
			if (string.IsNullOrWhiteSpace(lastPart))
				return Ok(new List<string>());

            var queues = configuration.GetSection(lastPart)?.GetChildren();
			if (queues != null && queues.Any())
				return Ok(queues.Select(m => m.Key));

			return Ok(new List<string>());
		}

		//private void ConvertToTree(string path, string value, InfraAppSettingsTreeModel? parent, List<InfraAppSettingsTreeModel> all, bool isArray = false, Guid? id = null, long version = 0)
		//{
		//	try
		//	{
		//		InfraAppSettingsTreeModel? sendParent = null;
		//		var splited = path.Split('.');

		//		if (isArray)
		//		{
		//			parent.Childs.Add(new InfraAppSettingsTreeModel { Id = id, Path = splited[0], Value = value, Key = $"{parent.Key}[{splited[0]}]", Using_Version = version.ToFileVersion() });
		//			return;
		//		}

		//		var calculatedKey = parent == null ? splited[0] : $"{parent.Key}.{splited[0]}";

		//		if (parent != null)
		//		{
		//			if (calculatedKey.EndsWith(']') && Regex.Match(calculatedKey, @"(\[+\d+\]$)").Success)
		//			{
		//				var str = path.Split("[");
		//				var child = str[str.Length - 1].Replace("]", string.Empty);
		//				calculatedKey = Regex.Replace(calculatedKey, @"(\[+\d+\]$)", string.Empty);
		//				var findChild = parent.Childs.SingleOrDefault(m => m.Key == calculatedKey);
		//				if (findChild == null)
		//				{
		//					parent.Childs.Add(new InfraAppSettingsTreeModel { Id = id, Path = str[0], Value = value, Key = calculatedKey, Using_Version = version.ToFileVersion() });
		//					sendParent = parent.Childs.SingleOrDefault(m => m.Key == calculatedKey);
		//				}
		//				else
		//					sendParent = findChild;

		//				ConvertToTree(child, value, sendParent, all, true, id, version: version);
		//			}
		//			else
		//			{
		//				var findChild = parent.Childs.SingleOrDefault(m => m.Key == calculatedKey);
		//				if (findChild == null)
		//				{
		//					parent.Childs.Add(new InfraAppSettingsTreeModel { Id = id, Path = splited[0], Value = value, Key = calculatedKey, Using_Version = version.ToFileVersion() });
		//					sendParent = parent.Childs.SingleOrDefault(m => m.Key == calculatedKey);
		//				}
		//				else
		//					sendParent = findChild;
		//			}
		//		}
		//		else
		//		{
		//			var find = all.SingleOrDefault(m => m.Key == calculatedKey);
		//			if (find == null)
		//			{
		//				all.Add(new InfraAppSettingsTreeModel { Id = id, Path = splited[0], Value = value, Key = calculatedKey, Using_Version = version.ToFileVersion() });
		//				find = all.SingleOrDefault(m => m.Key == calculatedKey);
		//			}
		//			sendParent = find;
		//		}

		//		if (splited.Length > 1)
		//		{
		//			string calculatedKey2 = parent == null ? splited[0] : $"{parent.Key}.{splited[0]}";
		//			ConvertToTree(string.Join(".", splited.Skip(1)), value, sendParent, all, id: id, version: version);
		//		}
		//		else
		//			return;
		//	}
		//	catch (Exception ex)
		//	{
		//		throw;
		//	}
		//}
	}
}
