using AutoMapper;
using JsonFlatten;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.ObjectStorage;
using ServiceBus.ApiGateway.Core.Business.ObjectStorage.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.ApiGateway.Infra.MediatorWatcher;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.Dashboard.Api.Exceptions;
using ServiceBus.Dashboard.Api.Feature.InfraAppsettings;
using ServiceBus.Dashboard.Api.Feature.NodeControlManager.Service;
using ServiceBus.Dashboard.Api.Handlers;
using ServiceBus.Dashboard.Api.Helpers;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment.NCU.Version;
using ServiceBus.Dashboard.Api.SharedModel.Feature.InfraAppSettings.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Command;
using ServiceBus.Dashboard.Core.Business.Entities;
using ServiceBus.Dashboard.Core.Business.Options;
using ServiceBus.Dashboard.Core.Business.Services;
using ServiceBus.Exceptions;
using ServiceBus.QueueProvider.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Dashboard.Feature.Deployment
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DeploymentController : DashboardApiController
    {
        private readonly IMapper mapper;
        private readonly DeploymentOption deploymentOption;
        private readonly ILogger<DeploymentController> logger;
        private DeployManager deployManager;
        private int userId;
        private IMemoryCache memoryCache;
        private readonly IObjectStorageManagement objectStorageManagement;
        private readonly IMediatorService mediatorService;
        private readonly MediatorsSettingOption mediatorsSettingOption;
        private string userKey;
        private int cacheTimeOut;
        private readonly IAccountService _accountService;
        private readonly RealtimeCominucation realtimeCominucation;
        private readonly NexusServiceManager nexusServiceManager;
        private readonly InfraAppSettingHandler infraAppSettingHandler;
        private readonly IWebHostEnvironment env;
        private readonly IConfiguration _configuration;

        public DeploymentController(IMapper mapper,
                                    DeploymentOption deploymentOption,
                                    UserManager<User> userManager,
                                    IHttpContextAccessor httpContextAccessor,
                                    ICurrentUser currentUser,
                                    IRoleService roleService,
                                    ILogger<DeploymentController> logger,
                                    IMemoryCache memoryCache,
                                    IObjectStorageManagement objectStorageManagement,
                                    IMediatorService mediatorService,
                                    MediatorsSettingOption mediatorsSettingOption,
                                    IAccountService accountService,
                                    RealtimeCominucation realtimeCominucation,
                                    NexusServiceManager nexusServiceManager,
                                    ILogger<InfraAppSettingsController> loggerapp,
                                    InfraAppSettingHandler infraAppSettingHandler,
                                    IConfiguration configuration)
            : base(logger, httpContextAccessor, roleService, currentUser, deploymentOption)
        {
            this.mapper = mapper;
            this.deploymentOption = deploymentOption;
            this.logger = logger;
            cacheTimeOut = deploymentOption.CacheTimeOut;

            userId = 0;//currentUser.GetUserId();
            this.memoryCache = memoryCache;
            this.objectStorageManagement = objectStorageManagement;
            this.mediatorService = mediatorService;
            this.mediatorsSettingOption = mediatorsSettingOption;
            userKey = "Deployment_" + userId.ToString();
            var deployManagerTemp = memoryCache.Get<DeployManager>(userKey);
            if (deployManagerTemp == null)
            {
                InfraAppSettingsController infraAppSettingsController = new InfraAppSettingsController(loggerapp, infraAppSettingHandler, configuration);
                deployManager = new DeployManager(deploymentOption, realtimeCominucation, nexusServiceManager, infraAppSettingsController);
                SetUserName(userManager, userId.ToString());
                SetMemoryCache();
            }
            else
            {
                deployManager = deployManagerTemp;
                SetMemoryCache();
            }
            _accountService = accountService;
            this.realtimeCominucation = realtimeCominucation;
            this.nexusServiceManager = nexusServiceManager;
            this.infraAppSettingHandler = infraAppSettingHandler;
            this.env = env;
            _configuration = configuration;
        }

        private void SetUserName(UserManager<User> userManager, string userId)
        {
            if (deployManager.SolutionName.Contains("{0}") || deployManager.MediatorsFolderPath.Contains("{0}") || deployManager.TempFolderPath.Contains("{0}"))
            {
                var userName = ((userManager.FindByIdAsync(userId)).GetAwaiter().GetResult())?.UserName;
                if (userName != null)
                    deployManager.UserName = ((userManager.FindByIdAsync(userId)).GetAwaiter().GetResult())?.UserName;
            }
        }

        private void SetUserName(string userName)
        {
            if (deployManager.SolutionName.Contains("{0}") || deployManager.MediatorsFolderPath.Contains("{0}") || deployManager.TempFolderPath.Contains("{0}"))
            {
                if (userName != null)
                    deployManager.UserName = userName;
            }
        }

        [HttpPost("GetBranches")]
        [ProducesResponseType(typeof(IEnumerable<DeployArrayResult>), StatusCodes.Status200OK)]

        public async Task<DeployArrayResult> GetBranches([FromBody] Password password)
        {
            deployManager.ReceiverUsernameConsole = GetCurrentUsername();
            deployManager.ClearInOut();
            var result = await deployManager.GetBranches(password.Text);
            return result;

        }


        [HttpGet("CleanGit")]
        [ProducesResponseType(typeof(DeployResultString), StatusCodes.Status200OK)]

        public async Task<DeployResultString> CleanGit()
        {
            deployManager.ClearInOut();
            var result = await deployManager.CleanGit();
            return result;

        }

        [HttpPost("GetUpdatedMediators")]
        [ProducesResponseType(typeof(IEnumerable<DeployArrayResult>), StatusCodes.Status200OK)]

        public async Task<DeployArrayResult> GetUpdatedMediators([FromBody] Branches branches)
        {
            deployManager.SourceBranch = branches.Source;
            deployManager.DestBranch = branches.Dest;
            deployManager.ClearInOut();
            var result = await deployManager.GetUpdatedMediators();
            SetMemoryCache();
            return result;
        }

        [HttpPost("GetAllMediators")]
        [ProducesResponseType(typeof(IEnumerable<DeployArrayResult>), StatusCodes.Status200OK)]

        public async Task<DeployArrayResult> GetAllMediators([FromBody] Branches branches)
        {
            deployManager.SourceBranch = branches.Source;
            deployManager.DestBranch = branches.Dest;
            deployManager.ClearInOut();
            var result = await deployManager.GetAllMediators();
            SetMemoryCache();
            return result;
        }


        [HttpPost("GoToSource")]
        [ProducesResponseType(typeof(DeployBoolResult), StatusCodes.Status200OK)]

        public async Task<DeployBoolResult> GoToSource([FromBody] Branches branches)
        {
            deployManager.SourceBranch = branches.Source;
            deployManager.DestBranch = branches.Dest;
            deployManager.ClearInOut();
            var result = await deployManager.GoToSource();
            return result;
        }

        [HttpPost("GetUpdated")]
        [ProducesResponseType(typeof(IEnumerable<DeployArrayResult>), StatusCodes.Status200OK)]

        public async Task<DeployArrayResult> GetUpdated([FromBody] Branches branches)
        {
            deployManager.SourceBranch = branches.Source;
            deployManager.DestBranch = branches.Dest;
            deployManager.ClearInOut();
            var result = await deployManager.GetUpdatedMediators();
            return result;

        }

        [HttpPost("GetAll")]
        [ProducesResponseType(typeof(IEnumerable<DeployArrayResult>), StatusCodes.Status200OK)]

        public async Task<DeployArrayResult> GetAll([FromBody] Branches branches)
        {
            deployManager.SourceBranch = branches.Source;
            deployManager.DestBranch = branches.Dest;
            deployManager.ClearInOut();
            var result = await deployManager.GetAllMediators();
            SetMemoryCache();
            return result;

        }

        [HttpPost("GetExcluded")]
        [ProducesResponseType(typeof(IEnumerable<DeployArrayResult>), StatusCodes.Status200OK)]

        public async Task<DeployArrayResult> GetExcluded([FromBody] Branches branches)
        {
            deployManager.SourceBranch = branches.Source;
            deployManager.DestBranch = branches.Dest;
            deployManager.ClearInOut();
            var result = await deployManager.GetExcluded();
            SetMemoryCache();
            return result;

        }



        [HttpPost("CopyProjects")]
        [ProducesResponseType(typeof(DeployBoolResult), StatusCodes.Status200OK)]

        public async Task<DeployBoolResult> CopyProjects([FromBody] SelectedProjects selectedProjects)
        {
            deployManager.SourceBranch = selectedProjects.Source;
            deployManager.DestBranch = selectedProjects.Dest;
            deployManager.ClearInOut();
            var result = await deployManager.CopyProjects(selectedProjects.Projects);
            return result;
        }


        [HttpPost("GoToDest")]
        [ProducesResponseType(typeof(DeployBoolResult), StatusCodes.Status200OK)]

        public async Task<DeployBoolResult> GoToDest([FromBody] Branches branches)
        {
            deployManager.SourceBranch = branches.Source;
            deployManager.DestBranch = branches.Dest;
            deployManager.ClearInOut();
            var result = await deployManager.GoToDest();
            return result;
        }

        [HttpPost("PasteProjects")]
        [ProducesResponseType(typeof(DeployBoolResult), StatusCodes.Status200OK)]

        public async Task<DeployBoolResult> PasteProjects([FromBody] SelectedProjects selectedProjects)
        {
            deployManager.SourceBranch = selectedProjects.Source;
            deployManager.DestBranch = selectedProjects.Dest;
            deployManager.ClearInOut();
            var result = await deployManager.PasteProjects(selectedProjects.Projects);
            return result;
        }

        [HttpPost("AddToSolution")]
        [ProducesResponseType(typeof(DeployBoolResult), StatusCodes.Status200OK)]

        public async Task<DeployBoolResult> AddToSolution([FromBody] SelectedProjects selectedProjects)
        {
            deployManager.SourceBranch = selectedProjects.Source;
            deployManager.DestBranch = selectedProjects.Dest;
            deployManager.ClearInOut();
            var result = await deployManager.AddToSolution(selectedProjects.Projects);
            return result;
        }
        [HttpPost("ApplyAll")]
        [ProducesResponseType(typeof(DeployBoolResult), StatusCodes.Status200OK)]

        public async Task<DeployBoolResult> ApplyAll([FromBody] ApplyAllModel applyAllModel)
        {
            deployManager.DestBranch = applyAllModel.Dest;
            deployManager.ClearInOut();
            var result = await deployManager.ApplyAll(true, applyAllModel);
            SetMemoryCache();
            return result;
        }

        [HttpPost("Version")]
        [ProducesResponseType(typeof(DeployBoolResult), StatusCodes.Status200OK)]

        public async Task<DeployBoolResult> Version([FromBody] SelectedProjects selectedProjects)
        {
            deployManager.SourceBranch = selectedProjects.Source;
            deployManager.DestBranch = selectedProjects.Dest;
            deployManager.ClearInOut();
            var result = await deployManager.Version(selectedProjects.Projects, false);
            return result;
        }

        [HttpPost("AppSetting")]
        [ProducesResponseType(typeof(DeployBoolResult), StatusCodes.Status200OK)]

        public async Task<DeployBoolResult> AppSetting([FromBody] SelectedProjects selectedProjects)
        {
            deployManager.SourceBranch = selectedProjects.Source;
            deployManager.DestBranch = selectedProjects.Dest;
            deployManager.ClearInOut();
            var result = await deployManager.AppSetting(selectedProjects.Projects, false);
            return result;
        }


        [HttpPost("Build")]
        [ProducesResponseType(typeof(DeployBoolResult), StatusCodes.Status200OK)]

        public async Task<DeployBoolResult> Build([FromBody] SelectedProjects selectedProjects)
        {
            deployManager.SourceBranch = selectedProjects.Source;
            deployManager.DestBranch = selectedProjects.Dest;
            deployManager.ClearInOut();
            var result = await deployManager.Build(selectedProjects.Projects, selectedProjects.CpuCount, selectedProjects.WithRestore);
            SetMemoryCache();
            return result;
        }


        [HttpPost("AllStep")]
        [ProducesResponseType(typeof(DeployBoolResult), StatusCodes.Status200OK)]

        public async Task<DeployBoolResult> AllStep([FromBody] SelectedProjects selectedProjects)
        {
            deployManager.SourceBranch = selectedProjects.Source;
            deployManager.DestBranch = selectedProjects.Dest;
            deployManager.ClearInOut();
            var result = await deployManager.AllStep(selectedProjects.Projects, false, selectedProjects.CpuCount, selectedProjects.WithRestore);
            return result;
        }

        [HttpPost("PushAll")]
        [ProducesResponseType(typeof(DeployBoolResult), StatusCodes.Status200OK)]

        public async Task<DeployBoolResult> PushAll([FromBody] Branches branches)
        {
            deployManager.SourceBranch = branches.Source;
            deployManager.DestBranch = branches.Dest;
            deployManager.ClearInOut();
            var result = await deployManager.PushAll();
            return result;
        }


        [HttpPost("saveDllsToDbFromExportPath")]
        [ProducesResponseType(typeof(DeployBoolResult), StatusCodes.Status200OK)]
        public async Task SaveDllsToDbFromExportPath()
        {
            string exportPathFolder = string.Format(deploymentOption.MediatorsFolderPath, deployManager.UserName).Replace("\\\\", "\\");
            if (!Directory.Exists(exportPathFolder))
                throw new EntityException("exportPathFolder not found", "مسیر خروجی dll ها یافت نشد", typeof(Core.Business.Entities.File));

            var files = Directory.GetFiles(exportPathFolder, "Mediator.*.dll", SearchOption.TopDirectoryOnly);
            if (files.Length == 0)
                throw new EntityException($"no mediator dll found in {exportPathFolder} path", $"هیج مدیاتوری در مسیر {exportPathFolder} یافت نشد", typeof(Core.Business.Entities.File));

            SetRequestManagerOptions();

            foreach (var file in files)
            {
                string version = FileVersionInfo.GetVersionInfo(file).FileVersion;
                string filename = $"{Path.GetFileName(file)}";

                var b64 = Convert.ToBase64String(await System.IO.File.ReadAllBytesAsync(file));

                await objectStorageManagement.SetObjectAsync(
                           mediatorsSettingOption.MediatorsFilePath,
                           filename,
                           b64,
                           version);
            }
        }

        [HttpPost("saveDllsToDbFromExportPathLogin")]
        [ProducesResponseType(typeof(DeployListResult), StatusCodes.Status200OK)]
        [AllowAnonymous]
        public async Task<DeployListResult> SaveDllsToDbFromExportPathLogin([FromForm] CommandLogin command)
        {
            var result = new DeployListResult();
            try
            {
                await _accountService.LoginAsync(command.UserName, command.Password);
            }
            catch (Exception ex)
            {
                result.Data = new string[] { ex.Message };
                return result;
            }

            SetUserName(command.UserName);

            await SaveDllsToDbFromExportPath();
            result.IsSuccess = true;
            return result;

        }


        [HttpPost("exportZipedDllsFromExportPath")]
        [ProducesResponseType(typeof(DeployBoolResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportZipedDllsFromExportPath()
        {
            string exportPathFolder = string.Format(deploymentOption.MediatorsFolderPath, deployManager.UserName).Replace("\\\\", "\\");
            if (!Directory.Exists(exportPathFolder))
                throw new EntityException("exportPathFolder not found", "مسیر خروجی dll ها یافت نشد", typeof(Core.Business.Entities.File));

            string tempPath = $"{Directory.GetCurrentDirectory()}\\tempzip";
            if (!Directory.Exists(tempPath))
                Directory.CreateDirectory(tempPath);

            string zipfileName = $"{tempPath}\\mediators.zip";

            ZipFile.CreateFromDirectory(exportPathFolder, zipfileName);

            var zipData = await System.IO.File.ReadAllBytesAsync(zipfileName);


            Directory.Delete(tempPath, true);

            return File(zipData, "application/zip", "mediators.zip");

        }

        [HttpPost("importZipedDllsToDb")]
        [ProducesResponseType(typeof(DeployListResult), StatusCodes.Status200OK)]
        public async Task<DeployListResult> ImportZipedDllsToDb([FromForm] ImportFileCommand command)
        {
            var result = new DeployListResult();
            List<string> list = new List<string>();
            if (command == null || command.file == null)
                throw new EntityException($"no file for import found", $"هیج فایلی جهت ایمپورت یافت نشد", typeof(Core.Business.Entities.File));

            string tempPath = $"{Directory.GetCurrentDirectory()}\\tempunzip";
            if (Directory.Exists(tempPath))
                Directory.Delete(tempPath, true);
            Directory.CreateDirectory(tempPath);

            var filePath = Path.Combine(tempPath, command.file.FileName);
            using (var fileStream = new FileStream(filePath, FileMode.OpenOrCreate))
            {
                await command.file.CopyToAsync(fileStream);
            }

            ZipFile.ExtractToDirectory(filePath, tempPath, true);

            var files = Directory.GetFiles(tempPath, "Mediator.*.dll", SearchOption.AllDirectories);
            if (files.Length == 0)
                throw new EntityException($"no mediator dll found in {tempPath} path", $"هیج مدیاتوری در مسیر {tempPath} یافت نشد", typeof(Core.Business.Entities.File));

            SetRequestManagerOptions();

            foreach (var file in files)
            {
                string version = FileVersionInfo.GetVersionInfo(file).FileVersion;
                string filename = $"{Path.GetFileName(file)}";

                var b64 = Convert.ToBase64String(await System.IO.File.ReadAllBytesAsync(file));

                await objectStorageManagement.SetObjectAsync(
                           mediatorsSettingOption.MediatorsFilePath,
                           filename,
                           b64,
                           version);
                list.Add(filename);
            }

            Directory.Delete(tempPath, true);
            result.IsSuccess = true;
            result.Data = list.ToArray();
            return result;
        }

        [HttpPost("importZipedDllsToDbLogin")]
        [ProducesResponseType(typeof(DeployListResult), StatusCodes.Status200OK)]
        [AllowAnonymous]
        public async Task<DeployListResult> ImportZipedDllsToDbLogin([FromForm] ImportFileCommandLogin command)
        {
            var result = new DeployListResult();
            try
            {
                await _accountService.LoginAsync(command.UserName, command.Password);
            }
            catch (Exception ex)
            {
                result.Data = new string[] { ex.Message };
                return result;
            }

            SetUserName(command.UserName);

            ImportFileCommand newcommand = new ImportFileCommand();
            newcommand.file = command.file;
            result = await ImportZipedDllsToDb(newcommand);
            return result;
        }


        [HttpPost("resetMediatorVersions")]
        public async Task ResetMediatorVersions()
        {
            await mediatorService.ResetVersionsToDefault();

        }

        [HttpPost("chat")]
        //[AllowAnonymous]
        public void SendMsg([FromQuery] string username, [FromQuery] string message)
        {
            realtimeCominucation.DeploymentLog(username, message);
        }

        [HttpPost("make-publish")]
        public void MakePublish([FromBody] PublishModel publishModel)
        {
            deployManager.ReceiverUsernameConsole = GetCurrentUsername();
            deployManager.MakePublishFiles(publishModel);
        }

        [HttpGet("get-publish-files")]
        public List<PublishResult> GetPublishFiles()
        {
            return deployManager.GetPublishFiles();
        }

        [HttpGet("install-publish-files")]
        public List<PublishResult> InstallPublishFiles()
        {
            return deployManager.GetPublishFiles();
        }

        [HttpPost("import-to-nexus")]
        public void ImportToNexus([FromBody] List<PublishResult> publishItems, [FromQuery(Name = "path")] string path)
        {
            deployManager.ReceiverUsernameConsole = GetCurrentUsername();
            if (publishItems.Count > 0)
                deployManager.ImportToNexus(publishItems.Select(m => m.Filename).ToList(), path);
        }

        [HttpPost("import-to-db-files")]
        public async void ImportToDbFiles([FromBody] List<PublishResult> publishItems, [FromQuery(Name = "path")] string path)
        {
            deployManager.ReceiverUsernameConsole = GetCurrentUsername();

            path = $"versioning-repo\\{path?.Trim('\\').Trim('/')}".Trim('\\');

            var files = new DirectoryInfo(Path.Combine(deployManager.SolutionPath, "_PublishZips")).GetFiles("*", SearchOption.TopDirectoryOnly);
            foreach (var item in files.Where(m => publishItems.Select(m => m.Filename).Contains(m.Name)))
            {
                var fileData = System.IO.File.ReadAllText(item.FullName);
                await objectStorageManagement.SetObjectAsync(path, item.Name, Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(fileData)), "");
            }
        }

        [HttpGet("search-from-nexus-app")]
        public async Task<List<ObjectItem>> SearchFromNexusPublish([FromQuery(Name = "path")] string path, [FromQuery(Name = "nodeType")] NodeType? nodeType)
        {
            deployManager.ReceiverUsernameConsole = GetCurrentUsername();

            //string pattern = $"/{nodeType}-";
            //return await deployManager.GetNexusComponents(path, pattern);

            string pattern = $"{nodeType}-";
            var files = await objectStorageManagement.GetObjectsAsync(path, loadB64: false);
            return files.Where(m => pattern is null || m.Filename.StartsWith(pattern)).ToList();
        }


        [HttpGet("search-from-nexus-setting")]
        public async Task<List<ObjectItem>> SearchFromNexusSetting([FromQuery(Name = "path")] string path, [FromQuery(Name = "nodeType")] NodeType? nodeType)
        {
            deployManager.ReceiverUsernameConsole = GetCurrentUsername();

            //string pattern = $"/appsettings.{nodeType}";
            //return await deployManager.GetNexusComponents(path, pattern);

            string pattern = $"appsettings.{nodeType}";
            var files = await objectStorageManagement.GetObjectsAsync(path, loadB64: false);
            return files.Where(m => pattern is null || m.Filename.StartsWith(pattern)).ToList();
        }

        [HttpGet("get-path-list-from-nexus")]
        public async Task<List<string>> GetPathList()
        {
            deployManager.ReceiverUsernameConsole = GetCurrentUsername();
            //var components = await deployManager.GetNexusComponents("", null);
            //return components.Select(m => m.Group).Distinct().ToList();
            var components = await objectStorageManagement.GetAllPathsAsync();
            return components;
        }

        [HttpPost("compare-file-vs-current")]
        public async Task<CompareFileAndCurrent.Result> CompareFileVsCurrent([FromBody] CompareFileAndCurrent.Request command)
        {
            ////var componentList = await nexusServiceManager.SearchFiles("");
            ////if (componentList == null)
            ////    throw new Exception();

            ////var componentAsset = componentList.FirstOrDefault(m => m.Name == command.AppSettingComponentName);
            ////if (componentAsset == null)
            ////    throw new Exception();

            ////var appsettingFile = await nexusServiceManager.Download(componentAsset.Assets[0]);
            //var appsettingFile = await objectStorageManagement.GetObjectsAsync(new List<int> { command.AppSettingFileId });
            //if (appsettingFile.FirstOrDefault() == null)
            //    throw new Exception();

            //byte[] data = Convert.FromBase64String(appsettingFile.FirstOrDefault().Base64File);
            //string fileString = System.Text.Encoding.UTF8.GetString(data);

            //var preamble = Encoding.UTF8.GetPreamble();
            //string byteOrderMarkUtf8 = Encoding.UTF8.GetString(preamble);
            //if (fileString.StartsWith(byteOrderMarkUtf8))
            //{
            //    fileString = fileString.Remove(0, byteOrderMarkUtf8.Length);
            //}

            ////string output = new string(fileString.Where(c => !char.IsControl(c)).ToArray());

            ////byte[] bytes = Encoding.UTF8.GetBytes(fileString);
            ////string text2 = Encoding.UTF8.GetString(bytes);


            //var deserializedSetting = fileString.JsonDeserialize<List<InfraAppSettingsResponse>>()[0];

            //var uploadedAppsettings = deserializedSetting.KeyValues;
            //var currentAppsettingsServ = infraAppSettingHandler.GetInfraAppSettingForVersion(command.AppName.ToUpper(), command.NodeKey);
            //var currentAppsettings = currentAppsettingsServ.GroupBy(x => new { x.Path })
            //                 .Select(g => new
            //                 {
            //                     g.Key.Path,
            //                     g.OrderByDescending(x => x.Version).LastOrDefault().Value,
            //                 }).ToDictionary(s => s.Path, t => t.Value);
            //if (currentAppsettings == null)
            //{
            //    logger.LogError($"AppSettings {command.AppName}-{command.NodeKey} is empty.");
            //    throw new ExceptionHandler(HttpStatusCode.BadRequest, $"AppSettings {command.AppName}-{command.NodeKey} is empty.");
            //}

            //var added = uploadedAppsettings.ToList().Where(m => !currentAppsettings.Any(c => c.Key == m.Key)).ToList();
            //var exists = currentAppsettings.ToList().Where(m => uploadedAppsettings.ContainsKey(m.Key)).ToList();
            //var deleted = currentAppsettings.ToList().Where(m => !uploadedAppsettings.ContainsKey(m.Key)).ToList();


            //return new CompareFileAndCurrent.Result
            //{
            //    Addeds = added.ToDictionary(k => k.Key, v => v.Value),
            //    Exists = exists.ToDictionary(k => k.Key, v => v.Value),
            //    Deleteds = deleted.ToDictionary(k => k.Key, v => v.Value)
            //};

            throw new EntityException("Not Implemeted", "Not Implemeted", typeof(DeploymentController));
        }

        [HttpPost("clear-db-and-nexus")]
        public async Task<IActionResult> ClearDbAndNexus()
        {
            deployManager.ReceiverUsernameConsole = GetCurrentUsername();

            var objects = await objectStorageManagement.GetObjectsAsync("versioning-repo", loadB64: false);
            await objectStorageManagement.RemoveObjectAsync(objects.Select(m => m.Id).ToList());

            await nexusServiceManager.ClearForProxy("versioning-repo", true);

            return Ok();
        }
        private void SetMemoryCache()
        {
            try
            {
                memoryCache.Set(userKey, deployManager, new System.TimeSpan(0, 0, cacheTimeOut));

            }
            catch (Exception ex)
            {
                logger.LogWarning($"SetMemoryCache {ex.Message} ");
            }
        }

        private void SetRequestManagerOptions()
        {
            SystemSettings.RequestManagerOptions.LoadMediatorsFromDB = _configuration.GetSection(nameof(MediatorsSettingOption))
                                                                       .GetValue<bool>(nameof(MediatorsSettingOption.LoadMediatorsFromDB));
            SystemSettings.RequestManagerOptions.DbType = _configuration.GetSection(nameof(RequestManagerOptions))
                                                                       .GetValue<string>(nameof(RequestManagerOptions.DbType));
        }
    }
}