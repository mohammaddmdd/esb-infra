using System.Xml.Serialization;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Core.SearchBlockAndUnblockLetter.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.BlockLetterVO")]
    public class BlockLetterVO
    {
        [XmlElement(ElementName = "operationName")]
        public string OperationName { get; set; }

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

        [XmlElement(ElementName = "deadline")]
        public string Deadline { get; set; }

        [XmlElement(ElementName = "causeCode")]
        public string CauseCode { get; set; }

        [XmlElement(ElementName = "organizationCode")]
        public string OrganizationCode { get; set; }

        [XmlElement(ElementName = "organizationDescription")]
        public string OrganizationDescription { get; set; }

        [XmlElement(ElementName = "organizationTitle")]
        public string OrganizationTitle { get; set; }

        [XmlElement(ElementName = "causeValue")]
        public string CauseValue { get; set; }

        [XmlElement(ElementName = "blockOrUnblockPassword")]
        public string BlockOrUnblockPassword { get; set; }

        [XmlElement(ElementName = "swiftCode")]
        public string SwiftCode { get; set; }

        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }

        [XmlElement(ElementName = "context")]
        public string Context { get; set; }

        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }

        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }

        [XmlElement(ElementName = "relatedLetterNumber")]
        public string RelatedLetterNumber { get; set; }

        [XmlElement(ElementName = "userCode")]
        public string UserCode { get; set; }

        [XmlElement(ElementName = "traceNumber")]
        public string TraceNumber { get; set; }
    }

    [XmlRoot(ElementName = "blockLetters")]
    public class BlockLetters
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.BlockLetterVO")]
        public List<BlockLetterVO> BlockLetterVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.BlockLetterReturnVO")]
    public class BlockLetterReturnVO : GeneralVO
    {
        [XmlElement(ElementName = "blockLetters")]
        public BlockLetters BlockLetters { get; set; }
    }
}