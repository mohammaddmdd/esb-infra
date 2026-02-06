using Apache.NMS;
using Confluent.Kafka;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.OData.UriParser;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.ObjectStorage;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Dashboard.Feature.Deployment;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.Dashboard.Api.Feature.Account;
using ServiceBus.Dashboard.Api.Feature.NodeControlManager.Service;
using ServiceBus.Dashboard.Api.Helpers;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment.NCU.Analytics;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment.NCU.AppCmdModels;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment.NCU.Commands;
using ServiceBus.Dashboard.Core.Business.Services;
using ServiceBus.Exceptions;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.Feature.NodeControlManagerController;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NodeControlManagerController : DashboardApiController
{
    private readonly IActiveMqDynamicHandler activeMqDynamicHandler;
    private readonly ILogger<NodeControlManagerController> logger;
    private readonly QueueConfiguration options;
    private readonly NodeControlUnitConfiguration controlUnitConfiguration;
    private readonly NexusServiceManager nexusServiceManager;
    private readonly IObjectStorageManagement objectStorageManagement;
    private readonly IMemoryCache memoryCache;
    private readonly IInfraCacheService cacheService;

    public NodeControlManagerController(
        IActiveMqDynamicHandler activeMqDynamicHandler,
        ILogger<NodeControlManagerController> logger,
        QueueConfiguration options,
        NodeControlUnitConfiguration controlUnitConfiguration,
        NexusServiceManager nexusServiceManager,
        IObjectStorageManagement objectStorageManagement,
        IMemoryCache memoryCache,
        IInfraCacheService cacheService,
        IHttpContextAccessor httpContextAccessor,
        IRoleService roleService,
        ICurrentUser currentUser,
        DeploymentOption deploymentOption) : base(logger, httpContextAccessor, roleService, currentUser, deploymentOption)
    {
        this.activeMqDynamicHandler = activeMqDynamicHandler;
        this.logger = logger;
        this.options = options;
        this.controlUnitConfiguration = controlUnitConfiguration;
        this.nexusServiceManager = nexusServiceManager;
        this.objectStorageManagement = objectStorageManagement;
        this.memoryCache = memoryCache;
        this.cacheService = cacheService;
        activeMqDynamicHandler.RecoveryInterval = TimeSpan.FromMilliseconds(options.SleepInBetweenRecoveryConnection);
        activeMqDynamicHandler.MaxRecoveryTime = TimeSpan.FromSeconds(options.MaxRecoveryTimeConnection);
        activeMqDynamicHandler.MaxRetryOnExepion = options.MaxRetryOnExepion;
        activeMqDynamicHandler.AckMode = (AcknowledgementMode)options.AcknowledgementMode;
        activeMqDynamicHandler.MemoryCache = memoryCache;
        activeMqDynamicHandler.CreateShareConnection(options.ConnectionUri, options.QueueUserName, options.QueuePassWord);
    }

    [HttpGet, Route("get-nodes-state")]
    public async Task<IActionResult> GetNodesState()
    {
        var nodeKeys = await cacheService.ExecuteAsync(CacheKeys.NCU_Analytics("*"));
        if (nodeKeys != null)
        {
            var nodeDetails = new List<NodeDetailDto>();
            foreach (var item in nodeKeys)
            {
                var nodeDetail = await cacheService.GetAsync<NodeDetailDto>(item);
                if (nodeDetail != null)
                {
                    nodeDetail.AnalyticsLogInterval = controlUnitConfiguration.AnalyticsLogInterval;
                    nodeDetails.Add(nodeDetail);
                }
            }

            return Ok(nodeDetails);
        }

        return Ok(new List<NodeDetailDto>());
    }

    [HttpPost, Route("remove-death-nodes")]
    public async Task<IActionResult> RemoveDeathNodes()
    {
        var nodeKeys = await cacheService.ExecuteAsync(CacheKeys.NCU_Analytics("*"));
        if (nodeKeys != null)
        {
            foreach (var item in nodeKeys)
            {
                var nodeDetail = await cacheService.GetAsync<NodeDetailDto>(item);
                if (nodeDetail != null && nodeDetail.LastUpdateDateTime < DateTime.Now.AddHours(-48))
                {
                    await cacheService.RemoveAsync(item);
                }
            }
        }

        return Ok();
    }

    [HttpPost, Route("node-state")]
    public async Task<IActionResult> ChangeNodeState([FromBody] NodeChangeStateCommand changeStateCommand)
    {
        var reqId = Guid.NewGuid().ToString();

        //string nodeKey = "Esb:1.0.0.0-Dmz-10.20.152.135";
        string nodeKey = changeStateCommand.NodeKey;

        var model = new QueueMessage()
        {
            ClientId = 0,
            CoRelationId = reqId,
            CreateDateTime = DateTime.Now,
            DataKind = 0,
            DataKindName = "0",
            MessageBody = JsonConvert.SerializeObject(changeStateCommand),
            TimeOut = TimeSpan.FromMilliseconds(controlUnitConfiguration.NodeCommandMessageTimeout),
            QueueName = nodeKey,
            RequestId = reqId,
            TimeToLive = TimeSpan.FromMilliseconds(controlUnitConfiguration.NodeCommandMessageTTL),
            MsgPriority = Apache.NMS.MsgPriority.Highest,
        };

        activeMqDynamicHandler.CreateSession(nodeKey, AcknowledgementMode.ClientAcknowledge);
        activeMqDynamicHandler.CreateProducer(nodeKey, MsgDeliveryMode.NonPersistent, options.EnableProducerHealthCheck);


        await activeMqDynamicHandler.SendAsync(model);

        return Ok();
    }

    [HttpGet, Route("webserver-site-status/{nodeKey}")]
    public async Task<IActionResult> GetWebServerStatus([FromRoute] string nodeKey)
    {
        var nodeKeys = await cacheService.ExecuteAsync(CacheKeys.NCU_Analytics("*"));
        if (nodeKeys != null)
        {
            var nodeDetails = new List<NodeDetailDto>();
            foreach (var item in nodeKeys)
            {
                var nodeDetail = await cacheService.GetAsync<NodeDetailDto>(item);
                nodeDetail.AnalyticsLogInterval = controlUnitConfiguration.AnalyticsLogInterval;
                if (nodeDetail != null)
                    nodeDetails.Add(nodeDetail);
            }

            var node = nodeDetails.FirstOrDefault(m => m.NodeKey == nodeKey);
            var sshHandler = new CommandLineHandler(node.Ip, node.ServerUsername, node.ServerPassword);
            WebserverCommandManager webserverCommandManager = new WebserverCommandManager();
            var site = (await webserverCommandManager.GetSites(sshHandler, node.WebServerSiteName)).FirstOrDefault();
            var app = (await webserverCommandManager.GetApps(sshHandler, node.WebServerSiteName)).FirstOrDefault();
            var appPool = (await webserverCommandManager.GetAppPools(sshHandler, app.AppPool)).FirstOrDefault();
            return Ok(new SiteAndPoolDto
            {
                Site = site,
                AppPool = appPool,
            });
        }

        return NotFound();
    }

    [HttpGet, Route("webserver-site-stop/{nodeKey}")]
    public async Task<IActionResult> WebServerStop([FromRoute] string nodeKey)
    {
        var nodeKeys = await cacheService.ExecuteAsync(CacheKeys.NCU_Analytics("*"));
        if (nodeKeys != null)
        {
            var nodeDetails = new List<NodeDetailDto>();
            foreach (var item in nodeKeys)
            {
                var nodeDetail = await cacheService.GetAsync<NodeDetailDto>(item);
                nodeDetail.AnalyticsLogInterval = controlUnitConfiguration.AnalyticsLogInterval;
                if (nodeDetail != null)
                    nodeDetails.Add(nodeDetail);
            }

            var node = nodeDetails.FirstOrDefault(m => m.NodeKey == nodeKey);
            if (node == null)
                throw new EntityException("نودی با این کلید یافت نشد", "نودی با این کلید یافت نشد", typeof(NodeDetailDto));

            if (!node.ProcessingLocked)
                throw new EntityException("نود مورد نظر در حال پردازش درخواست است", "نود مورد نظر در حال پردازش درخواست است", typeof(NodeDetailDto));

            var sshHandler = new CommandLineHandler(node.Ip, node.ServerUsername, node.ServerPassword);
            WebserverCommandManager webserverCommandManager = new WebserverCommandManager();
            var siteStoped = await webserverCommandManager.StopSite(sshHandler, node.WebServerSiteName);
            if (siteStoped)
            {
                var apppoolStoped = await webserverCommandManager.StopAppPool(sshHandler, node.WebServerSiteName);
                if (apppoolStoped)
                    return Ok();
                else
                    throw new EntityException("اپلیکیشن pool متوقف نشد", "اپلیکیشن pool متوقف نشد", typeof(NodeDetailDto));
            }
            else
                throw new EntityException("سایت متوقف نشد", "سایت متوقف نشد", typeof(NodeDetailDto));
        }

        return NotFound();
    }

    [HttpGet, Route("webserver-site-start/{nodeKey}")]
    public async Task<IActionResult> WebServerStart([FromRoute] string nodeKey)
    {
        var nodeKeys = await cacheService.ExecuteAsync(CacheKeys.NCU_Analytics("*"));
        if (nodeKeys != null)
        {
            var nodeDetails = new List<NodeDetailDto>();
            foreach (var item in nodeKeys)
            {
                var nodeDetail = await cacheService.GetAsync<NodeDetailDto>(item);
                nodeDetail.AnalyticsLogInterval = controlUnitConfiguration.AnalyticsLogInterval;
                if (nodeDetail != null)
                    nodeDetails.Add(nodeDetail);
            }

            var node = nodeDetails.FirstOrDefault(m => m.NodeKey == nodeKey);
            if (node == null)
                throw new EntityException("نودی با این کلید یافت نشد", "نودی با این کلید یافت نشد", typeof(NodeDetailDto));

            //if (!node.ProcessingLocked)
            //    throw new EntityException("نود مورد نظر در حال پردازش درخواست است", "نود مورد نظر در حال پردازش درخواست است", typeof(NodeDetailDto));

            var sshHandler = new CommandLineHandler(node.Ip, node.ServerUsername, node.ServerPassword);
            WebserverCommandManager webserverCommandManager = new WebserverCommandManager();
            var apppoolStarted = await webserverCommandManager.StartAppPool(sshHandler, node.WebServerSiteName);
            if (apppoolStarted)
            {
                var siteStarted = await webserverCommandManager.StartSite(sshHandler, node.WebServerSiteName);
                if (siteStarted)
                    return Ok();
                else
                    throw new Exception("سایت شروع به کار نشد");
            }
            else
                throw new Exception("اپلیکیشن pool شروع به کار نشد");
        }

        return NotFound();
    }

    [HttpPost, Route("backup-current-version/{nodeKey}")]
    public async Task<IActionResult> BackupCurrentVersion([FromRoute] string nodeKey)
    {
        var nodeKeys = await cacheService.ExecuteAsync(CacheKeys.NCU_Analytics("*"));
        if (nodeKeys != null)
        {
            var nodeDetails = new List<NodeDetailDto>();
            foreach (var item in nodeKeys)
            {
                var nodeDetail = await cacheService.GetAsync<NodeDetailDto>(item);
                nodeDetail.AnalyticsLogInterval = controlUnitConfiguration.AnalyticsLogInterval;
                if (nodeDetail != null)
                    nodeDetails.Add(nodeDetail);
            }

            var node = nodeDetails.FirstOrDefault(m => m.NodeKey == nodeKey);
            if (node == null)
                throw new EntityException("نودی با این کلید یافت نشد", "نودی با این کلید یافت نشد", typeof(NodeDetailDto));

            //if (!node.ProcessingLocked)
            //    throw new EntityException("نود مورد نظر در حال پردازش درخواست است", "نود مورد نظر در حال پردازش درخواست است", typeof(NodeDetailDto));
            //if ((await IsStartedNode(nodeKey)))
            //    throw new EntityException("نود مورد نظر متوقف نشده است", "نود مورد نظر متوقف نشده است", typeof(NodeDetailDto));

            //var webSrv = await GetWebServerStatus(node.NodeKey);
            //if(webSrv)

            var sshHandler = new CommandLineHandler(node.Ip, node.ServerUsername, node.ServerPassword);
            WebserverCommandManager webserverCommandManager = new WebserverCommandManager();


            //var client = new Ssh();
            //client.Connect(node.Ip, 22, node.ServerUsername, node.ServerPassword);
            //var output = client.Execute("sudo -S find . -name 29172");


            var path = await webserverCommandManager.GetPhysicalPathFromSitename(sshHandler, node.WebServerSiteName);

            string driveLetter = path.Split(':')[0];
            string backupPath = $"{driveLetter}:\\Backups\\Auto-{DateTime.Now.ToString("yyyy-MM-dd")}";

            await webserverCommandManager.CheckExistPath(sshHandler, backupPath, true);

            var bk = await webserverCommandManager.CreateBackup(sshHandler, path, backupPath, node.WebServerSiteName);

            if (bk)
                return Ok();
            else
                throw new EntityException("خطا در تهیه بکاپ", "خطا در تهیه بکاپ", typeof(NodeDetailDto));
        }

        return NotFound();
    }

    [HttpPost, Route("restore-from-backup/{nodeKey}")]
    public async Task<IActionResult> RestoreFromBackup([FromRoute] string nodeKey)
    {
        var nodeKeys = await cacheService.ExecuteAsync(CacheKeys.NCU_Analytics("*"));
        if (nodeKeys != null)
        {
            var nodeDetails = new List<NodeDetailDto>();
            foreach (var item in nodeKeys)
            {
                var nodeDetail = await cacheService.GetAsync<NodeDetailDto>(item);
                nodeDetail.AnalyticsLogInterval = controlUnitConfiguration.AnalyticsLogInterval;
                if (nodeDetail != null)
                    nodeDetails.Add(nodeDetail);
            }

            var node = nodeDetails.FirstOrDefault(m => m.NodeKey == nodeKey);
            if (node == null)
                throw new EntityException("نودی با این کلید یافت نشد", "نودی با این کلید یافت نشد", typeof(NodeDetailDto));

            if (!node.ProcessingLocked)
                throw new EntityException("نود مورد نظر در حال پردازش درخواست است", "نود مورد نظر در حال پردازش درخواست است", typeof(NodeDetailDto));
            if ((await IsStartedNode(nodeKey)))
                throw new EntityException("نود مورد نظر متوقف نشده است", "نود مورد نظر متوقف نشده است", typeof(NodeDetailDto));

            var sshHandler = new CommandLineHandler(node.Ip, node.ServerUsername, node.ServerPassword);
            WebserverCommandManager webserverCommandManager = new WebserverCommandManager();
            var path = await webserverCommandManager.GetPhysicalPathFromSitename(sshHandler, node.WebServerSiteName);

            string driveLetter = path.Split(':')[0];
            string backupPath = $"{driveLetter}:\\Backups\\Auto-{DateTime.Now.ToString("yyyy-MM-dd")}";
            var exists = await webserverCommandManager.CheckExistPath(sshHandler, backupPath);
            if (!exists)
            {
                backupPath = $"{driveLetter}:\\Backups\\Auto-{DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd")}";
                exists = await webserverCommandManager.CheckExistPath(sshHandler, backupPath);
            }

            if (!exists)
                throw new EntityException("مسیری جهت بازگردانی یافت نشد", "مسیری جهت بازگردانی یافت نشد", typeof(NodeDetailDto));


            var restore = await webserverCommandManager.RestoreZipFile(sshHandler, $"{path.TrimEnd('\\')}\\..\\", $"{backupPath.TrimEnd('\\')}\\", $"BK_{node.WebServerSiteName}.zip");

            if (restore)
                return Ok();
            else
                throw new EntityException("خطا در بازگردانی", "خطا در بازگردانی", typeof(NodeDetailDto));
        }

        return NotFound();
    }

    //[HttpPost, Route("publish-by-selected-version/{nodeKey}")]
    //public async Task<IActionResult> PublishBySelectedVersion([FromRoute] string nodeKey, [FromBody] NexusComponent nexusComponent)
    //{
    //    var nodeKeys = await cacheService.ExecuteAsync(CacheKeys.NCU_Analytics("*"));
    //    if (nodeKeys != null)
    //    {
    //        var nodeDetails = new List<NodeDetailDto>();
    //        foreach (var item in nodeKeys)
    //        {
    //            var nodeDetail = await cacheService.GetAsync<NodeDetailDto>(item);
    //            nodeDetail.AnalyticsLogInterval = controlUnitConfiguration.AnalyticsLogInterval;
    //            if (nodeDetail != null)
    //                nodeDetails.Add(nodeDetail);
    //        }

    //        var node = nodeDetails.FirstOrDefault(m => m.NodeKey == nodeKey);
    //        if (node == null)
    //            throw new EntityException("نودی با این کلید یافت نشد", "نودی با این کلید یافت نشد", typeof(NodeDetailDto));

    //        if ((await IsStartedNode(nodeKey)))
    //            throw new EntityException("نود مورد نظر متوقف نشده است", "نود مورد نظر متوقف نشده است", typeof(NodeDetailDto));


    //        var sshHandler = new CommandCliHandler(node.Ip, node.ServerUsername, node.ServerPassword);
    //        WebserverCommandManager webserverCommandManager = new WebserverCommandManager();
    //        var path = await webserverCommandManager.GetPhysicalPathFromSitename(sshHandler, node.WebServerSiteName);
    //        var file = await nexusServiceManager.Download(nexusComponent.Assets.FirstOrDefault());

    //        string filename = nexusComponent.Name.Split("/").LastOrDefault();
    //        webserverCommandManager.UploadVersion(sshHandler, file, $"{path}\\..\\", filename);
    //        var clear = await webserverCommandManager.ClearPath(sshHandler, path);
    //        if (!clear)
    //            throw new EntityException("خطا در پاک کردن فولدر اپلیکیشن", "خطا در پاک کردن فولدر اپلیکیشن", typeof(NodeDetailDto));
    //        var unzip = await webserverCommandManager.RestoreBackup(sshHandler, path, $"{path.TrimEnd('\\')}\\..\\", $"{filename}");
    //        if (!unzip)
    //            throw new EntityException("خطا در بازسازی فایل فشرده", "خطا در بازسازی فایل فشرده", typeof(NodeDetailDto));

    //        return Ok();
    //    }

    //    return NotFound();
    //}

    [HttpPost, Route("publish-by-selected-version/{nodeKey}/{fileId}")]
    public async Task<IActionResult> PublishBySelectedVersion([FromRoute] string nodeKey, [FromRoute] int fileId)
    {
        var nodeKeys = await cacheService.ExecuteAsync(CacheKeys.NCU_Analytics("*"));
        if (nodeKeys != null)
        {
            var nodeDetails = new List<NodeDetailDto>();
            foreach (var item in nodeKeys)
            {
                var nodeDetail = await cacheService.GetAsync<NodeDetailDto>(item);
                nodeDetail.AnalyticsLogInterval = controlUnitConfiguration.AnalyticsLogInterval;
                if (nodeDetail != null)
                    nodeDetails.Add(nodeDetail);
            }

            var node = nodeDetails.FirstOrDefault(m => m.NodeKey == nodeKey);
            if (node == null)
                throw new EntityException("نودی با این کلید یافت نشد", "نودی با این کلید یافت نشد", typeof(NodeDetailDto));

            if ((await IsStartedNode(nodeKey)))
                throw new EntityException("نود مورد نظر متوقف نشده است", "نود مورد نظر متوقف نشده است", typeof(NodeDetailDto));

            var sshHandler = new CommandLineHandler(node.Ip, node.ServerUsername, node.ServerPassword);
            WebserverCommandManager webserverCommandManager = new WebserverCommandManager();
            var path = await webserverCommandManager.GetPhysicalPathFromSitename(sshHandler, node.WebServerSiteName);
            //var file = await nexusServiceManager.Download(nexusComponent.Assets.FirstOrDefault());
            var file = (await objectStorageManagement.GetObjectsAsync(new List<int> { fileId })).FirstOrDefault();

            string driveLetter = path.Split(':')[0];
            string versionPath = $"{driveLetter}:\\Versions\\Auto-{DateTime.Now.ToString("yyyy-MM-dd")}";

            await webserverCommandManager.CheckExistPath(sshHandler, versionPath, true);

            string filename = file.Filename.Split("/").LastOrDefault();
            using (Stream memStream = new MemoryStream(Convert.FromBase64String(file.Base64File)))
                webserverCommandManager.UploadVersion(sshHandler, memStream, $"{versionPath}\\", filename);

            var clear = await webserverCommandManager.ClearPath(sshHandler, path);
            if (!clear)
                throw new EntityException("خطا در پاک کردن فولدر اپلیکیشن", "خطا در پاک کردن فولدر اپلیکیشن", typeof(NodeDetailDto));
            var unzip = await webserverCommandManager.RestoreZipFile(sshHandler, path, $"{versionPath.TrimEnd('\\')}\\", $"{filename}");
            if (!unzip)
                throw new EntityException("خطا در بازسازی فایل فشرده", "خطا در بازسازی فایل فشرده", typeof(NodeDetailDto));

            return Ok();
        }

        return NotFound();
    }

    private async Task<bool> IsStartedNode(string nodeKey)
    {
        var nodeKeys = await cacheService.ExecuteAsync(CacheKeys.NCU_Analytics("*"));
        if (nodeKeys != null)
        {
            var nodeDetails = new List<NodeDetailDto>();
            foreach (var item in nodeKeys)
            {
                var nodeDetail = await cacheService.GetAsync<NodeDetailDto>(item);
                nodeDetail.AnalyticsLogInterval = controlUnitConfiguration.AnalyticsLogInterval;
                if (nodeDetail != null)
                    nodeDetails.Add(nodeDetail);
            }

            var node = nodeDetails.FirstOrDefault(m => m.NodeKey == nodeKey);
            var sshHandler = new CommandLineHandler(node.Ip, node.ServerUsername, node.ServerPassword);
            WebserverCommandManager webserverCommandManager = new WebserverCommandManager();
            var site = (await webserverCommandManager.GetSites(sshHandler, node.WebServerSiteName)).FirstOrDefault();
            var app = (await webserverCommandManager.GetApps(sshHandler, node.WebServerSiteName)).FirstOrDefault();
            var appPool = (await webserverCommandManager.GetAppPools(sshHandler, app.AppPool)).FirstOrDefault();

            return site.State.ToLower().Contains("start") && appPool.State.ToLower().Contains("start");
        }
        return false;
    }
}
