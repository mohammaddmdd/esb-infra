using System.Xml.Serialization;

namespace Quartz.models.Statement
{
    [XmlRoot(ElementName = "Stmt", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class Statement
    {
        /// <summary>
        /// شناسه یکتا
        /// </summary>
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string Identification { get; set; }

        /// <summary>
        /// تاریخ و زمان فایل تسویه شمسی
        /// YYYY-MM-DDThh:mm:ss
        /// </summary>
        [XmlElement(ElementName = "CreDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string CreationDateTime { get; set; }

        [XmlElement(ElementName = "Acct", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public Account Account { get; set; }

        [XmlElement(ElementName = "Bal", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public Balance Balance { get; set; }

        [XmlElement(ElementName = "Ntry", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public List<Entry> Entry { get; set; }
    }

    #region Account

    [XmlRoot(ElementName = "Acct", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class Account
    {
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public Identification Identification { get; set; }
      
        [XmlElement(ElementName = "Svcr", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public Servicer Servicer { get; set; }
    }

    #region Servicer

    [XmlRoot(ElementName = "Svcr", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class Servicer
    {
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public FinancialInstitutionIdentification FinInstnId { get; set; }
    }

    #region FinancialInstitutionIdentification

    [XmlRoot(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class FinancialInstitutionIdentification
    {
        [XmlElement(ElementName = "PrtryId", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public PrtryId PrtryId { get; set; }

        [XmlElement(ElementName = "BIC", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string BIC { get; set; }
    }

    #region PrtryId

    [XmlRoot(ElementName = "PrtryId", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class PrtryId
    {
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string Identification { get; set; }
    }

    #endregion

    #endregion

    #endregion

    #endregion

    #region Balance

    [XmlRoot(ElementName = "Bal", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class Balance
    {
        [XmlElement(ElementName = "Tp", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public BalanceType Type { get; set; }
        
        [XmlElement(ElementName = "Amt", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public BalanceAmount Amount { get; set; }
        
        [XmlElement(ElementName = "CdtDbtInd", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string CreditDebitIndicator { get; set; }
        
        [XmlElement(ElementName = "Dt", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public BalanceDate BalanceDate { get; set; }
    }

    #region BalanceType

    [XmlRoot(ElementName = "Tp", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class BalanceType
    {
        [XmlElement(ElementName = "Cd", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string Cd { get; set; }

        [XmlElement(ElementName = "PrtryCd", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string PrtryCd { get; set; }
    }

    #endregion

    #region BalanceAmount

    [XmlRoot(ElementName = "Amt", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class BalanceAmount
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        
        [XmlText]
        public string Text { get; set; }
    }
    #endregion

    #region BalanceDate

    [XmlRoot(ElementName = "Dt", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
   
    public class BalanceDate
    {
        [XmlElement(ElementName = "DtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string BalanceDateTime { get; set; }
    }

    #endregion

    #endregion

    #region Entry

    [XmlRoot(ElementName = "Ntry", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class Entry
    {
        [XmlElement(ElementName = "Amt", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public EntryAmount Amount { get; set; }
        
        [XmlElement(ElementName = "CdtDbtInd", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string CreditDebitIndicator { get; set; }
       
        [XmlElement(ElementName = "RvslInd", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string ReverseIndicator { get; set; }
       
        [XmlElement(ElementName = "Sts", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string Status { get; set; }
       
        [XmlElement(ElementName = "ValDt", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public ValueDate ValueDate { get; set; }
       
        [XmlElement(ElementName = "BkTxCd", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public BankTransactionCode BankTransactionCode { get; set; }
       
        [XmlElement(ElementName = "Chrgs", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public Charge Charge { get; set; }
      
        [XmlElement(ElementName = "TxDtls", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public TransactionDetails TransactionDetails { get; set; }
    }

    #region EntryAmount

    [XmlRoot(ElementName = "Amt", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class EntryAmount
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }

        [XmlText]
        public string Text { get; set; }
    }
    #endregion

    #region ValueDate

    [XmlRoot(ElementName = "ValDt", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class ValueDate
    {
        [XmlElement(ElementName = "DtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string DateTime { get; set; }
    }

    #endregion

    #region BankTransactionCode

    [XmlRoot(ElementName = "BkTxCd", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class BankTransactionCode
    {
        [XmlElement(ElementName = "Prtry", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public Prtry Prtry { get; set; }
    }

    #region Prtry

    [XmlRoot(ElementName = "Prtry", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class Prtry
    {
        [XmlElement(ElementName = "Cd", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string Code { get; set; }
    }

    #endregion

    #endregion

    #region Charge

    [XmlRoot(ElementName = "Chrgs", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class Charge
    {
        [XmlElement(ElementName = "Amt", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public ChargeAmount Amt { get; set; }

        [XmlElement(ElementName = "Tp", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public ChargeType ChargeType { get; set; }

        [XmlElement(ElementName = "Br", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string Br { get; set; }
    }

    #region ChargeAmount

    [XmlRoot(ElementName = "Amt", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class ChargeAmount
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }

        [XmlText]
        public string Text { get; set; }
    }

    #endregion

    #region ChargeType

    [XmlRoot(ElementName = "Tp", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class ChargeType
    {
        [XmlElement(ElementName = "Cd", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string Cd { get; set; }

        [XmlElement(ElementName = "PrtryCd", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string PrtryCd { get; set; }
    }

    #endregion

    #endregion

    #region TransactionDetails

    [XmlRoot(ElementName = "TxDtls", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class TransactionDetails
    {
        [XmlElement(ElementName = "Refs", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public References Refs { get; set; }

        [XmlElement(ElementName = "RltdAgts", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public RltdAgts RltdAgts { get; set; }
    }

    #region References

    [XmlRoot(ElementName = "Refs", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class References
    {
        [XmlElement(ElementName = "MsgId", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string MsgId { get; set; }
    }

    #endregion

    #endregion

    #endregion




    #region TransactionDetails


    #endregion

    #region TransactionDetails


    #endregion

    [XmlRoot(ElementName = "PrtryAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class PrtryAcct
    {
        [XmlElement(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public string Id { get; set; }
    }

    [XmlRoot(ElementName = "Id", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class Id
    {
        [XmlElement(ElementName = "PrtryAcct", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public PrtryAcct PrtryAcct { get; set; }
    }

 
    [XmlRoot(ElementName = "DbtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class DbtrAgt
    {
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public FinInstnId FinInstnId { get; set; }
    }

    [XmlRoot(ElementName = "CdtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class CdtrAgt
    {
        [XmlElement(ElementName = "FinInstnId", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public FinInstnId FinInstnId { get; set; }
    }

    [XmlRoot(ElementName = "RltdAgts", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
    public class RltdAgts
    {
        [XmlElement(ElementName = "DbtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public DbtrAgt DbtrAgt { get; set; }
      
        [XmlElement(ElementName = "CdtrAgt", Namespace = "urn:iso:std:iso:20022:tech:xsd:camt.053.001.01")]
        public CdtrAgt CdtrAgt { get; set; }
    } 
   
}
