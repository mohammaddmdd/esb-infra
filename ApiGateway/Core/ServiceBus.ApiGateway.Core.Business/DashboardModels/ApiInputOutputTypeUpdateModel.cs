using System;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ApiInputOutputTypeUpdateModel
    {
        public Guid Id { get; set; }
        public Guid BankId { get; set; }
        public string Description { get; set; }
        public string Cs { get; set; }
        public bool IsOutput { get; set; }
        public bool IsActive { get; set; }

    }
}
