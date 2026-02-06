using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.CauseTypeValidation.Wrapper.Models
{
    public class OutputRequestModel
    {
        public string CauseTypeCode { get; set; }

        public List<Item> Items { get; set; }
    }
    public class Item
    {
        public string DepositOrIban { get; set; }

        public bool IsDebtor { get; set; }

        public bool IsExternal { get; set; }

        public List<Customer> Customers { get; set; }
    }

    public class Customer
    {
        public string CustomerNumber { get; set; }

        public string NationalCode { get; set; }

        public string Relation { get; set; }
    }

}
