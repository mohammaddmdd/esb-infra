using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Simulator.Shared.Enums;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Text;

namespace Simulator.Shared.Models.ViewModels
{
    public class ScenarioModels
    {
        public class Base
        {
            public long Id { get; set; }
            [MaxLength(50, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Name { get; set; }
            [MaxLength(4000, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Description { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(HttpStatusCode), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public HttpStatusCode HttpStatusCode { get; set; }
            public string ResponseBody { get; set; }
            [MaxLength(100, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string ContentType { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(State), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public State State { get; set; }
            [Range(1, int.MaxValue, ErrorMessageResourceName = "MinErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public long ApiId { get; set; }
            [MaxLength(4000, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string ResponseHeader { get; set; }
            public long UserId { get; set; }
            public int AreaId { get; set; }
            public string Postman { get; set; }
            public string ModuleApiName { get; set; }
            public string UserRoleId { get; set; }
        }

        public class Index : Base
        {}

        public class UpSert : Base
        {
            public Scenario ToDb()
            {
                return new Scenario()
                {
                    Name = Name,
                    Description = Description,
                    ModuleApiId = ApiId,
                    ContentType = ContentType,
                    HttpStatusCode = HttpStatusCode,
                    ResponseHeader = ResponseHeader,
                    ResponseBody = ResponseBody,
                    State = State,
                    Id = Id,
                    UserId = UserId,
                    AreaId= AreaId,
                    Postman = Postman
                };
            }
        }

        public class AggregateCondition
        {
            public string Body { get; set; }
            public string Header { get; set; }
            public string QueryString { get; set; }
        }
    }

    public class ScenarioWithRoleModels
    {
        public class Base: ScenarioModels.Base
        {
            public Role Role { get; set; }
        }

        public class Index : Base
        {
        }

    }
    #region Comments

    //public class Db : Base
    //{
    //    public virtual ModuleApiModels.Db ScenarioModuleApi { get; set; }
    //    public virtual List<ConditionModels.Db> Conditions { get; set; }
    //    public string ResponseHeader { get; set; }

    //    public static Db Set(UpSert insertModel)
    //    {
    //        return new Db()
    //        {
    //            Name = insertModel.Name,
    //            Description = insertModel.Description,
    //            ModuleApiId = insertModel.ModuleApiId,
    //            ContentType = insertModel.ContentType,
    //            HttpStatusCode = insertModel.HttpStatusCode,
    //            ResponseHeader = insertModel.ResponseHeader?.ToString(),
    //            ResponseBody = insertModel.ResponseBody,
    //            State = insertModel.State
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
    //        ModuleApiId = dbModel.ModuleApiId,
    //        ContentType = dbModel.ContentType,
    //        HttpStatusCode = dbModel.HttpStatusCode,
    //        ResponseHeader = dbModel.ResponseHeader != null ? JsonConvert.DeserializeObject<Dictionary<string, string>>(dbModel.ResponseHeader) : null,
    //        ResponseBody = dbModel.ResponseBody,
    //        State = dbModel.State
    //    };
    //}

    //public static AggregateCondition Set(Db dbModel)
    //{
    //    return new AggregateCondition()
    //    {
    //        Body = string.Join(',', dbModel.Conditions.Where(c => c.KeyCell == KeyCell.Body).Select(c => c.KeyValue)),
    //        Header = string.Join(',', dbModel.Conditions.Where(c => c.KeyCell == KeyCell.Header).Select(c => c.KeyValue)),
    //        QueryString = string.Join(',', dbModel.Conditions.Where(c => c.KeyCell == KeyCell.QueryString).Select(c => c.KeyValue))
    //    };
    //}

    #endregion
}