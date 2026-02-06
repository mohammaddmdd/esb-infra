using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.PackageTransactionsReport
{
    public class ResponseModel
    {
        public string ErrorMsg { get; set; }
        public string Message { get; set; }
        public string Result { get; set; }
        public List<Transactions> Transactions { get; set; }
    }
    public class Transactions
    {
        public string TEL_NUM { get; set; }
        public string PAY_DATE { get; set; }
        public string PAY_TIME { get; set; }
        public string PACKAGE_AMOUNT { get; set; }
        public string PACKAGE_TYPE { get; set; }
        public string PAY_STATUS { get; set; }
        public string RESPONSE_DESC { get; set; }
    }
}
