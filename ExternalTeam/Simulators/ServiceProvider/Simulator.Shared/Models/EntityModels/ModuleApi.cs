using Simulator.Shared.Enums;
using System.Collections.Generic;
using System.Net;
using Simulator.Shared.Models.ViewModels;
using Simulator.Shared.Models.CacheModels;
using System.Linq;
using HttpMethod = Simulator.Shared.Enums.HttpMethod;

namespace Simulator.Shared.Models.EntityModels
{
    public class ModuleApi : ObjectModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Path { get; set; }
        public string ContentType { get; set; }
        public HttpMethod HttpMethod { get; set; }
        public string SoapAction { get; set; }
        public HttpStatusCode SuccessHttpStatusCode { get; set; }
        public HttpStatusCode FailedHttpStatusCode { get; set; }
        public string SuccessBody { get; set; }
        public string FailedBody { get; set; }
        public string SuccessHeaders { get; set; }
        public string FailedHeaders { get; set; }
        public int? TimeOut { get; set; }
        public State State { get; set; }
        public long ModuleId { get; set; }
        public ExecuteMode ExecuteMode { get; set; }
        public string UniqueIdentifier { get; set; }
        public Module ApiModule { get; set; }
        public List<Scenario> Scenarios { get; set; }
        public Area Area { get; set; }
        public User User { get; set; }
        public string PublicKey { get; set; }
        public string PublicKeyPem { get; set; }
        public string PrivateKey { get; set; }
        public string PrivateKeyPem { get; set; }
        public string GeneralKey { get; set; }
        public Template Template { get; set; }
        public long? TemplateId { get; set; }

        public static ModuleApi Set(ModuleApiModels.UpSert insertModel, long userId)
        {
            return new ModuleApi()
            {
                Name = insertModel.Name,
                Description = insertModel.Description,
                Path = insertModel.Path,
                ContentType = insertModel.ContentType,
                HttpMethod = insertModel.HttpMethod,
                SoapAction = insertModel.SoapAction,
                SuccessHttpStatusCode = insertModel.SuccessHttpStatusCode,
                FailedHttpStatusCode = insertModel.FailedHttpStatusCode,
                SuccessBody = insertModel.SuccessBody,
                FailedBody = insertModel.FailedBody,
                SuccessHeaders = insertModel.SuccessHeaders,
                FailedHeaders = insertModel.FailedHeaders,
                TimeOut = insertModel.TimeOut,
                State = insertModel.State,
                ModuleId = insertModel.ModuleId,
                ExecuteMode = insertModel.ExecuteMode,
                UserId = userId,
                UniqueIdentifier = insertModel.UniqueIdentifier,
            };
        }

        public ModuleApiModels.Index ToIndex()
        {
            return new ModuleApiModels.Index()
            {
                Id = Id,
                //CreationDate = CreationDate,
                Name = Name,
                Description = Description,
                Path = Path,
                ContentType = ContentType,
                HttpMethod = HttpMethod,
                SoapAction = SoapAction,
                SuccessHttpStatusCode = SuccessHttpStatusCode,
                FailedHttpStatusCode = FailedHttpStatusCode,
                SuccessBody = SuccessBody,
                FailedBody = FailedBody,
                SuccessHeaders = SuccessHeaders,
                FailedHeaders = FailedHeaders,
                TimeOut = TimeOut,
                State = State,
                ModuleId = ModuleId,
                ExecuteMode = ExecuteMode,
                UniqueIdentifier = UniqueIdentifier
            };
        }
        public ModuleApiData ToApiData()
        {
            return new ModuleApiData()
            {
                Id = Id,
                ModuleId = ModuleId,
                FullName = $"{ApiModule.Name} | {Name}"
            };
        }

