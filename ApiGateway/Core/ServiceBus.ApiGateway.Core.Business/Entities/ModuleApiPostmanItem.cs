using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ModuleApiPostmanItem : Entity
    {
        [Key]
        public long Id { get; set; }

        [ForeignKey("ModuleApiPostman")]
        public long ModuleApiPostmanId { get; set; }

        public ModuleApiPostman ModuleApiPostman { get; set; }

        public string ItemBody { get; set; }

        public string Title { get; set; }

        public int? AcceptVersion { get; set; }

        public string Description { get; set; }
    }
}
