using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels.ModuleApiPostmanModels;
using ServiceBus.ApiGateway.Core.Business.DashboardModels.ModuleApiPostmanModels.PostmanCollectionModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
    public class ModuleApiPostmanService : IModuleApiPostmanService
    {
        private readonly BaseContext context;
        private readonly IMapper mapper;
        private readonly ILogger<ModuleApiPostmanService> _logger;
        private readonly IPostmanExceptionFactory _postmanExceptionFactory;

        public ModuleApiPostmanService(BaseContext context,
            IMapper mapper,
            ILogger<ModuleApiPostmanService> logger,
            IPostmanExceptionFactory postmanExceptionFactory)
        {
            this.context = context;
            this.mapper = mapper;
            this._postmanExceptionFactory = postmanExceptionFactory;
            _logger = logger;
        }

        public async Task<string> DownloadModuleApiPostmanAsync(int moduleApiId, string address)
        {
            try
            {
                var moduleApiPostman = await context.ModuleApiPostmans.Where(m => m.ModuleApiId == moduleApiId)
                    .Include(x => x.Items).FirstOrDefaultAsync();

                if (moduleApiPostman == null)
                {
                    if (!context.ModuleApis.Any(x => x.Id == moduleApiId))
                        throw _postmanExceptionFactory.InvalidModuleApiId(moduleApiId);
                    else
                        throw _postmanExceptionFactory.ModuleApiPostmanNotFound(moduleApiId);
                }

                var moduleApi = await context.ModuleApis.Include(e => e.Module).FirstOrDefaultAsync(x => x.Id == moduleApiId);
                if (moduleApi == null)
                    throw _postmanExceptionFactory.InvalidModuleApiId(moduleApiId);

                var uri = new Uri(address);

                var response = new PostmanCollectionModel()
                {
                    Info = new PostmanCollectionInfoModel
                    {
                        PostmnanId = Guid.NewGuid().ToString(),
                        Name = $"{moduleApiPostman.Title}_{moduleApi?.ApiName}", // add Task name
                        Schema = $@"https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
                    },
                    Item = new List<PostmanCollectionItemModel>
                    {
                        new PostmanCollectionItemModel
                        {
                            Name = moduleApi?.ApiName,
                            Request = new PostmanCollectionRequestModel()
                            {
                                Method = Enum.GetName(moduleApi.MethodType),
                                Header = new List<PostmanCollectionHeaderModel>
                                {
                                    new PostmanCollectionHeaderModel
                                    {
                                        Key = "Content-Type",
                                        Type = "text",
                                        Value = "application/json"
                                    },
                                    new PostmanCollectionHeaderModel
                                    {
                                        Key = "ApiKey",
                                        Type = "text",
                                        Value = SystemSettings.DispatcherOptions.ESBApiKey
                                    },
                                    new PostmanCollectionHeaderModel
                                    {
                                        Key = "Accept-Version",
                                        Type = "text",
                                        Value = "7"
                                    },
                                    new PostmanCollectionHeaderModel
                                    {
                                        Key = "Accept-Language",
                                        Type = "text",
                                        Value = "fa-IR"
                                    }
                                },
                                Body = new PostmanCollectionBodyModel
                                {
                                    Mode = "raw",
                                    Raw = moduleApiPostman.Items.FirstOrDefault()?.ToString(),
                                    Options = new PostmanCollectionBodyOptionsModel
                                    {
                                        Raw = new PostmanCollectionBodyOptionsRawModel
                                        {
                                            Language = "json"
                                        }
                                    }
                                },
                                Url = new PostmanCollectionUrlModel
                                {
                                    Raw = uri.AbsoluteUri,
                                    Protocol = uri.Scheme,
                                    Host =new List<string>(){ uri.Host },
                                    Port = uri.Port.ToString(),
                                    Path = new List<string>() { moduleApi.Module.Name, moduleApi.OperationId }
                                }
                            }
                        }
                    }
                };

                JObject jObjectResponse = (JObject)JsonConvert.DeserializeObject(response.ToSafeJson());
                for (int i = 0; i < moduleApiPostman.Items.Count; i++)
                {
                    jObjectResponse[$"item"][i]["name"] = moduleApiPostman?.Items[i]?.Title;
                }

                var json = JsonConvert.SerializeObject(jObjectResponse, Formatting.Indented);
                return json;
            }
            catch (Exception ex)
            {
                throw _postmanExceptionFactory.DownloadPostmanThrowException(ex);
            }
        }

        public async Task<string> DownloadModuleApiPostmanAsync(int moduleApiId)
        {
            try
            {
                var moduleApiPostman = await context.ModuleApiPostmans.Where(m => m.ModuleApiId == moduleApiId)
                    .Include(x => x.Items).FirstOrDefaultAsync();

                if (moduleApiPostman == null)
                {
                    if (!context.ModuleApis.Any(x => x.Id == moduleApiId))
                        throw _postmanExceptionFactory.InvalidModuleApiId(moduleApiId);
                    else
                        throw _postmanExceptionFactory.ModuleApiPostmanNotFound(moduleApiId);
                }

                var response = new
                {
                    info = new
                    {
                        _postman_id = Guid.NewGuid(),
                        name = $"{moduleApiPostman.Title}_{(await context.ModuleApis.FirstOrDefaultAsync(x => x.Id == moduleApiId))?.ApiName}",
                        schema = $@"https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
                    },
                    item = moduleApiPostman.Items.Where(x => !string.IsNullOrWhiteSpace(x.ItemBody)).Select(x => JObject.Parse(x.ItemBody))
                };

                JObject jObjectResponse = (JObject)JsonConvert.DeserializeObject(response.ToSafeJson());
                for (int i = 0; i < moduleApiPostman.Items.Count; i++)
                {
                    jObjectResponse[$"item"][i]["name"] = moduleApiPostman?.Items[i]?.Title;
                }

                var json = JsonConvert.SerializeObject(jObjectResponse, Formatting.Indented);
                return json;
            }
            catch (Exception ex)
            {
                throw _postmanExceptionFactory.DownloadPostmanThrowException(ex);
            }
        }

        public async Task<string> DownloadModulePostmanAsync(int moduleId)
        {
            try
            {
                var items = await context.ModuleApiPostmanItems.Include(x => x.ModuleApiPostman).Where(m => m.ModuleApiPostman.ModuleId == moduleId).ToListAsync();
                if (!items.Any())
                {
                    if (!context.Modules.Any(x => x.Id == moduleId))
                        throw _postmanExceptionFactory.InvalidModuleId(moduleId);
                    else
                        throw _postmanExceptionFactory.ModulePostmanNotFound(moduleId);
                }

                var firstPostman = items.FirstOrDefault()?.ModuleApiPostman;
                var ModuleName = firstPostman.Title[..(firstPostman.Title.Contains('.') ? firstPostman.Title.IndexOf('.') : firstPostman.Title.Length)];

                var response = new
                {
                    info = new
                    {
                        _postman_id = Guid.NewGuid(),
                        name = ModuleName,
                        schema = $@"https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
                    },
                    item = items.Where(x => !string.IsNullOrWhiteSpace(x.ItemBody)).Select(x => JObject.Parse(x.ItemBody))
                };

                JObject jObjectResponse = (JObject)JsonConvert.DeserializeObject(response.ToSafeJson());
                for (int i = 0; i < items.Count; i++)
                {
                    jObjectResponse[$"item"][i]["name"] = $"{jObjectResponse[$"item"][i]["name"]}_{items[i]?.Title}";
                }

                var json = JsonConvert.SerializeObject(jObjectResponse, Formatting.Indented);
                return json;
            }
            catch (Exception ex)
            {
                throw _postmanExceptionFactory.DownloadPostmanThrowException(ex);
            }
        }

        private async Task<ModuleApiPostman> AddModuleApiPostmanAsync(int moduleApiId)
        {
            try
            {
                var moduleApiPostman = await context.ModuleApiPostmans.FirstOrDefaultAsync(e => e.ModuleApiId == moduleApiId);
                if (moduleApiPostman == null)
                {
                    var moduleApi = context.ModuleApis.Include(e => e.Module).FirstOrDefault(e => e.Id == moduleApiId);
                    var moduleId = moduleApi.ModuleId;
                    var postmanTitle = moduleApi.Module.Name;

                    moduleApiPostman = new ModuleApiPostman()
                    {
                        ModuleId = moduleId,
                        ModuleApiId = moduleApiId,
                        Title = postmanTitle
                    };

                    await context.ModuleApiPostmans.AddAsync(moduleApiPostman);
                    await context.SaveChangesAsync(true);

                }
                return moduleApiPostman;
            }
            catch (Exception ex)
            {
                throw _postmanExceptionFactory.InsertModuleApiPostmanThrowException(ex, moduleApiId);
            }
        }

        public async Task<ModuleApiPostmanItem> AddModuleApiPostmanItemAsync(ModuleApiPostmanItemCreateModel moduleApiPostmanItemCreateModel, int moduleApiId)
        {
            ModuleApiPostmanItem moduleApiPostmanItem;
            var moduleApiPostman = await AddModuleApiPostmanAsync(moduleApiId);

            try
            {
                JObject.Parse(moduleApiPostmanItemCreateModel.ItemBody);
            }
            catch (Exception ex)
            {
                throw _postmanExceptionFactory.InvalidJsonFormatThrowException(ex);
            }

            if (JToken.Parse(moduleApiPostmanItemCreateModel.ItemBody)?.First?.Path != "name")
                throw _postmanExceptionFactory.InvalidJsonItem();

            try
            {
                moduleApiPostmanItem = new ModuleApiPostmanItem()
                {
                    ModuleApiPostmanId = moduleApiPostman.Id,
                    Description = moduleApiPostmanItemCreateModel.Description,
                    ItemBody = moduleApiPostmanItemCreateModel.ItemBody,
                    Title = moduleApiPostmanItemCreateModel.Title,
                    AcceptVersion = moduleApiPostmanItemCreateModel.AcceptVersion
                };

                await context.ModuleApiPostmanItems.AddAsync(moduleApiPostmanItem);

                await context.SaveChangesAsync(true);
            }
            catch (Exception ex)
            {
                throw _postmanExceptionFactory.InsertModuleApiPostmanItemThrowException(ex);
            }
            return moduleApiPostmanItem;
        }

        public async Task DeleteModuleApiPostmanItemsAsync(long moduleApiPostmanItemId)
        {
            var modulApiPostmanItem = await context.ModuleApiPostmanItems.Include(x => x.ModuleApiPostman).FirstOrDefaultAsync(x => x.Id == moduleApiPostmanItemId);

            if (modulApiPostmanItem == null)
                throw _postmanExceptionFactory.ModuleApiPostmanItemNotFound(moduleApiPostmanItemId);
            try
            {
                if (context.ModuleApiPostmanItems.Count(x => x.ModuleApiPostmanId == modulApiPostmanItem.ModuleApiPostmanId) > 1)
                {
                    context.ModuleApiPostmanItems.Remove(modulApiPostmanItem);
                }
                else
                    context.ModuleApiPostmans.Remove(modulApiPostmanItem.ModuleApiPostman);
                await context.SaveChangesAsync(true);

            }
            catch (DbUpdateException ex)
            {
                throw _postmanExceptionFactory.DeleteModulePostmanItemThrowException(ex, moduleApiPostmanItemId);
            }
        }

        public async Task<ModuleApiPostmanItem> UpdateModuleApiPostmanItemAsync(ModuleApiPostmanItemUpdateModel moduleApiPostmanItemUpdateModel, long moduleApiPostmanItemId)
        {
            var moduleApiPostmanItem = await context.ModuleApiPostmanItems.FirstOrDefaultAsync(x => x.Id == moduleApiPostmanItemId);

            if (moduleApiPostmanItem == null)
                throw _postmanExceptionFactory.ModuleApiPostmanItemNotFound(moduleApiPostmanItemId);

            try
            {
                JObject.Parse(moduleApiPostmanItemUpdateModel.ItemBody);
            }
            catch (Exception ex)
            {
                throw _postmanExceptionFactory.InvalidJsonFormatThrowException(ex);
            }

            if (JToken.Parse(moduleApiPostmanItemUpdateModel.ItemBody)?.First?.Path != "name")
                throw _postmanExceptionFactory.InvalidJsonItem();

            try
            {
                moduleApiPostmanItem.Description = moduleApiPostmanItemUpdateModel.Description;
                moduleApiPostmanItem.Title = moduleApiPostmanItemUpdateModel.Title;
                moduleApiPostmanItem.ItemBody = moduleApiPostmanItemUpdateModel.ItemBody;
                moduleApiPostmanItem.AcceptVersion = moduleApiPostmanItemUpdateModel.AcceptVersion;

                await context.SaveChangesAsync(true);
                return moduleApiPostmanItem;
            }
            catch (DbUpdateException ex)
            {
                throw _postmanExceptionFactory.UpdateModuleApiPostmanItemThrowException(ex, moduleApiPostmanItemId);
            }
        }

        public async Task<List<ModuleApiPostmanItem>> GetItemsList(int apiId)
        {
            return await context.ModuleApiPostmanItems.Include(x => x.ModuleApiPostman).Where(a => a.ModuleApiPostman.ModuleApiId == apiId).OrderByDescending(x => x.UpdatedAt).ToListAsync();
        }

        public async Task<string> DownloadAllModulePostmansAsync()
        {
            try
            {
                var finalJson = string.Empty;
                var jObjects = new List<JObject>();

                var moduleApiPostmans = await context.ModuleApiPostmans.Include(x => x.Items).Where(e => e.Items.Any()).ToListAsync();
                foreach (var item in moduleApiPostmans)
                {
                    var postmanItemBodies = item.Items.Select(x => x.ItemBody).ToList();
                    for (int i = 0; i < item.Items.Count; i++)
                    {
                        var jObject = (JObject)JsonConvert.DeserializeObject(postmanItemBodies[i]);
                        jObject["name"] = $"{item.Title}_{jObject["name"]}_{item.Items[i]?.Title}";
                        jObjects.Add(jObject);
                    }
                }

                var response = new
                {
                    info = new
                    {
                        _postman_id = Guid.NewGuid(),
                        name = "Esb",
                        schema = $@"https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
                    },
                    item = jObjects
                };

                return JsonConvert.SerializeObject(response);
            }
            catch (Exception ex)
            {
                throw _postmanExceptionFactory.DownloadPostmanThrowException(ex);
            }
        }
    }
}