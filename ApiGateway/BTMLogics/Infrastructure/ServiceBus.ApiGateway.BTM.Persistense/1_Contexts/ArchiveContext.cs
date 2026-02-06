using Microsoft.Extensions.Configuration;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts
{
    public class ArchiveContext : TransactionsContext
    {
        public ArchiveContext(string cConnectionString) : base(cConnectionString, null)
        {
        }
    }
}
