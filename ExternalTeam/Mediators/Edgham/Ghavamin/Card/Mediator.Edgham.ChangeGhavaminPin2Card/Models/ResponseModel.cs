using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Edgham.ChangeGhavaminPin2Card.Models
{
    public class Response
    {
        public string ResponseCode { get; set; }
        public string ResponseDesc { get; set; }
        public string ExpireDate { get; set; }
        public string Cvv2 { get; set; }
    }
}
