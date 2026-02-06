using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class InfraAppSettingsResponseModel
    {
        public Guid Id { get; set; }
        public string Path { get; set; }
        public string Value { get; set; }
    }
}
