using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Fanap.IPG.Common.Models.PaymentServices
{
    public class GetInsuredBillCompanyModel
    {
        public string BillID { get; set; }
        public string PayId { get; set; }
        public string Terminal { get; set; }
    }
}