        public CacheModuleApi ToCache()
        {
            return new CacheModuleApi()
            {
                ContentType = ContentType,
                Description = Description,
                ExecuteMode = ExecuteMode,
                FailedBody = FailedBody,
                FailedHeaders = FailedHeaders,
                FailedHttpStatusCode = FailedHttpStatusCode,
                HttpMethod = HttpMethod,
                ModuleId = ModuleId,
                Name = Name,
                Path = Path,
                Scenarios = Scenarios.Select(s => s.ToCache()).ToList(),
                SoapAction = SoapAction,
                State = State,
                SuccessBody = SuccessBody,
                SuccessHeaders = SuccessHeaders,
                SuccessHttpStatusCode = SuccessHttpStatusCode,
                TimeOut = TimeOut,
                UniqueIdentifier = UniqueIdentifier
            };
        }
    }
    public class ModuleApiWithRole : ObjectModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Path { get; set; }
        public string ContentType { get; set; }
        public HttpMethod HttpMethod { get; set; }
        public string SoapAction { get; set; }
        public HttpStatusCode SuccessHttpStatusCode { get; set; }
        public HttpStatusCode FailedHttpStatusCode { get; set; }
        public string SuccessBody { get; set; }
        public string FailedBody { get; set; }
        public string SuccessHeaders { get; set; }
        public string FailedHeaders { get; set; }
        public int? TimeOut { get; set; }
        public State State { get; set; }
        public long ModuleId { get; set; }
        public ExecuteMode ExecuteMode { get; set; }
        public string UniqueIdentifier { get; set; }
        public Role UserRole { get; set; }
        public virtual Module ApiModule { get; set; }
        public virtual List<Scenario> Scenarios { get; set; }
        public virtual Area Area { get; set; }
        public virtual User User { get; set; }
        public virtual Template Template { get; set; }
        public long? TemplateId { get; set; }
        public string GeneralKey { get; set; }
        public string PrivateKeyPem { get; set; }
        public string PrivateKey { get; set; }
        public string PublicKey { get; set; }
        public string PublicKeyPem { get; set; }


        public static ModuleApiWithRole Create(ModuleApi moduleApi)
        {
            return new ModuleApiWithRole()
            {
                Id = moduleApi.Id,
                Name = moduleApi.Name,
                Description = moduleApi.Description,
                Path = moduleApi.Path,
                ContentType = moduleApi.ContentType,
                HttpMethod = moduleApi.HttpMethod,
                SoapAction = moduleApi.SoapAction,
                SuccessHttpStatusCode = moduleApi.SuccessHttpStatusCode,
                FailedHttpStatusCode = moduleApi.FailedHttpStatusCode,
                SuccessBody = moduleApi.SuccessBody,
                FailedBody = moduleApi.FailedBody,
                SuccessHeaders = moduleApi.SuccessHeaders,
                FailedHeaders = moduleApi.FailedHeaders,
                TimeOut = moduleApi.TimeOut,
                State = moduleApi.State,
                ModuleId = moduleApi.ModuleId,
                ExecuteMode = moduleApi.ExecuteMode,
                UniqueIdentifier = moduleApi.UniqueIdentifier,
                UserId = moduleApi.UserId,
                AreaId = moduleApi.AreaId,
                UserRole = moduleApi.User.Role,
                TemplateId = moduleApi.TemplateId,
                GeneralKey = moduleApi.GeneralKey,
                PrivateKey = moduleApi.PrivateKey,
                PrivateKeyPem = moduleApi.PrivateKeyPem,
                PublicKey = moduleApi.PublicKey,
                PublicKeyPem = moduleApi.PublicKeyPem,
            };
        }

        public ModuleApiWithRoleModels.Index ToIndex()
        {
            return new ModuleApiWithRoleModels.Index()
            {
                Id = Id,
                //CreationDate = CreationDate,
                Name = Name,
                Description = Description,
                Path = Path,
                ContentType = ContentType,
                HttpMethod = HttpMethod,
                SoapAction = SoapAction,
                SuccessHttpStatusCode = SuccessHttpStatusCode,
                FailedHttpStatusCode = FailedHttpStatusCode,
                SuccessBody = SuccessBody,
                FailedBody = FailedBody,
                SuccessHeaders = SuccessHeaders,
                FailedHeaders = FailedHeaders,
                TimeOut = TimeOut,
                State = State,
                ModuleId = ModuleId,
                ExecuteMode = ExecuteMode,
                UniqueIdentifier = UniqueIdentifier,
                AreaId = AreaId,
                UserId = UserId,
                Role = UserRole,
                GeneralKey = GeneralKey,
                PrivateKey = PrivateKey,
                PrivateKeyPem = PrivateKeyPem,
                PublicKey = PublicKey,
                PublicKeyPem = PublicKeyPem,
                TemplateId = TemplateId,

            };
        }
    }

    public class DeserializeModuleApi
    {
        public ModuleApi ModuleApi { get; set; }
        public List<Scenario> Scenarios { get; set; }
        public List<Condition> Conditions { get; set; }
    }
}