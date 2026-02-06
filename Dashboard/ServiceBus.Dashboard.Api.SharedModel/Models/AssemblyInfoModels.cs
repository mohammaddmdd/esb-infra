using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Models
{
    public class AssemblyBasicInfoModel
    {
        public int Id { get; set; }
        public string Path { get; set; }
        public string Name { get; set; }
        public string FullName { get; set; }
        public string Type { get; set; }
        public int? ParentId { get; set; }
        public string ParentName { get; set; }
        public string TypeName { get; set; }
    }

    public class SwaggerAssemblyBasicInfoModel : AssemblyBasicInfoModel
    {
        public string ParentType { get; set; }
        public string[] EnumValues { get; set; }
        public bool Nullable { get; set; }
    }
}
