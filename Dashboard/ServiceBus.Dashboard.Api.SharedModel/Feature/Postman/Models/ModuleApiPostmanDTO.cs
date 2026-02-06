using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Postman.Models
{
    public class ModuleApiPostmanDTO
    {
        public long Id { get; set; }

        public int ModuleId { get; set; }

        public int ModuleApiId { get; set; }

        public string Title { get; set; }
    }
}
