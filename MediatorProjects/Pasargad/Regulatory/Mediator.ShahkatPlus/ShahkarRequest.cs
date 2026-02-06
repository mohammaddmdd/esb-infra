using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.ShahkatPlus
{
    public class ShahkarRequest
    {
        public string RequestId { get; set; }
        public string ServiceNumber { get; set; }
        public int ServiceType { get; set; }
        public int IdentificationType { get; set; }
        public string IdentificationNo { get; set; }
    }
}
