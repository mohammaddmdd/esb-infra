using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Simulator.Shared.Enums;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Resources;
using System.ComponentModel.DataAnnotations;

namespace Simulator.Shared.Models.ViewModels
{
    public class ModuleModels
    {
        public abstract class Base
        {
            public long Id { get; set; }
            [MaxLength(50, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Name { get; set; }

            [MaxLength(4000, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Description { get; set; }

            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(State), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public State State { get; set; }

            public long UserId { get; set; }
            public int AreaId { get; set; }
        }


        public class Index : Base
        {

        }

        public class UpSert : Base
        {
            public Module ToDb()
            {
                return new Module()
                {
                    Id = Id,
                    Name = Name,
                    Description = Description,
                    State = State,
                    AreaId = AreaId,
                    UserId = UserId,

                };
            }
        }
        public class URL
        {
            [MaxLength(500, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Path { get; set; }
        }

        public class Simulate
        {
            public string ModuleName { get; set; }
            public string ModuleSection { get; set; }
            public string SoapAction { get; set; }
            public string ApiName { get; set; }
            public string ApiUrl { get; set; }
            public string RequestBody { get; set; }
            public string ResponseBody { get; set; }
            public bool IsSuccessStatusCode { get; set; }
            public int HttpStatusCode { get; set; }
            public string MethodType { get; set; }
        }

        #region Comments

        //public class Db : Base
        //{
        //    public virtual List<ModuleApiModels.Db> ModuleApis { get; set; }            

        //    public static Db Set(UpSert insertModel)
        //    {
        //        return new Db()
        //        {
        //            Name = insertModel.Name,
        //            Description = insertModel.Description,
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
        //        State = dbModel.State
        //    };
        //}

        #endregion
    }

    public class ModuleWithRoleModels
    {
        public abstract class Base
        {
            public long Id { get; set; }
            [MaxLength(50, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Name { get; set; }

            [MaxLength(4000, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Description { get; set; }

            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(State), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public State State { get; set; }

            public long UserId { get; set; }
            public int? AreaId { get; set; }
            public Role Role { get; set; }
        }


        public class Index : Base
        {

        }
    }

}