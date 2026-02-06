using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class RequestCache : Entity
    {
        public RequestCache()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();

            var dateTime = DateTime.Now;
            CreatedAt = dateTime;
            UpdatedAt = dateTime;
            Version = 1;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set; }
        public Nullable<int> ModuleApiId { get; set; }
        public string ResponseBody { get; set; }
        public string RequestId { get; set; }
        public Nullable<int> HttpStatusCode { get; set; }
        public string RequestBody { get; set; }
        public DateTime ExpireDateTime { get; set; }
        public string CacheKey { get; set; }
        public string ContentType { get; set; }
        public string ResponsHeader { get; set; }
        public bool IsClientCache { get; set; }
    }
}
