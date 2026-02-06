using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ModuleApiCacheItem : Entity
    {
        public ModuleApiCacheItem()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        [Key]
        public Guid Id { get; set; }
        [ForeignKey("ModuleApi")]
        public int ModuleApiId { get; set; }
        public string InputSelectorString { get; set; }
        public ModuleApi ModuleApi { get; set; }

    }
}