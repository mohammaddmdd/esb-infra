using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Pol.PolPacs004.Models
{
    [XmlRoot(ElementName = "OrgnlTxRef")]
    public class OriginalTransactionReference
    {
        [XmlElement(ElementName = "IntrBkSttlmDt")]
        public string InterbankSettlementDate { get; set; }
        [XmlElement(ElementName = "PmtTpInf")]
        public PaymentTypeInformation PaymentTypeInformation { get; set; }
        [XmlElement(ElementName = "Purp")]
        public Purpose Purpose { get; set; }
        [XmlElement(ElementName = "	UltmtDbtr")]
        public UltimateDebtor UltimateDebtor { get; set; }
        [XmlElement(ElementName = "UltmtCdtr")]
        public UltimateCreditor UltimateCreditor { get; set; }
        [XmlElement(ElementName = "RmtInf")]
        public RemittanceInformation RemittanceInformation { get; set; }
        [XmlElement(ElementName = "Dbtr")]
        public Debtor Debtor { get; set; }
        [XmlElement(ElementName = "DbtrAcct")]
        public DebtorAccount DebtorAccount { get; set; }
        [XmlElement(ElementName = "DbtrAgt")]
        public DebtorAgent DebtorAgent { get; set; }
        [XmlElement(ElementName = "CdtrAgt")]
        public CreditorAgent CreditorAgent { get; set; }
        [XmlElement(ElementName = "Cdtr")]
        public Creditor Creditor { get; set; }
        [XmlElement(ElementName = "CdtrAcct")]
        public CreditorAccount CreditorAccount { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("originalInterBankSettlementDate", InterbankSettlementDate);

            PaymentTypeInformation?.AddToDictionary(dictionary);
            Purpose?.AddToDictionary(dictionary);
            UltimateDebtor?.AddToDictionary(dictionary);
            Debtor?.AddToDictionary(dictionary);
            DebtorAccount?.AddToDictionary(dictionary);
            DebtorAgent?.AddToDictionary(dictionary);
            CreditorAgent?.AddToDictionary(dictionary);
            Creditor?.AddToDictionary(dictionary);
            CreditorAccount?.AddToDictionary(dictionary);
            UltimateCreditor?.AddToDictionary(dictionary);
            RemittanceInformation?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(InterbankSettlementDate))
                throw new MediatorException("TxInf_OrgnlTxRef_IntrBkSttlmDt is empty", 1038);

            if (PaymentTypeInformation == null)
                throw new MediatorException("TxInf_OrgnlTxRef_PmtTpInf is null", 1038);

            if (Purpose == null)
                throw new MediatorException("TxInf_OrgnlTxRef_Purp is null", 1038);

            if (Debtor == null)
                throw new MediatorException("TxInf_OrgnlTxRef_Dbtr is null", 1038);

            if (DebtorAccount == null)
                throw new MediatorException("TxInf_OrgnlTxRef_DbtrAcct is null", 1038);

            if (DebtorAgent == null)
                throw new MediatorException("TxInf_OrgnlTxRef_DbtrAgt is null", 1038);

            if (CreditorAgent == null)
                throw new MediatorException("TxInf_OrgnlTxRef_CdtrAgt is null", 1038);

            if (Creditor == null)
                throw new MediatorException("TxInf_OrgnlTxRef_Cdtr is null", 1038);

            if (CreditorAccount == null)
                throw new MediatorException("TxInf_OrgnlTxRef_CdtrAcct is null", 1038);

            PaymentTypeInformation.Validate();
            Purpose.Validate();
            Debtor.Validate();
            DebtorAccount.Validate();
            DebtorAgent.Validate();
            CreditorAgent.Validate();
            Creditor.Validate();
            CreditorAccount.Validate();
        }
    }

    #region PaymentTypeInformation

    [XmlRoot(ElementName = "PmtTpInf")]
    public class PaymentTypeInformation
    {
        [XmlElement(ElementName = "SvcLvl")]
        public ServiceLevel ServiceLevel { get; set; }
        [XmlElement(ElementName = "LclInstrm")]
        public LocalInstrument LocalInstrument { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            ServiceLevel?.AddToDictionary(dictionary);
            LocalInstrument?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (ServiceLevel == null)
                throw new MediatorException("TxInf_OrgnlTxRef_PmtTpInf_SvcLvl is null", 1038);

            if (LocalInstrument == null)
                throw new MediatorException("TxInf_OrgnlTxRef_PmtTpInf_LclInstrm is null", 1038);

            ServiceLevel.Validate();
            LocalInstrument.Validate();
        }
    }

    #region ServiceLevel

    [XmlRoot(ElementName = "SvcLvl")]
    public class ServiceLevel
    {
        [XmlElement(ElementName = "Cd")]
        public string Code { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("originalServiceLevelCode", Code);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(Code))
                throw new MediatorException("TxInf_OrgnlTxRef_PmtTpInf_SvcLvl_Cd is empty", 1038);
        }
    }

    #endregion

    #region LocalInstrument

    [XmlRoot(ElementName = "LclInstrm")]
    public class LocalInstrument
    {
        [XmlElement(ElementName = "Prtry")]
        public string Proprietary { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("originalLocalInstrumentProprietary", Proprietary);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(Proprietary))
                throw new MediatorException("TxInf_OrgnlTxRef_PmtTpInf_LclInstrm_Prtry is empty", 1038);
        }
    }

    #endregion

    #endregion

    #region Purpose

    [XmlRoot(ElementName = "Purp")]
    public class Purpose
    {
        [XmlElement(ElementName = "Cd")]
        public string Code { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("purposeCode", Code);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(Code))
                throw new MediatorException("TxInf_OrgnlTxRef_Purp_Cd is empty", 1038);
        }
    }

    #endregion

    #region UltimateDebtor

    [XmlRoot(ElementName = "UltmtDbtr")]
    public class UltimateDebtor
    {
        [XmlElement(ElementName = "Nm")]
        public string Name { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("ultimateDebtorName", Name);
        }
    }

    #endregion

    #region UltimateCreditor

    [XmlRoot(ElementName = "UltmtCdtr")]
    public class UltimateCreditor
    {
        [XmlElement(ElementName = "Nm")]
        public string Name { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("ultimateCreditorName", Name);
        }
    }

    #endregion



    #region RemittanceInformation

    [XmlRoot(ElementName = "RmtInf")]
    public class RemittanceInformation
    {
        [XmlElement(ElementName = "Ustrd")]
        public string Unstructured { get; set; }

        [XmlElement(ElementName = "Strd")]
        public Structured Structured { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("remittanceUnstructured", Unstructured);
            Structured.AddToDictionary(dictionary);
        }
    }

    #endregion

    #region Structured

    [XmlRoot(ElementName = "Strd")]
    public class Structured
    {
        [XmlElement(ElementName = "RfrdDocInf")]
        public RfrdDocumentInfo RfrdDocumentInfo { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            RfrdDocumentInfo?.AddToDictionary(dictionary);
        }
    }
    #endregion


    #region RfrdDocInf

    [XmlRoot(ElementName = "RfrdDocInf")]
    public class RfrdDocumentInfo
    {
        [XmlElement(ElementName = "RfrdDocTp")]
        public RfrdDocumentType RfrdDocumentType { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            RfrdDocumentType?.AddToDictionary(dictionary);
        }
    }
    #endregion


    #region RfrdDocTp

    [XmlRoot(ElementName = "RfrdDocTp")]
    public class RfrdDocumentType
    {
        [XmlElement(ElementName = "Prtry")]
        public string RemittanceType { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("remittanceType", RemittanceType);
        }
    }
    #endregion

    #region Debtor

    [XmlRoot(ElementName = "Dbtr")]
    public class Debtor
    {
        [XmlElement(ElementName = "Nm")]
        public string Name { get; set; }
        [XmlElement(ElementName = "PstlAdr")]
        public DebtorPostalAddress PostalAddress { get; set; }
        [XmlElement(ElementName = "Id")]
        public DebtorIdentification Id { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("debtorName", Name);
            PostalAddress?.AddToDictionary(dictionary);
            Id?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new MediatorException("TxInf_OrgnlTxRef_Dbtr_Nm is empty", 1038);
        }
    }

    #region PostalAddress

    [XmlRoot(ElementName = "PstlAdr")]
    public class DebtorPostalAddress
    {
        [XmlElement(ElementName = "AdrLine")]
        public string AddressLine { get; set; }
        [XmlElement(ElementName = "Ctry")]
        public string Country { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("debtorAddressLine", AddressLine);
            dictionary.Add("debtorCountry", Country);
        }
    }

    #endregion

    #region DebtorIdentification

    [XmlRoot(ElementName = "Id")]
    public class DebtorIdentification
    {
        [XmlElement(ElementName = "PrvtId")]
        public DebtorPrivateIdentification PrivateIdentification { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            PrivateIdentification?.AddToDictionary(dictionary);
        }
    }

    #region PrivateIdentification

    [XmlRoot(ElementName = "PrvtId")]
    public class DebtorPrivateIdentification
    {
        [XmlElement(ElementName = "OthrId")]
        public DebtorGenericIdentification GenericIdentification { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            GenericIdentification?.AddToDictionary(dictionary);
        }
    }

    #region GenericIdentification

    [XmlRoot(ElementName = "OthrId")]
    public class DebtorGenericIdentification
    {
        [XmlElement(ElementName = "Id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "IdTp")]
        public string IdTp { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("debtorId", Id);
            dictionary.Add("debtorIdType", IdTp);
        }
    }

    #endregion

    #endregion

    #endregion

    #endregion

    #region Creditor

    [XmlRoot(ElementName = "Cdtr")]
    public class Creditor
    {
        [XmlElement(ElementName = "Nm")]
        public string Name { get; set; }
        [XmlElement(ElementName = "PstlAdr")]
        public CreditorPostalAddress PostalAddress { get; set; }
        [XmlElement(ElementName = "Id")]
        public CreditorIdentification Id { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("creditorName", Name);
            PostalAddress?.AddToDictionary(dictionary);
            Id?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new MediatorException("TxInf_OrgnlTxRef_Cdtr_Nm", 1038);
        }
    }

    #region PostalAddress

    [XmlRoot(ElementName = "PstlAdr")]
    public class CreditorPostalAddress
    {
        [XmlElement(ElementName = "AdrLine")]
        public string AddressLine { get; set; }
        [XmlElement(ElementName = "Ctry")]
        public string Country { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("creditorAddressLine", AddressLine);
            dictionary.Add("creditorCountry", Country);
        }
    }

    #endregion

    #region CreditorIdentification

    [XmlRoot(ElementName = "Id")]
    public class CreditorIdentification
    {
        [XmlElement(ElementName = "PrvtId")]
        public CreditorPrivateIdentification PrivateIdentification { get; set; }    

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            PrivateIdentification?.AddToDictionary(dictionary);
        }
    }

    #region CreditorPrivateIdentification

    [XmlRoot(ElementName = "PrvtId")]
    public class CreditorPrivateIdentification
    {
        [XmlElement(ElementName = "OthrId")]
        public CreditorGenericIdentification GenericIdentification { get; set; }
        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            GenericIdentification?.AddToDictionary(dictionary);
        }
    }

    #region CreditorGenericIdentification

    [XmlRoot(ElementName = "OthrId")]
    public class CreditorGenericIdentification
    {
        [XmlElement(ElementName = "Id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "IdTp")]
        public string IdTp { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("creditorId", Id);
            dictionary.Add("creditorIdType", IdTp);
        }
    }

    #endregion

    #endregion

    #endregion

    #endregion

    #region DebtorAccount

    [XmlRoot(ElementName = "DbtrAcct")]
    public class DebtorAccount
    {
        [XmlElement(ElementName = "Id")]
        public DebtorAccountIdentification Id { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            Id?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (Id == null)
                throw new MediatorException("TxInf_OrgnlTxRef_DbtrAcct_Id is null", 1038);

            Id.Validate();
        }
    }

    #region DebtorAccountIdentification

    [XmlRoot(ElementName = "Id")]
    public class DebtorAccountIdentification
    {
        [XmlElement(ElementName = "IBAN")]
        public string IBAN { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("debtorAccountIBAN", IBAN);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(IBAN))
                throw new MediatorException("TxInf_OrgnlTxRef_DbtrAcct_Id_IBAN is empty", 1038);
        }
    }

    #endregion

    #endregion

    #region CreditorAccount

    [XmlRoot(ElementName = "CdtrAcct")]
    public class CreditorAccount
    {
        [XmlElement(ElementName = "Id")]
        public CreditorAccountIdentification Id { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            Id?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (Id == null)
                throw new MediatorException("TxInf_OrgnlTxRef_CdtrAcct_Id is null", 1038);

            Id.Validate();
        }
    }

    #region CreditorAccountIdentification

    [XmlRoot(ElementName = "Id")]
    public class CreditorAccountIdentification
    {
        [XmlElement(ElementName = "IBAN")]
        public string IBAN { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("creditorAccountIBAN", IBAN);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(IBAN))
                throw new MediatorException("TxInf_OrgnlTxRef_CdtrAcct_Id_IBAN is empty", 1038);
        }
    }

    #endregion

    #endregion

    #region DebtorAgent

    [XmlRoot(ElementName = "DbtrAgt")]
    public class DebtorAgent
    {
        [XmlElement(ElementName = "FinInstnId")]
        public DebtorAgentFinancialInstitutionIdentification FinancialInstitutionIdentification { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            FinancialInstitutionIdentification?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (FinancialInstitutionIdentification == null)
                throw new MediatorException("TxInf_OrgnlTxRef_DbtrAgt_FinInstnId is null", 1038);

            FinancialInstitutionIdentification.Validate();
        }
    }

    #region DebtorAgentFinancialInstitutionIdentification

    [XmlRoot(ElementName = "FinInstnId")]
    public class DebtorAgentFinancialInstitutionIdentification
    {

        [XmlElement(ElementName = "BIC")]
        public string BIC { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("debtorAgentBIC", BIC);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(BIC))
                throw new MediatorException("TxInf_OrgnlTxRef_DbtrAgt_FinInstnId_BIC is empty", 1038);
        }
    }

    #endregion

    #endregion

    #region CreditorAgent

    [XmlRoot(ElementName = "CdtrAgt")]
    public class CreditorAgent
    {
        [XmlElement(ElementName = "FinInstnId")]
        public CreditorAgentFinancialInstitutionIdentification FinancialInstitutionIdentification { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            FinancialInstitutionIdentification?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (FinancialInstitutionIdentification == null)
                throw new MediatorException("TxInf_OrgnlTxRef_CdtrAgt_FinInstnId is null", 1038);

            FinancialInstitutionIdentification.Validate();
        }
    }

    #region CreditorAgentFinancialInstitutionIdentification

    [XmlRoot(ElementName = "FinInstnId")]
    public class CreditorAgentFinancialInstitutionIdentification
    {

        [XmlElement(ElementName = "BIC")]
        public string BIC { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("creditorAgentBIC", BIC);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(BIC))
                throw new MediatorException("TxInf_OrgnlTxRef_CdtrAgt_FinInstnId_BIC is empty", 1038);
        }
    }

    #endregion

    #endregion

}
