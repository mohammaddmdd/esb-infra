using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ModuleApiPostman : Entity
    {
        public ModuleApiPostman()
        {
            Items = new List<ModuleApiPostmanItem>();
        }

        [Key]
        public long Id { get; set; }

        public int ModuleId { get; set; }

        public int ModuleApiId { get; set; }

        public string Title { get; set; }

        public List<ModuleApiPostmanItem> Items { get; set; }
    }
}
