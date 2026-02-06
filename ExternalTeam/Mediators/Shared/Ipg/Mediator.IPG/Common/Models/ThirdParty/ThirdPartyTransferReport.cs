using Fanap.IPG.Common.Models.Common;

namespace Fanap.IPG.Common.Models.ThirdParty
{
    public class CardTransferReportModel
    {
        public string TransDate { get; set; }
        public string BankName { get; set; }
        public bool IsSuccess { get; set; }
        public decimal Amount { get; set; }
        public string SrcCardNumber { get; set; }
        public string DestCardNumber { get; set; }
        public int SequenceCounter { get; set; }
        public long ReferenceNumber { get; set; }
        public int  Terminal { get; set; }
        public string MobileNumber { get; set; }
        public string ClientIp { get; set; }
        public string DeviceId { get; set; }
        public string UserAgent { get; set; }
        /// <summary>
        /// ANDROID, IOS, WEB 
        /// </summary>
        public string Platform { get; set; }    
        public string DesCardName { get; set; }
        public string State { get; set; }
    }

    public class ThirdPartyTransferReportModel
    {
        public string TransDate { get; set; }
        public string BankName { get; set; }
        public bool IsSuccess { get; set; }
        public decimal Amount { get; set; }
        public string SrcCardNumber { get; set; }
        public string DestCardNumber { get; set; }
        public int SequenceCounter { get; set; }
        public decimal ReferenceNumber { get; set; }
        public int  Terminal { get; set; }
        public string MobileNumber { get; set; }
        public string ClientIp { get; set; }
        public string DeviceId { get; set; }
        public string UserAgent { get; set; }
        /// <summary>
        /// ANDROID, IOS, WEB 
        /// </summary>
        public string Platform { get; set; }    
        public string DesCardName { get; set; }
    }

    public class ThirdPartyTransferReportFilterModel
    {
        public string SrcCardNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public string FromDate{ get; set; }
        public string ToDate{ get; set; }
    }

}
