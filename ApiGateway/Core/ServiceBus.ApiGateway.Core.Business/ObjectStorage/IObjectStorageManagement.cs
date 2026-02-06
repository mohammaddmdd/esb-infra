
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.ObjectStorage.Models;

namespace ServiceBus.ApiGateway.Core.Business.ObjectStorage
{
    public interface IObjectStorageManagement
    {
        Task<List<ObjectItem>> GetObjectsAsync(string path, string version = null, bool loadB64 = true);
        Task<List<ObjectItem>> GetObjectsAsync(string path, List<string> mediatorFilenames, DateTime updateFromDateTime);
        Task<ObjectItem> GetObjectAsync(string path, string filename, string version);
        Task SetObjectAsync(string path, string filename, string base64File, string version);
        Task<List<string>> GetAllPathsAsync();
        Task<List<string>> GetAllVersionsAsync();
        Task RemoveObjectAsync(List<int> ids);
        Task<List<ObjectItem>> GetObjectsAsync(List<int> ids);
    }
}
