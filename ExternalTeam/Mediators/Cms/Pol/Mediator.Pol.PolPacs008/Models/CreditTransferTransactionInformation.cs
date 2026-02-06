using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Pol.PolPacs008.Models
{
    [XmlRoot(ElementName = "CdtTrfTxInf")]
    public class CreditTransferTransactionInformation
    {
        [XmlElement(ElementName = "PmtId")]
        public PaymentIdentification PaymentIdentification { get; set; }
        [XmlElement(ElementName = "PmtTpInf")]
        public PaymentTypeInformation PaymentTypeInformation { get; set; }
        [XmlElement(ElementName = "IntrBkSttlmAmt")]
        public InterBankSettlement InterBankSettlementAmount { get; set; }
        [XmlElement(ElementName = "AccptncDtTm")]
        public string AcceptanceDateTime { get; set; }
        [XmlElement(ElementName = "ChrgBr")]
        public string ChargeBearer { get; set; }
        [XmlElement(ElementName = "InstgAgt")]
        public TransactionInfoInstructingAgent InstructingAgentBIC { get; set; }
        [XmlElement(ElementName = "InstdAgt")]
        public TransactionInfoInstructedAgent InstructedAgentBIC { get; set; }
        [XmlElement(ElementName = "	UltmtDbtr")]
        public UltimateDebtor UltimateDebtor { get; set; }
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
        [XmlElement(ElementName = "UltmtCdtr")]
        public UltimateCreditor UltimateCreditor { get; set; }
        [XmlElement(ElementName = "Purp")]
        public Purpose Purpose { get; set; }
        [XmlElement(ElementName = "RmtInf")]
        public RemittanceInformation RemittanceInformation { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("acceptanceDateTime", AcceptanceDateTime);
            dictionary.Add("chargeBearer", ChargeBearer);

            PaymentIdentification?.AddToDictionary(dictionary);
            PaymentTypeInformation?.AddToDictionary(dictionary);
            InterBankSettlementAmount?.AddToDictionary(dictionary);
            InstructingAgentBIC?.AddToDictionary(dictionary);
            InstructedAgentBIC?.AddToDictionary(dictionary);
            UltimateCreditor?.AddToDictionary(dictionary);
            UltimateDebtor?.AddToDictionary(dictionary);
            Debtor?.AddToDictionary(dictionary);
            Creditor?.AddToDictionary(dictionary);
            DebtorAccount?.AddToDictionary(dictionary);
            CreditorAccount?.AddToDictionary(dictionary);
            DebtorAgent?.AddToDictionary(dictionary);
            CreditorAgent?.AddToDictionary(dictionary);
            Purpose?.AddToDictionary(dictionary);
            RemittanceInformation?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (PaymentIdentification == null)
                throw new MediatorException("CdtTrfTxInf_PmtId is null", 1038);

            if (PaymentTypeInformation == null)
                throw new MediatorException("CdtTrfTxInf_PmtTpInf is null", 1038);

            if (InterBankSettlementAmount == null)
                throw new MediatorException("CdtTrfTxInf_IntrBkSttlmAmt is null", 1038);

            if (string.IsNullOrWhiteSpace(AcceptanceDateTime))
                throw new MediatorException("CdtTrfTxInf_AccptncDtTm is empty", 1038);

            if (string.IsNullOrWhiteSpace(ChargeBearer))
                throw new MediatorException("CdtTrfTxInf_ChrgBr is empty", 1038);

            if (Debtor == null)
                throw new MediatorException("CdtTrfTxInf_Dbtr is null", 1038);

            if (DebtorAccount == null)
                throw new MediatorException("CdtTrfTxInf_DbtrAcct is null", 1038);

            if (CreditorAccount == null)
                throw new MediatorException("CdtTrfTxInf_CdtrAcct is null", 1038);

            if (DebtorAgent == null)
                throw new MediatorException("CdtTrfTxInf_DbtrAgt is null", 1038);

            if (CreditorAgent == null)
                throw new MediatorException("CdtTrfTxInf_CdtrAgt is null", 1038);

            if (Creditor == null)
                throw new MediatorException("CdtTrfTxInf_Cdtr is null", 1038);

            if (Purpose == null)
                throw new MediatorException("CdtTrfTxInf_Purp is null", 1038);

            PaymentIdentification.Validate();
            PaymentTypeInformation.Validate();
            InterBankSettlementAmount.Validate();
            Debtor.Validate();
            Creditor.Validate();
            DebtorAccount.Validate();
            CreditorAccount.Validate();
            DebtorAgent.Validate();
            CreditorAgent.Validate();
            Purpose.Validate();
        }
    }

    #region PaymentIdentification

    [XmlRoot(ElementName = "PmtId")]
    public class PaymentIdentification
    {
        [XmlElement(ElementName = "InstrId")]
        public string InstructionIdentification { get; set; }
        [XmlElement(ElementName = "EndToEndId")]
        public string EndToEndIdentification { get; set; }
        [XmlElement(ElementName = "TxId")]
        public string TransactionIdentification { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("instructionIdentification", InstructionIdentification);
            dictionary.Add("endToEndIdentification", EndToEndIdentification);
            dictionary.Add("transactionIdentification", TransactionIdentification);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(EndToEndIdentification))
                throw new MediatorException("CdtTrfTxInf_PmtId_EndToEndId is empty", 1038);

            if (string.IsNullOrWhiteSpace(TransactionIdentification))
                throw new MediatorException("CdtTrfTxInf_PmtId_TxId is empty", 1038);
        }
    }

    #endregion

    #region PaymentTypeInformation

    [XmlRoot(ElementName = "PmtTpInf")]
    public class PaymentTypeInformation
    {
        [XmlElement(ElementName = "SvcLvl")]
        public ServiceLevel ServiceLevel { get; set; }
        [XmlElement(ElementName = "LclInstrm")]
        public LocalInstrument LocalInstrument { get; set; }
        internal void Validate()
        {
            if (ServiceLevel == null)
                throw new MediatorException("CdtTrfTxInf_PmtTpInf_SvcLvl is null", 1038);

            if (LocalInstrument == null)
                throw new MediatorException("CdtTrfTxInf_PmtTpInf_LclInstrm is null", 1038);

            ServiceLevel.Validate();
            LocalInstrument.Validate();
        }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            ServiceLevel?.AddToDictionary(dictionary);
            LocalInstrument?.AddToDictionary(dictionary);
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
            dictionary.Add("serviceLevelCode", Code);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(Code))
                throw new MediatorException("CdtTrfTxInf_PmtTpInf_SvcLvl_Cd is empty", 1038);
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
            dictionary.Add("localInstrumentProprietary", Proprietary);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(Proprietary))
                throw new MediatorException("CdtTrfTxInf_PmtTpInf_LclInstrm_Prtry is empty", 1038);
        }
    }

    #endregion

    #endregion

    #region InterBankSettlement

    [XmlRoot(ElementName = "IntrBkSttlmAmt")]
    public class InterBankSettlement
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        [XmlText]
        public string Amount { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("interBankSettlementCcy", Ccy);
            dictionary.Add("interBankSettlementAmount", Amount);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(Ccy))
                throw new MediatorException("CdtTrfTxInf_IntrBkSttlmAmt_Ccy is empty", 1038);

            if (string.IsNullOrWhiteSpace(Amount))
                throw new MediatorException("CdtTrfTxInf_IntrBkSttlmAmt is empty", 1038);
        }
    }

    #endregion

    #region TransactionInfoInstructingAgent

    [XmlRoot(ElementName = "InstgAgt")]
    public class TransactionInfoInstructingAgent
    {
        [XmlElement(ElementName = "FinInstnId")]
        public TransactionInfoInstructingAgentFinancialInstitutionIdentification FinancialInstitutionIdentification { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            FinancialInstitutionIdentification?.AddToDictionary(dictionary);
        }
    }

    #region TransactionInfoInstructingAgentFinancialInstitutionIdentification

    [XmlRoot(ElementName = "FinInstnId")]
    public class TransactionInfoInstructingAgentFinancialInstitutionIdentification
    {
        [XmlElement(ElementName = "BIC")]
        public string BIC { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("transactionInfoInstructingAgentBIC", BIC);
        }
    }

    #endregion

    #endregion

    #region TransactionInfoInstructedAgent

    [XmlRoot(ElementName = "InstdAgt")]
    public class TransactionInfoInstructedAgent
    {
        [XmlElement(ElementName = "FinInstnId")]
        public TransactionInfoInstructedAgentFinancialInstitutionIdentification FinancialInstitutionIdentification { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            FinancialInstitutionIdentification?.AddToDictionary(dictionary);
        }
    }

    #region TransactionInfoInstructedAgentFinancialInstitutionIdentification

    [XmlRoot(ElementName = "FinInstnId")]
    public class TransactionInfoInstructedAgentFinancialInstitutionIdentification
    {
        [XmlElement(ElementName = "BIC")]
        public string BIC { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("transactionInfoInstructedAgentBIC", BIC);
        }
    }

    #endregion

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

    #region Debtor

    [XmlRoot(ElementName = "Dbtr")]
    public class Debtor
    {
        [XmlElement(ElementName = "Nm")]
        public string Name { get; set; }
        [XmlElement(ElementName = "PstlAdr")]
        public DebtorPostalAddress PostalAddress { get; set; }
        [XmlElement(ElementName = "Id")]
        public DebtorIdentification Identification { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("debtorName", Name);
            PostalAddress?.AddToDictionary(dictionary);
            Identification?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new MediatorException("CdtTrfTxInf_Dbtr_Nm is empty", 1038);

            //if (PostalAddress == null)
            //    throw new MediatorException("CdtTrfTxInf_Dbtr_PstlAdr is null", 1038);

            if (Identification == null)
                throw new MediatorException("CdtTrfTxInf_Dbtr_Id is null", 1038);

            //PostalAddress.Validate();
            Identification.Validate();
        }
    }

    #region DebtorPostalAddress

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

        //internal void Validate()
        //{
        //    if (string.IsNullOrWhiteSpace(Country))
        //        throw new MediatorException("CdtTrfTxInf_Dbtr_PstlAdr_Ctry is empty", 1038);
        //}
    }

    #endregion

    #region DebtorIdentification

    [XmlRoot(ElementName = "Id")]
    public class DebtorIdentification
    {
        [XmlElement(ElementName = "PrvtId")]
        public DebtorPrivateIdentification PrivateIdentification { get; set; }

        internal void Validate()
        {
            if (PrivateIdentification == null)
                throw new MediatorException("CdtTrfTxInf_Dbtr_Id_PrvtId is null", 1038);
            PrivateIdentification.Validate();
        }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            PrivateIdentification?.AddToDictionary(dictionary);
        }
    }

    #region DebtorPrivateIdentification

    [XmlRoot(ElementName = "PrvtId")]
    public class DebtorPrivateIdentification
    {
        [XmlElement(ElementName = "OthrId")]
        public DebtorGenericIdentification GenericIdentification { get; set; }

        internal void Validate()
        {
            if (GenericIdentification == null)
                throw new MediatorException("CdtTrfTxInf_Dbtr_Id_PrvtId_OthrId is null", 1038);
            GenericIdentification.Validate();
        }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            GenericIdentification?.AddToDictionary(dictionary);
        }
    }

    #region DebtorGenericIdentification

    [XmlRoot(ElementName = "OthrId")]
    public class DebtorGenericIdentification
    {
        [XmlElement(ElementName = "Id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "IdTp")]
        public string IdType { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("debtorId", Id);
            dictionary.Add("debtorIdType", IdType);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(Id))
                throw new MediatorException("CdtTrfTxInf_Dbtr_Id_PrvtId_OthrId_Id is empty", 1038);

            if (string.IsNullOrWhiteSpace(IdType))
                throw new MediatorException("CdtTrfTxInf_Dbtr_Id_PrvtId_OthrId_IdTp is empty", 1038);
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
        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("creditorName", Name);
            PostalAddress?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new MediatorException("CdtTrfTxInf_Cdtr_Nm is empty", 1038);

            //if (PostalAddress == null)
            //    throw new MediatorException("CdtTrfTxInf_Cdtr_PstlAdr is null", 1038);

            //PostalAddress.Validate();
        }
    }

    #region CreditorPostalAddress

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

        //internal void Validate()
        //{
        //    if (string.IsNullOrWhiteSpace(Country))
        //        throw new MediatorException("CdtTrfTxInf_Cdtr_PstlAdr_Ctry is empty", 1038);
        //}
    }

    #endregion

    #endregion

    #region DebtorAccount

    [XmlRoot(ElementName = "DbtrAcct")]
    public class DebtorAccount
    {
        [XmlElement(ElementName = "Id")]
        public DebtorAccountInstitutionIdentification Id { get; set; }

        internal void Validate()
        {
            if (Id == null)
                throw new MediatorException("CdtTrfTxInf_DbtrAcct_Id is null", 1038);
            Id.Validate();
        }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            Id?.AddToDictionary(dictionary);
        }
    }

    #region DebtorAccountInstitutionIdentification

    [XmlRoot(ElementName = "Id")]
    public class DebtorAccountInstitutionIdentification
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
                throw new MediatorException("CdtTrfTxInf_DbtrAcct_Id_IBAN is empty", 1038);
        }
    }

    #endregion

    #endregion

    #region CreditorAccount

    [XmlRoot(ElementName = "CdtrAcct")]
    public class CreditorAccount
    {
        [XmlElement(ElementName = "Id")]
        public CreditorAccountInstitutionIdentification Id { get; set; }

        internal void Validate()
        {
            if (Id == null)
                throw new MediatorException("CdtTrfTxInf_CdtrAcct_Id is null", 1038);
            Id.Validate();
        }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            Id?.AddToDictionary(dictionary);
        }
    }

    #region CreditorAccountInstitutionIdentification

    [XmlRoot(ElementName = "Id")]
    public class CreditorAccountInstitutionIdentification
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
                throw new MediatorException("CdtTrfTxInf_CdtrAcct_Id_IBAN is empty", 1038);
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

        internal void Validate()
        {
            if (FinancialInstitutionIdentification == null)
                throw new MediatorException("CdtTrfTxInf_DbtrAgt_FinInstnId is null", 1038);
            FinancialInstitutionIdentification.Validate();
        }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            FinancialInstitutionIdentification?.AddToDictionary(dictionary);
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
                throw new MediatorException("CdtTrfTxInf_DbtrAgt_FinInstnId_BIC is empty", 1038);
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

        internal void Validate()
        {
            if (FinancialInstitutionIdentification == null)
                throw new MediatorException("CdtTrfTxInf_CdtrAgt_FinInstnId is null", 1038);
            FinancialInstitutionIdentification.Validate();
        }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            FinancialInstitutionIdentification?.AddToDictionary(dictionary);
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
                throw new MediatorException("CdtTrfTxInf_CdtrAgt_FinInstnId_BIC is empty", 1038);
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
                throw new MediatorException("CdtTrfTxInf_Purp_Cd is empty", 1038);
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
        public StrdModel Strd { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("remittanceUnstructured", Unstructured);
            Strd?.AddToDictionary(dictionary);
        }
    }

    [XmlRoot(ElementName = "Strd")]
    public class StrdModel
    {
        [XmlElement(ElementName = "RfrdDocInf")]
        public RfrdDocInfModel RfrdDocInf { get; set; }

        [XmlElement(ElementName = "AddtlRmtInf")]
        public string AddtlRmtInf { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            RfrdDocInf?.AddToDictionary(dictionary);
            dictionary.Add("addtlRmtInf", AddtlRmtInf);
        }
    }

    [XmlRoot(ElementName = "RfrdDocInf")]
    public class RfrdDocInfModel
    {
        [XmlElement(ElementName = "RfrdDocTp")]
        public RfrdDocTpModel RfrdDocTp { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            RfrdDocTp?.AddToDictionary(dictionary);
        }
    }

    [XmlRoot(ElementName = "RfrdDocTp")]
    public class RfrdDocTpModel
    {
        [XmlElement(ElementName = "Prtry")]
        public string Prtry { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("rfrdDocTpPrtry", Prtry);
        }
    }

    #endregion

}
