using System;
using System.Collections.Generic;

namespace Fanap.IPG.Common.InfoObject
{
    public class GroupReport
    {
        public Int64 GroupId{ get; set; }
        public Int64 MerchantId{ get; set; }
        public  string MerchantName{ get; set; }
        public  string GroupName { get; set; }
        public  List<MerchantTransactionInfoViewModel> MerchantsTransactionInfo { get; set; }
        public  MerchantTransactionInfoViewModel SelectedReportItem { get; set; }
    }
}
