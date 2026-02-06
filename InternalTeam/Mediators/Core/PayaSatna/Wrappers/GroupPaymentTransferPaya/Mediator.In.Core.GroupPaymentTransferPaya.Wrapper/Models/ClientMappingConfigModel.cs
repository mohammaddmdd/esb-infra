using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.GroupPaymentTransferPaya.Wrapper.Models
{
    public class ClientMappingConfigModel
    {
        public string ApiKey { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Branch { get; set; }
        public string Ip { get; set; }
        public string Client { get; set; }
        public string PersonnelCode { get; set; }
    }
}
