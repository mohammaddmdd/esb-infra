using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace Fanap.IPG.Common.IPGApplication
{
    public interface ITopupProductModel
    {
        int Company { get; set; }
        string VerifyIndex { get; set; }
        string ChargeType { get; set; }
        string Desc { get; set; }
        string AcceptableAmounts { get; set; }
        int Tax { get; set; }
        bool IsActive { get; set; }  
        bool IsVoucher { get; set; }

    }

    public class TopupProductModel:ITopupProductModel
    {
        public int Company { get; set; }
        public string VerifyIndex { get; set; }
        public string ChargeType { get; set; }
        public string Desc { get; set; }
        public string AcceptableAmounts { get; set; }
        public int Tax { get; set; }
        public bool IsActive { get; set; }
        public bool IsVoucher { get; set; }
    }
}
