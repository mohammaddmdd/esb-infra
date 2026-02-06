using Simulator.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using Simulator.Shared.Models.ViewModels;

namespace Simulator.Shared.Models.EntityModels
{
    public class Template : ObjectModel
    {
        //public TemplateKind Kind { get; set; }

        public string Kind { get; set; }
        public string Name { get; set; }
        public string Content { get; set; }
        public List<ModuleApi> ModuleApis { get; set; }
        public List<SPResponse> SPResponse { get; set; }

        public TemplateViewModels.Index ToIndex()
        {
            return new TemplateViewModels.Index()
            {
                Id = Id,
                Content = Content,
                AreaId = AreaId,
                Kind = Kind,
                Name = Name,
                UserId = UserId,
            };
        }
       
    }
}
