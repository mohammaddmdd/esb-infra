using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Hamyari.GetOpenedDeposits
{
    public class ResponseModel
    {
        public string DepositNumber { get; set; }
        public Kanon Kanon { get; set; }
    }
    public class Kanon
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
    }
}
