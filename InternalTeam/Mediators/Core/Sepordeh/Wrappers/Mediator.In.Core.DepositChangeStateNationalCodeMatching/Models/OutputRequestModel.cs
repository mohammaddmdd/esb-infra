using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.DepositChangeStateNationalCodeMatching.Models
{
    public class OutputRequestModel
    {
        public string NationalId { get; set; }
        public string DepositOrIbanNumber { get; set; }
    }
}
