using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Postman.Models
{
    public class ModuleApiPostmanItemDTO
    {
        public long Id { get; set; }

        public int ModuleApiPostmanId { get; set; }

        public string ItemBody { get; set; }

        public string Title { get; set; }

        public int? AcceptVersion { get; set; }

        public string Description { get; set; }

        public int UpdatedBy { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}