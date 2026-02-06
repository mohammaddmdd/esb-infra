using Newtonsoft.Json;
using Simulator.Shared.Resources;
using Simulator.Shared.Models.EntityModels;
using System.ComponentModel.DataAnnotations;

namespace Simulator.Shared.Models.ViewModels
{
    public class ApiKeyModels
    {
        public abstract class Base
        {
            public long Id { get; set; }
            [MaxLength(50, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Value { get; set; }
            public int AreaId { get; set; }
            public string AreaName { get; set; }
        }
        public class Index : Base { }

        public class UpSert : Base
        {
            public ApiKey ToDb()
            {
                return new ApiKey()
                {
                    Id = Id,
                    Value = Value,
                    AreaId = AreaId,
                };
            }
        }
    }
}