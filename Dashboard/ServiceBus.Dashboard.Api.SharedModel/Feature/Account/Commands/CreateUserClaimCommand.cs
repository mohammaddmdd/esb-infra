using System.Collections.Generic;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Customers.Commands
{
    public class CreateUserClaimCommand
    {
        public int UserId { get; set; }
        public List<string> Claims { get; set; }
    }
}