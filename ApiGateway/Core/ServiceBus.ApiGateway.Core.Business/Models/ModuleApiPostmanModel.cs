using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class ModuleApiPostmanModel
    {
        public long Id { get; set; }

        public int ModuleId { get; set; }

        public int ModuleApiId { get; set; }

        public string Title { get; set; }

        public List<ModuleApiPostmanItem> Items { get; set; }

        public static ModuleApiPostmanModel Set(ModuleApiPostman model)
        {
            if (model == null) return null;

            return new ModuleApiPostmanModel
            {
                Id = model.Id,
                ModuleApiId = model.ModuleApiId,
                ModuleId = model.ModuleId,
                Title = model.Title,
                Items = model.Items
            };
        }
    }
}
