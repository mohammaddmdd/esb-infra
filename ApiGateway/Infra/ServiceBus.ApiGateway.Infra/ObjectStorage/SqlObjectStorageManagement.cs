using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.ObjectStorage;
using ServiceBus.ApiGateway.Core.Business.ObjectStorage.Models;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.ApiGateway.Infra.MediatorWatcher;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YamlDotNet.Core;

namespace ServiceBus.ApiGateway.Infra.ObjectStorage
{
    public class SqlObjectStorageManagement : IObjectStorageManagement
    {
        private readonly BaseContext baseContext;

        public SqlObjectStorageManagement(BaseContext baseContext)
        {
            this.baseContext = baseContext;
        }

        public async Task<List<string>> GetAllPathsAsync()
        {
            return await baseContext.Files.AsNoTracking().Select(m => m.Path).Distinct().ToListAsync();
        }

        public async Task<List<string>> GetAllVersionsAsync()
        {
            return await baseContext.Files.AsNoTracking().Select(m => m.VersionFile).Distinct().ToListAsync();
        }

        public async Task<ObjectItem> GetObjectAsync(string path, string filename, string version)
        {
            var result = await baseContext.Files.AsNoTracking()
				.Where(m => m.Path.ToUpper() == path.ToUpper() &&
                            m.Filename.ToUpper() == filename.ToUpper() &&
                            //m.IsLatestVersion == true &&
                            m.VersionFile == version)
                .OrderBy(m => m.VersionIndex)
                .LastOrDefaultAsync();

            return ObjectItem.Set(result);
        }

        public async Task<List<ObjectItem>> GetObjectsAsync(string path, string version = null, bool loadB64 = true)
        {
            var result = new List<Core.Business.Entities.File>();

            if (loadB64)
            {
                result = await baseContext.Files.AsNoTracking()
							.Where(m =>
                                (string.IsNullOrEmpty(path) ? true : m.Path.ToUpper() == path.ToUpper()) &&
                                //m.IsLatestVersion == true &&
                                (string.IsNullOrEmpty(version) ? true : m.VersionFile == version))
                            .ToListAsync();
            }
            else
            {
                result = await baseContext.Files.AsNoTracking()
							.Select(m => new Core.Business.Entities.File
                            {
                                Path = m.Path,
                                Filename = m.Filename,
                                Version = m.Version,
                                //Base64File= m.Base64File,
                                CreatedAt = m.CreatedAt,
                                CreatedBy = m.CreatedBy,
                                Id = m.Id,
                                IsLatestVersion = m.IsLatestVersion,
                                UpdatedAt = m.UpdatedAt,
                                UpdatedBy = m.UpdatedBy,
                                VersionFile = m.VersionFile,
                                VersionIndex = m.VersionIndex
                            })
                            .Where(m =>
                                (string.IsNullOrEmpty(path) ? true : m.Path.ToUpper() == path.ToUpper()) &&
                                //m.IsLatestVersion == true &&
                                (string.IsNullOrEmpty(version) ? true : m.VersionFile == version))
                            .ToListAsync();
            }

            return result.Select(m => ObjectItem.Set(m)).ToList();
        }

        public async Task<List<ObjectItem>> GetObjectsAsync(string path, List<string> mediatorFilenames, DateTime createFromDateTime)
        {
            var fileIds = await
                baseContext.Files.AsNoTracking()
				.Where(m =>
                    m.Path.ToUpper() == path.ToUpper() &&
                    m.CreatedAt > createFromDateTime
                    //m.IsLatestVersion == true
                    )
                .Select(m => new { m.Id, m.Filename, m.VersionFile })
                .ToListAsync();

            fileIds = fileIds
                .Where(m => mediatorFilenames.Contains(MediatorManagerService.GetMediatorCacheKey(m.Filename, m.VersionFile)))
                .ToList();

            var ids = fileIds.Select(m => m.Id);
            var result = await
                baseContext.Files.AsNoTracking()
				.Where(m => ids.Contains(m.Id))
                .ToListAsync();


            return result.Select(m => ObjectItem.Set(m)).ToList();
        }

        public async Task<List<ObjectItem>> GetObjectsAsync(List<int> ids)
        {
            var result = await baseContext.Files.AsNoTracking()
							.Where(m => ids.Contains(m.Id)).ToListAsync();

            return result.Select(m => ObjectItem.Set(m)).ToList();
        }

        public async Task RemoveObjectAsync(List<int> ids)
        {
            var oldVersions = baseContext.Files
               .Where(m => ids.Contains(m.Id)
               //m.IsLatestVersion == true
               ).ToList();
            baseContext.RemoveRange(oldVersions);
            await baseContext.SaveChangesAsync(PersistHistory:true);
        }

        public async Task SetObjectAsync(string path, string filename, string base64File, string version)
        {
            if (!string.IsNullOrEmpty(version)) version = MediatorManagerService.GetFixedVersion(version);

            var oldVersions = baseContext.Files
                .Where(m => m.Filename == filename &&
                           m.Path == path &&
                           m.VersionFile == version
                //m.IsLatestVersion == true
                ).ToList();

            //foreach (var old in oldVersions)
            //{
            //    old.IsLatestVersion = false;
            //    old.UpdatedAt = DateTime.Now;
            //}

            Core.Business.Entities.File fileModel = new Core.Business.Entities.File
            {
                Path = path,
                Filename = filename,
                Base64File = base64File,
                IsLatestVersion = true,
                VersionIndex = oldVersions.Any() ? (oldVersions.Max(m => m.VersionIndex) + 1) : 0,
                VersionFile = version,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
            };

            baseContext.RemoveRange(oldVersions);
            await baseContext.Files.AddAsync(fileModel);
            await baseContext.SaveChangesAsync(PersistHistory: true);
        }


    }
}
