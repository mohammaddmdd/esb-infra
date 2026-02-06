using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ClientBusinessRuleAccess
    {
        public ClientBusinessRuleAccess()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        public Guid Id { get; set; }
        public int? ParentId { get; set; }
        public int? ChildId { get; set; }
        public bool CanCreate { get; set; } = false;
        public bool CanRead { get; set; } = false;
        public bool CanUpdate { get; set; } = false;
        public bool CanUpdateMetaData { get; set; } = false;
        public bool CanDelete { get; set; } = false;

        public Client Child { get; set; }
        //public Client Parent { get; set; }

    }
}