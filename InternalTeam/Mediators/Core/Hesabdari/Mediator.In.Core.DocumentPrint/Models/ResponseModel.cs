using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace Mediator.In.Core.DocumentPrint.Models
{
    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.DocumentItemVO")]
    public class DocumentItemVO
    {
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }

        [XmlElement(ElementName = "debtor")]
        public string Debtor { get; set; }

        [XmlElement(ElementName = "comment")]
        public string Comment { get; set; }

        [XmlElement(ElementName = "row")]
        public string Row { get; set; }

        [XmlElement(ElementName = "accountNumber")]
        public string AccountNumber { get; set; }

        [XmlElement(ElementName = "accountTitle")]
        public string AccountTitle { get; set; }

        [XmlElement(ElementName = "eqDocumentItemAmount")]
        public string EqDocumentItemAmount { get; set; }

        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }

        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }

        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }

        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }

        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "documentItems")]
    public class DocumentItems
    {
        [XmlElement(ElementName = "com.fanap.business.gl.valueobjects.DocumentItemVO")]
        public List<DocumentItemVO> DocumentItemVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.DocumentVO")]
    public class DocumentVO
    {
        [XmlElement(ElementName = "comment")]
        public string Comment { get; set; }

        [XmlElement(ElementName = "date")]
        public string Date { get; set; }

        [XmlElement(ElementName = "documentNumber")]
        public string DocumentNumber { get; set; }

        [XmlElement(ElementName = "documentItems")]
        public DocumentItems DocumentItems { get; set; }

        [XmlElement(ElementName = "currency")]
        public string Currency { get; set; }

        [XmlElement(ElementName = "status")]
        public string Status { get; set; }

        [XmlElement(ElementName = "relatedBranch")]
        public string RelatedBranch { get; set; }

        [XmlElement(ElementName = "issuer")]
        public string Issuer { get; set; }

        [XmlElement(ElementName = "confirmer")]
        public string Confirmer { get; set; }

        [XmlElement(ElementName = "serial")]
        public string Serial { get; set; }

        [XmlElement(ElementName = "manualId")]
        public string ManualId { get; set; }

        [XmlElement(ElementName = "sheetNumber")]
        public string SheetNumber { get; set; }

        [XmlElement(ElementName = "transactionNumber")]
        public string TransactionNumber { get; set; }

        [XmlElement(ElementName = "relatedBranchSamCode")]
        public string RelatedBranchSamCode { get; set; }

        [XmlElement(ElementName = "counterCode")]
        public string CounterCode { get; set; }

        [XmlElement(ElementName = "counterName")]
        public string CounterName { get; set; }

        [XmlElement(ElementName = "subSystem")]
        public string SubSystem { get; set; }

        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }

        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }

        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }

        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }

        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.gl.valueobjects.DocumentVO")]
        public List<DocumentVO> DocumentVO { get; set; }
    }

    [XmlRoot(ElementName = "entry")]
    public class Entry
    {
        [XmlElement(ElementName = "string")]
        public string String { get; set; }

        [XmlElement(ElementName = "list")]
        public List List { get; set; }

        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.AntiMoneyLaundryCustomerInfoVO")]
        public AntiMoneyLaundryCustomerInfoVO AntiMoneyLaundryCustomerInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.AntiMoneyLaundryCustomerInfoVO")]
    public class AntiMoneyLaundryCustomerInfoVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "firstName")]
        public string FirstName { get; set; }

        [XmlElement(ElementName = "lastName")]
        public string LastName { get; set; }

        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }

        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }

        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }

        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }

        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "documentPrints")]
    public class DocumentPrints
    {
        [XmlElement(ElementName = "entry")]
        public List<Entry> Entry { get; set; }

        public Entry GetValue(string name)
        {
            return Entry != null && Entry.Any(item => item.String.ToLower() == name.ToLower())
                ? Entry.SingleOrDefault(item => item.String.ToLower() == name.ToLower())
                : null;
        }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.DocumentPrintVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "documentPrints")]
        public DocumentPrints DocumentPrints { get; set; }
    }
}
