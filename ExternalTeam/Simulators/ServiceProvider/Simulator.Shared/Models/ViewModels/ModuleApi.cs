using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Simulator.Shared.Enums;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net;
using System.Text;
using HttpMethod = Simulator.Shared.Enums.HttpMethod;

namespace Simulator.Shared.Models.ViewModels
{
    public class ModuleApiModels
    {
        public abstract class Base
        {
            public long Id { get; set; }
            [MaxLength(4000, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Name { get; set; }
            [MaxLength(4000, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Description { get; set; }
            [MaxLength(4000, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            //[Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Path { get; set; }
            [MaxLength(100, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string ContentType { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [EnumDataType(typeof(HttpMethod), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public HttpMethod HttpMethod { get; set; }
            [MaxLength(500, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string SoapAction { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(HttpStatusCode), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public HttpStatusCode SuccessHttpStatusCode { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(HttpStatusCode), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public HttpStatusCode FailedHttpStatusCode { get; set; }
            public string SuccessBody { get; set; }
            public string FailedBody { get; set; }
            public string SuccessHeaders { get; set; }
            public string FailedHeaders { get; set; }
            public int? TimeOut { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(State), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public State State { get; set; }
            [Range(1, int.MaxValue, ErrorMessageResourceName = "MinErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public long ModuleId { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(ExecuteMode), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public ExecuteMode ExecuteMode { get; set; }
            [MaxLength(450, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string UniqueIdentifier { get; set; }
            public long UserId { get; set; }
            public int AreaId { get; set; }

            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public long TemplateId { get; set; }
            public string GeneralKey { get; set; }
            public string PrivateKeyPem { get; set; }
            public string PrivateKey { get; set; }
            public string PublicKey { get; set; }
            public string PublicKeyPem { get; set; }
        }

        public class Index : Base
        {

        }

        public class UpSert : Base
        {
            public ModuleApi ToDb()
            {
                return new ModuleApi()
                {
                    Id = Id,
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
                    UserId = UserId,
                    AreaId = AreaId,
                    TemplateId = TemplateId,
                    PrivateKeyPem = PrivateKeyPem,
                    PublicKeyPem = PublicKeyPem,
                    PrivateKey = PrivateKey,
                    PublicKey = PublicKey,
                    GeneralKey = GeneralKey,
                };
            }
        }

        #region Comments

        //public class Db : Base
        //{
        //    //public virtual ModuleModels.Db ApiModule { get; set; }
        //    public virtual List<ScenarioModels.Db> Scenarios { get; set; }           

        //    public static Db Set(UpSert insertModel)
        //    {
        //        return new Db()
        //        {
        //            Name = insertModel.Name,
        //            Description = insertModel.Description,
        //            Path = insertModel.Path,
        //            ContentType = insertModel.ContentType,
        //            HttpMethod = insertModel.HttpMethod,
        //            SoapAction = insertModel.SoapAction,
        //            SuccessHttpStatusCode = insertModel.SuccessHttpStatusCode,
        //            FailedHttpStatusCode = insertModel.FailedHttpStatusCode,
        //            SuccessBody = insertModel.SuccessBody,
        //            FailedBody = insertModel.FailedBody,
        //            SuccessHeaders = insertModel.SuccessHeaders,
        //            FailedHeaders = insertModel.FailedHeaders,
        //            TimeOut = insertModel.TimeOut,
        //            State = insertModel.State,
        //            ModuleId = insertModel.ModuleId,
        //            ExecuteMode = insertModel.ExecuteMode
        //        };
        //    }
        //}

        //public static Index Set(Db dbModel)
        //{
        //    return new Index()
        //    {
        //        Id = dbModel.Id,
        //        CreationDate = dbModel.CreationDate,
        //        Name = dbModel.Name,
        //        Description = dbModel.Description,
        //        Path = dbModel.Path,
        //        ContentType = dbModel.ContentType,
        //        HttpMethod = dbModel.HttpMethod,
        //        SoapAction = dbModel.SoapAction,
        //        SuccessHttpStatusCode = dbModel.SuccessHttpStatusCode,
        //        FailedHttpStatusCode = dbModel.FailedHttpStatusCode,
        //        SuccessBody = dbModel.SuccessBody,
        //        FailedBody = dbModel.FailedBody,
        //        SuccessHeaders = dbModel.SuccessHeaders,
        //        FailedHeaders = dbModel.FailedHeaders,
        //        TimeOut = dbModel.TimeOut,
        //        State = dbModel.State,
        //        ModuleId = dbModel.ModuleId,
        //        ExecuteMode = dbModel.ExecuteMode
        //    };
        //}

        #endregion
    }


    public class ModuleApiWithRoleModels
    {
        public abstract class Base
        {
            public long Id { get; set; }
            [MaxLength(4000, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Name { get; set; }
            [MaxLength(4000, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Description { get; set; }
            [MaxLength(4000, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Path { get; set; }
            [MaxLength(100, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string ContentType { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [EnumDataType(typeof(HttpMethod), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public HttpMethod HttpMethod { get; set; }
            [MaxLength(500, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string SoapAction { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(HttpStatusCode), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public HttpStatusCode SuccessHttpStatusCode { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(HttpStatusCode), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public HttpStatusCode FailedHttpStatusCode { get; set; }
            public string SuccessBody { get; set; }
            public string FailedBody { get; set; }
            public string SuccessHeaders { get; set; }
            public string FailedHeaders { get; set; }
            public int? TimeOut { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(State), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public State State { get; set; }
            [Range(1, int.MaxValue, ErrorMessageResourceName = "MinErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public long ModuleId { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(ExecuteMode), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public ExecuteMode ExecuteMode { get; set; }
            [MaxLength(450, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string UniqueIdentifier { get; set; }
            public long UserId { get; set; }
            public int AreaId { get; set; }
            public Role Role { get; set; }

            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public long? TemplateId { get; set; }
            public string GeneralKey { get; set; }
            public string PrivateKeyPem { get; set; }
            public string PrivateKey { get; set; }
            public string PublicKey { get; set; }
            public string PublicKeyPem { get; set; }
        }

        public new class Index : Base { }

    }

    public class ModuleApiData
    {
        public long Id { get; set; }
        public long ModuleId { get; set; }
        public string FullName { get; set; }
    }
}