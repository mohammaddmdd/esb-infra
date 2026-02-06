using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class TransactionId: BaseModel
    {
        [Key]
        public string Id { get; set; }
    }
}
