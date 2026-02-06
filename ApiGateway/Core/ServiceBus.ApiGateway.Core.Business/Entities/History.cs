using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class History
    {
        public History()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        public Guid Id { get; set; }
        public string EntityType { get; set; }
        public string EntityId { get; set; }
        public string ReferenceId { get; set; }
        public string Action { get; set; }
        public int? UserId { get; set; }
        public string AuditDetail { get; set; }
        public string NewData { get; set; }
        public string OldData { get; set; }
        public DateTime? Date { get; set; }
    }
}
