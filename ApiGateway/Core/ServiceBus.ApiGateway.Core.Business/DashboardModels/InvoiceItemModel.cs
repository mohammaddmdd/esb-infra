using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class InvoiceItemModel
    {
        public InvoiceItemModel()
        {
            Prices = new List<InvoiceItemPricesModel>();
        }

        public int SubscriptionApiId { get; set; }
        public string ApiName { get; set; }
        public int ModuleApiId { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public List<InvoiceItemPricesModel> Prices { get; set; }
    }
}