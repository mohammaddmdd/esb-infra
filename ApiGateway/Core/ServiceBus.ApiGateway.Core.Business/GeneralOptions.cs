using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business
{
    public class GeneralOptions
    {
        public string BankName { get; set; }
        public int? CommandTimeout { get; set; }

        public void Set(GeneralOptions generalOptions)
        {
            BankName = generalOptions.BankName;
            CommandTimeout = generalOptions.CommandTimeout;
        }
    }
}
