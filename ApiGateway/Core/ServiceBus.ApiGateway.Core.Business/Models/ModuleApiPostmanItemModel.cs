using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class ModuleApiPostmanItemModel
    {
        public long Id { get; set; }

        [ForeignKey("ModuleApiPostman")]
        public long ModuleApiPostmanId { get; set; }

        public ModuleApiPostmanModel ModuleApiPostman { get; set; }

        public string ItemBody { get; set; }

        public string Title { get; set; }

        public int? AcceptVersion { get; set; }

        public string Description { get; set; }

        public int UpdatedBy { get; set; }

        public DateTime UpdatedAt { get; set; }

        public static ModuleApiPostmanItemModel Set(ModuleApiPostmanItem model)
        {
            if (model == null) return null;

            return new ModuleApiPostmanItemModel
            {
                Id = model.Id,
                ItemBody = model.ItemBody,
                UpdatedBy = model.UpdatedBy,
                Description = model.Description,
                Title = model.Title,
                UpdatedAt = model.UpdatedAt,
                ModuleApiPostmanId = model.ModuleApiPostmanId,
                ModuleApiPostman = ModuleApiPostmanModel.Set(model.ModuleApiPostman),
                AcceptVersion = model.AcceptVersion
            };
        }
    }
}
