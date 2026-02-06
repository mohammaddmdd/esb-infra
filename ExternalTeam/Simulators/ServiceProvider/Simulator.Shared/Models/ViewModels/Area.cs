using Newtonsoft.Json;
using Simulator.Shared.Resources;
using Simulator.Shared.Models.EntityModels;
using System.ComponentModel.DataAnnotations;

namespace Simulator.Shared.Models.ViewModels
{
    public class AreaModels
    {
        public abstract class Base
        {
            public int Id { get; set; }
            [MaxLength(50, ErrorMessageResourceName = "MaxErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            [Required(ErrorMessageResourceName = "RequiredErrorMessage", ErrorMessageResourceType = typeof(MessageResource))]
            public string Name { get; set; }
        }
        public class Index : Base { }

        public class UpSert : Base
        {
            public Area ToDb()
            {
                return new Area()
                {
                    Id = Id,
                    Name = Name,
                };
            }
        }
    }
}