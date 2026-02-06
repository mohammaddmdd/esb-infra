using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Core.GetLetterBlockDeposit
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.BlockLetterVO")]
    public class BlockLetterVO
    {
        [XmlElement(ElementName = "letterIdentifier")]
        public string LetterIdentifier { get; set; }
        [XmlElement(ElementName = "receiptDate")]
        public string ReceiptDate { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
        [XmlElement(ElementName = "number")]
        public string Number { get; set; }
        [XmlElement(ElementName = "date")]
        public string Date { get; set; }
        [XmlElement(ElementName = "causeCode")]
        public string CauseCode { get; set; }
        [XmlElement(ElementName = "causeValue")]
        public string CauseValue { get; set; }
        [XmlElement(ElementName = "swiftCode")]
        public string SwiftCode { get; set; }
        [XmlElement(ElementName = "context")]
        public string Context { get; set; }
        [XmlElement(ElementName = "blockOrUnblockPassword")]
        public string BlockOrUnblockPassword { get; set; }
    }

    [XmlRoot(ElementName = "blockLetters")]
    public class BlockLetters
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.BlockLetterVO")]
        public List<BlockLetterVO> BlockLetterVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.BlockLetterReturnVO")]
    public class BlockLetterReturnVO
    {
        [XmlElement(ElementName = "blockLetters")]
        public BlockLetters BlockLetters { get; set; }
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
