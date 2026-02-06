using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Models;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.AppSettings
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AppSettingsController : ControllerBase
    {
        private readonly IMapper mapper;
        private readonly IAppSettingService appSettingService;
        private readonly ILogger<AppSettingsController> logger;

        public AppSettingsController(
            IAppSettingService appSettingService,
            IMapper mapper,
            ILogger<AppSettingsController> logger)
        {
            this.appSettingService = appSettingService;
            this.mapper = mapper;
            this.logger = logger;
        }

        [ProducesResponseType(typeof(IEnumerable<AppSettingDTO>), StatusCodes.Status200OK)]
        [HttpGet]

        public async Task<IEnumerable<AppSettingDTO>> GetAppSettings()
        {
            List<AppSetting> appSettings = await appSettingService.GetAppSettingListAsync();
            return mapper.Map<IEnumerable<AppSettingDTO>>(appSettings);
        }

        [ProducesResponseType(typeof(AppSettingDTO), StatusCodes.Status200OK)]
        [HttpGet("{AppSettingId}")]

        public async Task<AppSettingDTO> GetAppSetting([FromRoute] Guid AppSettingId)
        {
            AppSetting appSetting = await appSettingService.GetAppSettingWithDetailsAsync(AppSettingId);
            return mapper.Map<AppSettingDTO>(appSetting);
        }

        [HttpPost]
        [ProducesResponseType(typeof(AppSettingDTO), StatusCodes.Status200OK)]

        public async Task<AppSettingDTO> AddAppSetting([FromBody] CreateAppSettingCommand command)
        {
            AppSetting appSetting = mapper.Map<AppSetting>(command);
            await appSettingService.AddAppSettingAsync(appSetting);
            return mapper.Map<AppSettingDTO>(appSetting);
        }


        [HttpPut]
        [ProducesResponseType(typeof(AppSettingDTO), StatusCodes.Status200OK)]

        public async Task<AppSettingDTO> UpdateAppSetting([FromBody] UpdateAppSettingCommand command)
        {
            AppSetting appSetting = await appSettingService.UpdateAppSettingAsync(command.Key, command.Guid, command.Value, command.IsEncrypted, command.Description, command.Group, command.ConfigType);
            return mapper.Map<AppSettingDTO>(appSetting);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{appSettingId}")]

        public async Task DeleteAppSetting([FromRoute] Guid appSettingId)
        {
            await appSettingService.DeleteAppSettingAsync(appSettingId);
        }

        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [HttpPost("EncryptRsa")]

        public async Task<string> EncryptRsa([FromBody] TextCommand command)
        {
            return await appSettingService.EncryptRsaAsync(command.Text);
        }

        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [HttpPost("DecryptRsa")]

        public async Task<string> DecryptRsa([FromBody] TextCommand command)
        {
            return await appSettingService.DecryptRsaAsync(command.Text);
        }

        [ProducesResponseType(typeof(IEnumerable<ModuleApiAppSettingDTO>), StatusCodes.Status200OK)]
        [HttpGet("ApiAppSettings/")]

        public async Task<IEnumerable<ModuleApiAppSettingDTO>> GetModuleApiAppSettings()
        {
            List<ModuleApiAppSetting> moduleApiAppSettings = await appSettingService.GetModuleApiAppSettingsAsync();
            return mapper.Map<IEnumerable<ModuleApiAppSettingDTO>>(moduleApiAppSettings);
        }


        [ProducesResponseType(typeof(IEnumerable<ModuleApiAppSettingDTO>), StatusCodes.Status200OK)]
        [HttpGet("{moduleApiId}/ApiAppSettings/")]

        public async Task<IEnumerable<ModuleApiAppSettingDTO>> GetModuleApiAppSettings([FromRoute] int moduleApiId)
        {
            List<ModuleApiAppSetting> moduleApiAppSettings = await appSettingService.GetModuleApiAppSettingsAsync(moduleApiId);
            return mapper.Map<IEnumerable<ModuleApiAppSettingDTO>>(moduleApiAppSettings);
        }

        [HttpPost("{moduleApiId}/ApiAppSettings/")]
        [ProducesResponseType(typeof(ModuleApiAppSettingDTO), StatusCodes.Status200OK)]

        public async Task<ModuleApiAppSettingDTO> AddApiAppSetting([FromRoute] int moduleApiId, [FromBody] CreateModuleApiAppSettingCommand command)
        {
            command.ModuleApiId = moduleApiId;
            ModuleApiAppSetting moduleApiAppSetting = mapper.Map<ModuleApiAppSetting>(command);
            await appSettingService.AddModuleApiAppSettingAsync(moduleApiAppSetting);
            return mapper.Map<ModuleApiAppSettingDTO>(moduleApiAppSetting);
        }

        [HttpPost("{moduleApiId}/ApiAppSettings/batch")]
        [ProducesResponseType(typeof(ModuleApiAppSettingDTO), StatusCodes.Status200OK)]

        public async Task<List<ModuleApiAppSettingDTO>> AddApiAppSettingBatch([FromRoute] int moduleApiId, [FromBody] List<CreateModuleApiAppSettingCommand> command)
        {
            var result = new List<ModuleApiAppSettingDTO>();

            foreach (var item in command)
            {
                item.ModuleApiId = moduleApiId;
                ModuleApiAppSetting moduleApiAppSetting = mapper.Map<ModuleApiAppSetting>(item);
                await appSettingService.AddModuleApiAppSettingAsync(moduleApiAppSetting);

                result.Add(mapper.Map<ModuleApiAppSettingDTO>(moduleApiAppSetting));
            }

            return result;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpDelete("{moduleApiId}/ApiAppSettings/{appSettingId}")]

        public async Task DeleteApiAppSetting([FromRoute] int moduleApiId, [FromRoute] Guid appSettingId)
        {
            await appSettingService.DeleteModuleApiAppSettingAsync(moduleApiId, appSettingId);
        }

        [HttpGet("downloadAppSettingsFile")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task<FileResult> DownloadAppSettingsFile()
        {
            string result = await appSettingService.DownloadAsync();
            var byteArray = Encoding.UTF8.GetBytes(result);
            var stream = new MemoryStream(byteArray);
            stream.Position = 0;
            return File(stream, "text/plain");
        }

        [HttpPost("importAppSettingsFile")]
        [ProducesResponseType(StatusCodes.Status200OK)]

        public async Task ImportAppSettingsFile([FromForm] ImportFileCommand command)
        {
            string fileString = string.Empty;
            using (StreamReader streamReader = new StreamReader(command.file.OpenReadStream()))
            {
                fileString = await streamReader.ReadToEndAsync();
            }
            await appSettingService.ImportAsync(fileString);
        }

        [ProducesResponseType(typeof(IEnumerable<ModuleApiDTO>), StatusCodes.Status200OK)]
        [HttpGet("ModuleApis/{appSettingId}")]

        public async Task<IEnumerable<ModuleApiDTO>> GetModuleApiAppSettings([FromRoute] Guid appSettingId)
        {
            List<ModuleApi> moduleApis = await appSettingService.GetModuleApisAsync(appSettingId);
            return mapper.Map<IEnumerable<ModuleApiDTO>>(moduleApis);
        }





    }
}