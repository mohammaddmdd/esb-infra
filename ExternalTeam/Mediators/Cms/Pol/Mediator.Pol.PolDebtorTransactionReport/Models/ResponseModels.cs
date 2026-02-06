using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Pol.PolDebtorTransactionReport.Models
{
    [XmlRoot(ElementName = "com.fanap.pol.valueobjects.service.response.transaction.PolDebtorTransactionReportServiceVO")]
    public class PolDebtorTransactionReportServiceVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "iBAN")]
        public string IBAN { get; set; }
        [XmlElement(ElementName = "destIBAN")]
        public string DestIBAN { get; set; }
        [XmlElement(ElementName = "debtorName")]
        public string DebtorName { get; set; }
        [XmlElement(ElementName = "creditorName")]
        public string CreditorName { get; set; }
        [XmlElement(ElementName = "originalAmount")]
        public double OriginalAmount { get; set; }
        [XmlElement(ElementName = "amount")]
        public double Amount { get; set; }
        [XmlElement(ElementName = "originalFeeAmount")]
        public double OriginalFeeAmount { get; set; }
        [XmlElement(ElementName = "feeAmount")]
        public double FeeAmount { get; set; }
        [XmlElement(ElementName = "date")]
        public string Date { get; set; }
        [XmlElement(ElementName = "time")]
        public string Time { get; set; }
        [XmlElement(ElementName = "state")]
        public int State { get; set; }
        [XmlElement(ElementName = "terminalType")]
        public int TerminalType { get; set; }
        [XmlElement(ElementName = "referenceNumber")]
        public string ReferenceNumber { get; set; }
        [XmlElement(ElementName = "transactionIdentification")]
        public string TransactionIdentification { get; set; }
        [XmlElement(ElementName = "origtransactionIdentification")]
        public string OrigtransactionIdentification { get; set; }
        [XmlElement(ElementName = "transactionType")]
        public int TransactionType { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
    }

    [XmlRoot(ElementName = "transactions")]
    public class Transactions
    {
        [XmlElement(ElementName = "com.fanap.pol.valueobjects.service.response.transaction.PolDebtorTransactionReportServiceVO")]
        public List<PolDebtorTransactionReportServiceVO> PolDebtorTransactionReportServiceVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.pol.valueobjects.service.response.transaction.PolDebtorTransactionReportResponseVO")]
    public class Response
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "transactions")]
        public Transactions Transactions { get; set; }
    }
}



