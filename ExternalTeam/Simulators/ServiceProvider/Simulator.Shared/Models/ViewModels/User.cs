using Newtonsoft.Json;
using Simulator.Shared.Enums;
using Simulator.Shared.Resources;
using System.Collections.Generic;
using Newtonsoft.Json.Converters;
using System.ComponentModel.DataAnnotations;
using Simulator.Shared.Models.EntityModels;
using System;

namespace Simulator.Shared.Models.ViewModels
{
    public class UserModels
    {
        public class Base
        {
            public long Id { get; set; }

            [MaxLength(50, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public virtual string FirstName { get; set; }

            [MaxLength(50, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public virtual string LastName { get; set; }

            [MaxLength(50, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public virtual string UserName { get; set; }

            [MaxLength(50, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public virtual string Password { get; set; }

            //[Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public virtual string MobileNumber { get; set; }

            [MaxLength(4000, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Description { get; set; }

            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(State), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public State State { get; set; }

            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(Role), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public Role Role { get; set; }
            public int AreaId { get; set; }
        }
        public class BaseViewModel
        {
            public virtual long Id { get; set; }
            public  virtual string FirstName { get; set; }
            public  virtual string LastName { get; set; }
            public  virtual string UserName { get; set; }
            public  virtual string Password { get; set; }
            public virtual string MobileNumber { get; set; }
            public virtual string Description { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(State), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public State State { get; set; }

            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(Role), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public Role Role { get; set; }
            public int AreaId { get; set; }
            public string AreaName { get; set; }
        }

        public class SingleBase
        {
            public long Id { get; set; }

            [MaxLength(50, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public virtual string FirstName { get; set; }

            [MaxLength(50, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public virtual string LastName { get; set; }

            [MaxLength(50, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public virtual string UserName { get; set; }

            //[Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public virtual string MobileNumber { get; set; }

            [MaxLength(4000, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Description { get; set; }

            public int AreaId { get; set; }

            public virtual string Password { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(State), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public State State { get; set; }
            [JsonConverter(typeof(StringEnumConverter))]
            [EnumDataType(typeof(Role), ErrorMessageResourceName = "EnumErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public Role Role { get; set; }
        }
        public class Index : Base
        {
        }

        public class VmIndex : BaseViewModel
        {
            public User ToDb()
            {
                return new User()
                {
                    Id = Id,
                    FirstName = FirstName,
                    LastName = LastName,
                    MobileNumber = MobileNumber,
                    Password = Password,
                    UserName = UserName,
                    Description = Description,
                    State = State,
                    Role = Role,
                    AreaId = (int)AreaId,
                };
            }
        }

        public class UpSert : Base
        {
            public User ToDb()
            {
                return new User()
                {
                    Id = Id,
                    FirstName = FirstName,
                    LastName = LastName,
                    MobileNumber = MobileNumber,
                    Password = Password,
                    UserName = UserName,
                    Description = Description,
                    State = State,
                    Role = Role,
                    AreaId = AreaId,
                };
            }
        }
    }
}