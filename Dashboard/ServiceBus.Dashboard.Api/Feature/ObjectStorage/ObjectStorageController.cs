using Microsoft.AspNetCore.Mvc;
using ServiceBus.ApiGateway.Core.Business.ObjectStorage;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using ServiceBus.ApiGateway.Core.Business.ObjectStorage.Models;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using ServiceBus.ApiGateway.Infra.MediatorWatcher;
using System;
using ServiceBus.Exceptions;
using System.IO.Compression;
using System.Text;
using ServiceBus.Dashboard.Core.Business.Services;

namespace ServiceBus.Dashboard.Api.Feature.ObjectStorage
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ObjectStorageController : Controller
    {
        private readonly IObjectStorageManagement objectStorageManagement;
        private readonly IAccountService _accountService;

        public ObjectStorageController(IObjectStorageManagement objectStorageManagement,
            IAccountService accountService)
        {
            this.objectStorageManagement = objectStorageManagement;
            _accountService = accountService;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("path")]
        public async Task<List<string>> GetPaths()
        {
            return await objectStorageManagement.GetAllPathsAsync();
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet("version")]
        public async Task<List<string>> GetVersions()
        {
            return await objectStorageManagement.GetAllVersionsAsync();
        }

        [ProducesResponseType(typeof(IEnumerable<ObjectItem>), StatusCodes.Status200OK)]
        [HttpGet]
        public async Task<List<ObjectItem>> GetList([FromQuery] string path, [FromQuery] string version)
        {
            return await objectStorageManagement.GetObjectsAsync(path, version, false);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpPost("upload")]
        public async Task SetObject([FromQuery(Name = "path")] string path, [FromQuery(Name = "version")] string version, [FromForm] IFormFile file)
        {
            string tempPath = $"{Directory.GetCurrentDirectory()}/temp";
            if (!Directory.Exists(tempPath))
                Directory.CreateDirectory(tempPath);

            var filePath = Path.Combine(tempPath, file.FileName);
            using (var fileStream = new FileStream(filePath, FileMode.OpenOrCreate))
            {
                await file.CopyToAsync(fileStream);
            }

            version = FileVersionInfo.GetVersionInfo(filePath)?.FileVersion;
            version = MediatorManagerService.GetFixedVersion(version);
            Directory.Delete(tempPath, true);


            using (var fileStream = new MemoryStream())
            {
                FileInfo fileInfo = new FileInfo(file.FileName);
                await file.CopyToAsync(fileStream);
                var b64 = Convert.ToBase64String(fileStream.ToArray());
                await objectStorageManagement.SetObjectAsync(
                    path,
                    file.FileName,
                    b64,
                    version);
            }
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpPost("remove")]
        public async Task RemoveObject([FromBody] List<int> ids)
        {
            if (ids == null && ids.Count == 0)
                throw new EntityException("item not found", "آیتمی یافت نشد", typeof(ObjectStorageController));

            await objectStorageManagement.RemoveObjectAsync(ids);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpPost("download")]
        public async Task<IActionResult> DownloadObject([FromBody] List<int> ids)
        {
            if (ids == null && ids.Count == 0)
                throw new EntityException("item not found", "آیتمی یافت نشد", typeof(ObjectStorageController));

            string baseDire = $"{Directory.GetCurrentDirectory()}/tempdownload";

            //string zipDire = $"{baseDire}/zip";
            string tempDire = $"{baseDire}/files";
            string zipfileName = $"{baseDire}/mediators.zip";

            var objects = await objectStorageManagement.GetObjectsAsync(ids);
            if (objects == null && objects.Count == 0)
                throw new EntityException("item not found", "آیتمی یافت نشد", typeof(ObjectStorageController));

            foreach (var item in objects)
            {
                if (!Directory.Exists($"{tempDire}/v{item.VersionFile}"))
                    Directory.CreateDirectory($"{tempDire}/v{item.VersionFile}");
                System.IO.File.WriteAllBytes($"{tempDire}/v{item.VersionFile}/{item.Filename}", Convert.FromBase64String(item.Base64File));
            }

            if (objects == null && objects.Count == 0)
                throw new EntityException("item not found", "آیتمی یافت نشد", typeof(ObjectStorageController));

            ZipFile.CreateFromDirectory(tempDire, zipfileName);

            var zipData = await System.IO.File.ReadAllBytesAsync(zipfileName);


            Directory.Delete(baseDire, true);

            return File(zipData, "application/zip", "mediators.zip");
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpPost("downloadquery")]
        public async Task<IActionResult> DownloadObjectToQuery([FromBody] List<int> ids)
        {
            if (ids == null && ids.Count == 0)
                throw new EntityException("item not found", "آیتمی یافت نشد", typeof(ObjectStorageController));

            //string baseDire = $"{Directory.GetCurrentDirectory()}/tempdownloadq";
            //if (!Directory.Exists(baseDire))
            //    Directory.CreateDirectory(baseDire);


            //string queryFilename = $"{baseDire}/mediators.sql";

            var objects = await objectStorageManagement.GetObjectsAsync(ids);
            if (objects == null && objects.Count == 0)
                throw new EntityException("item not found", "آیتمی یافت نشد", typeof(ObjectStorageController));

            StringBuilder query = new StringBuilder();
            foreach (var item in objects)
            {
                query.AppendLine($"DELETE dbo.Files WHERE Path='{item.Path}' AND Filename='{item.Filename}' AND VersionFile='{item.VersionFile}'");
                query.AppendLine("INSERT INTO dbo.Files(Path,Filename,VersionIndex,VersionFile,IsLatestVersion,Base64File,CreatedAt,UpdatedAt,CreatedBy,UpdatedBy,Version)VALUES");
                query.Append($"('{item.Path}','{item.Filename}',0,'{item.VersionFile}',1,'{item.Base64File}','{DateTime.Now}','{DateTime.Now}',0,0,1)");
                query.AppendLine();
                query.AppendLine();
            }


            if (objects == null && objects.Count == 0)
                throw new EntityException("item not found", "آیتمی یافت نشد", typeof(ObjectStorageController));


            byte[] queryFile = new UTF8Encoding(true).GetBytes(query.ToString());


            //Directory.Delete(baseDire, true);

            return File(queryFile, "text/plain", "mediators.sql");
        }



        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpPost("DownloadMediatorsFromDbLogin")]
        [AllowAnonymous]
        public async Task<IActionResult> DownloadMediatorsFromDbLogin([FromBody] DownloadDllsCommandLogin downloadDlls)
        {
            try
            {
                await _accountService.LoginAsync(downloadDlls.UserName, downloadDlls.Password);
            }
            catch (Exception ex)
            {
                throw new EntityException(ex.Message, "نام کاربری یا کلمه عبور اشتباه می باشد.", typeof(ObjectStorageController));
            }


            string baseDire = $"{Directory.GetCurrentDirectory()}/tempdownload";

            //string zipDire = $"{baseDire}/zip";
            string tempDire = $"{baseDire}/files";
            string zipfileName = $"{baseDire}/mediators.zip";

            var objects = await objectStorageManagement.GetObjectsAsync(null, downloadDlls.Version);
            if (objects == null || objects.Count == 0)
                throw new EntityException("item not found", "آیتمی یافت نشد", typeof(ObjectStorageController));

            foreach (var item in objects)
            {
                if (!Directory.Exists($"{tempDire}/v{item.VersionFile}"))
                    Directory.CreateDirectory($"{tempDire}/v{item.VersionFile}");
                System.IO.File.WriteAllBytes($"{tempDire}/v{item.VersionFile}/{item.Filename}", Convert.FromBase64String(item.Base64File));
            }

            if (objects == null && objects.Count == 0)
                throw new EntityException("item not found", "آیتمی یافت نشد", typeof(ObjectStorageController));

            ZipFile.CreateFromDirectory(tempDire, zipfileName);

            var zipData = await System.IO.File.ReadAllBytesAsync(zipfileName);


            Directory.Delete(baseDire, true);

            return File(zipData, "application/zip", "mediators.zip");
        }
    }
}