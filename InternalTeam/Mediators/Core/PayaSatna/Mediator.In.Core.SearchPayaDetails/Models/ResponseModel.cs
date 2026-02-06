using System;
using System.Xml.Serialization;
using System.Collections.Generic;
namespace Mediator.In.Core.SearchPayaDetails
{
    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.SearchAchDetailsVO")]
    public class SearchAchDetailsVO
    {
        [XmlElement(ElementName = "endNew")] //
        public string EndNew { get; set; }
        [XmlElement(ElementName = "execDate")] //
        public string ExecDate { get; set; }
        [XmlElement(ElementName = "amount")] //
        public string Amount { get; set; }
        [XmlElement(ElementName = "accsheb")] //
        public string Accsheb { get; set; }
        [XmlElement(ElementName = "bank")] //
        public string Bank { get; set; }
        [XmlElement(ElementName = "branch")] //
        public string Branch { get; set; }
        [XmlElement(ElementName = "state")] //
        public string State { get; set; }
        [XmlElement(ElementName = "newFormatState")] //
        public string NewFormatState { get; set; }
        [XmlElement(ElementName = "srcComment")] //
        public string SrcComment { get; set; }
        [XmlElement(ElementName = "datetime")] //
        public string Datetime { get; set; }
        [XmlElement(ElementName = "acc")] //
        public string Acc { get; set; }
        [XmlElement(ElementName = "sheb")] //
        public string Sheb { get; set; }
        [XmlElement(ElementName = "accname")] //
        public string Accname { get; set; }
        [XmlElement(ElementName = "branchId")]
        public string BranchId { get; set; }
        [XmlElement(ElementName = "documentNumber")]
        public string DocumentNumber { get; set; }
        [XmlElement(ElementName = "transactionNumber")]
        public string TransactionNumber { get; set; }
        [XmlElement(ElementName = "destBankCode")]
        public string DestBankCode { get; set; }
        [XmlElement(ElementName = "destBankName")]
        public string DestBankName { get; set; }
        [XmlElement(ElementName = "txid")]
        public string Txid { get; set; }
        [XmlElement(ElementName = "transferMoneyBillNumber")]
        public string TransferMoneyBillNumber { get; set; }
        [XmlElement(ElementName = "persianState")]
        public string PersianState { get; set; }
        [XmlElement(ElementName = "foreignState")]
        public string ForeignState { get; set; }
        [XmlElement(ElementName = "srcTMBillNumber")]
        public string SrcTMBillNumber { get; set; }
        [XmlElement(ElementName = "registerTime")]
        public string RegisterTime { get; set; }

        

    }

    [XmlRoot(ElementName = "achDetailsVOS")]
    public class AchDetailsVOS
    {
        [XmlElement(ElementName = "com.fanap.business.ach.valueobjects.SearchAchDetailsVO")]
        public List<SearchAchDetailsVO> SearchAchDetailsVOs { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.SearchACHReturnResult")]
    public class SearchACHReturnResult
    {
        [XmlElement(ElementName = "achDetailsVOS")]
        public AchDetailsVOS AchDetailsVOS { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

}