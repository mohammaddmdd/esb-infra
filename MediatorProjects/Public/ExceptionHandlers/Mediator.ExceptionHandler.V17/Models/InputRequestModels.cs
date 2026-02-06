using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.ExceptionHandler.V17.Models
{
    public class InputRequest
    {
        public string Iban { get; set; }
        public string PaymentCode { get; set; }
        public string ReferenceNumber { get; set; }
    }
}
