using ServiceBus.Dashboard.Feature.Clients.Models;
using System;

namespace ServiceBus.Dashboard.Feature.ClientBusinessRuleAccesses.Models
{
    
    public class ClientBusinessRuleAccessDTO
    {
        public Guid Id { get; set; }
        public int ParentId { get; set; }
        public int ChildId { get; set; }
        public ClientDTO Child { get; set; }
        public bool CanCreate { get; set; } = false;
        public bool CanRead { get; set; } = false;
        public bool CanUpdate { get; set; } = false;
        public bool CanUpdateMetaData { get; set; } = false;
        public bool CanDelete { get; set; } = false;

    }
}