using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class SystemSetting : Entity
    {
        [Key]
        public int Id { get; set; }
        public string EncryptionKey { get; set; }
    }
}
