using System.Collections.Generic;
using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Pol.PolSemanticError.Models
{
    [XmlRoot(ElementName = "TxInfAndSts")]
    public class TransactionInformationAndStatus
    {
        [XmlElement(ElementName = "StsId")]
        public string StatusIdentification { get; set; }

        [XmlElement(ElementName = "OrgnlInstrId")]
        public string OriginalInstructionIdentification { get; set; }

        [XmlElement(ElementName = "OrgnlEndToEndId")]
        public string OriginalEndToEndIdentification { get; set; }

        [XmlElement(ElementName = "OrgnlTxId")]
        public string OriginalTransactionIdentification { get; set; }

        [XmlElement(ElementName = "TxSts")]
        public string TransactionStatus { get; set; }

        [XmlElement(ElementName = "StsRsnInf")]
        public StatusReasonInformation StatusReasonInformation { get; set; }

        [XmlElement(ElementName = "AccptncDtTm")]
        public string AcceptanceDateTime { get; set; }

        [XmlElement(ElementName = "OrgnlTxRef")]
        public OriginalTransactionReference OriginalTransactionReference { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("statusIdentification", StatusIdentification);
            dictionary.Add("originalInstructionIdentification", OriginalInstructionIdentification);
            dictionary.Add("originalEndToEndIdentification", OriginalEndToEndIdentification);
            dictionary.Add("originalTransactionIdentification", OriginalTransactionIdentification);
            dictionary.Add("transactionStatus", TransactionStatus);
            dictionary.Add("acceptanceDateTime", AcceptanceDateTime);
            StatusReasonInformation?.AddPropertiesAsDictionary(dictionary);
            OriginalTransactionReference?.AddPropertiesAsDictionary(dictionary);
        }

        internal void ValidateRequest()
        {
            //if (string.IsNullOrWhiteSpace(StatusIdentification))
            //    throw new MediatorException("InvalidData TxInfAndSts_StsId Null.", 1038);
            //if (string.IsNullOrWhiteSpace(OriginalEndToEndIdentification))
            //    throw new MediatorException("InvalidData TxInfAndSts_OrgnlEndToEndId Null.", 1038);
            if (string.IsNullOrWhiteSpace(OriginalTransactionIdentification))
                throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxId Null.", 1038);
            if (string.IsNullOrWhiteSpace(TransactionStatus))
                throw new MediatorException("InvalidData TxInfAndSts_TxSts Null.", 1038);
            //if (string.IsNullOrWhiteSpace(AcceptanceDateTime))
            //    throw new MediatorException("InvalidData TxInfAndSts_AccptncDtTm Null.", 1038);
            //if (OriginalTransactionReference == null)
            //    throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef Null.", 1038);

            //OriginalTransactionReference.ValidateRequest();
        }
    }

    #region StatusReasonInformation

    [XmlRoot(ElementName = "StsRsnInf")]
    public class StatusReasonInformation
    {
        public Orgtr Orgtr { get; set; }

        [XmlElement(ElementName = "Rsn")]
        public StatusReason StatusReason { get; set; }

        [XmlElement(ElementName = "AddtlInf")]
        public string AdditionalInformation { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("additionalInformation", AdditionalInformation);
            Orgtr?.AddPropertiesAsDictionary(dictionary);
            StatusReason?.AddPropertiesAsDictionary(dictionary);
        }
    }

    [XmlRoot(ElementName = "Orgtr")]
    public class Orgtr
    {
        [XmlElement(ElementName = "Id")]
        public OrgtrId Id { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            Id?.AddPropertiesAsDictionary(dictionary);
        }
    }

    [XmlRoot(ElementName = "Id")]
    public class OrgtrId
    {
        public OrgId OrgId { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            OrgId?.AddPropertiesAsDictionary(dictionary);
        }
    }

    [XmlRoot(ElementName = "OrgId")]
    public class OrgId
    {
        [XmlElement(ElementName = "AnyBIC")]
        public string StatusOriginator { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("statusOriginator", StatusOriginator);
        }
    }

    [XmlRoot(ElementName = "Rsn")]
    public class StatusReason
    {
        [XmlElement(ElementName = "Cd")]
        public string StatusReasonCode { get; set; }

        [XmlElement(ElementName = "Prtry")]
        public string StatusReasonProprietary { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("statusReasonCode", StatusReasonCode);
            dictionary.Add("statusReasonProprietary", StatusReasonProprietary);
        }
    }

    #endregion

    #region OriginalTransactionReference

    [XmlRoot(ElementName = "OrgnlTxRef")]
    public class OriginalTransactionReference
    {
        [XmlElement(ElementName = "IntrBkSttlmAmt")]
        public InterBankSettlement InterBankSettlement { get; set; }

        [XmlElement(ElementName = "IntrBkSttlmDt")]
        public string InterBankSettlementDate { get; set; }

        [XmlElement(ElementName = "ReqdExctnDt")]
        public string RequestedExecutionDate { get; set; }

        [XmlElement(ElementName = "PmtTpInf")]
        public PaymentTypeInformation PaymentTypeInformation { get; set; }

        [XmlElement(ElementName = "Purp")]
        public Purp Purp { get; set; }

        [XmlElement(ElementName = "RmtInf")]
        public RmtInf RmtInf { get; set; }

        [XmlElement(ElementName = "Dbtr")]
        public Debtor Debtor { get; set; }

        [XmlElement(ElementName = "DbtrAcct")]
        public DbtrAcct DbtrAcct { get; set; }

        [XmlElement(ElementName = "CdtrAcct")]
        public CdtrAcct CdtrAcct { get; set; }

        [XmlElement(ElementName = "DbtrAgt")]
        public DbtrAgt DbtrAgt { get; set; }

        [XmlElement(ElementName = "Cdtr")]
        public Creditor Creditor { get; set; }

        [XmlElement(ElementName = "CdtrAgt")]
        public CdtrAgt CdtrAgt { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            InterBankSettlement?.AddPropertiesAsDictionary(dictionary);
            dictionary.Add("interBankSettlementDate", InterBankSettlementDate);
            dictionary.Add("requestedExecutionDate", RequestedExecutionDate);
            PaymentTypeInformation?.AddPropertiesAsDictionary(dictionary);
            Purp?.AddPropertiesAsDictionary(dictionary);
            RmtInf?.AddPropertiesAsDictionary(dictionary);
            Debtor?.AddPropertiesAsDictionary(dictionary);
            DbtrAcct?.AddPropertiesAsDictionary(dictionary);
            CdtrAcct?.AddPropertiesAsDictionary(dictionary);
            DbtrAgt?.AddPropertiesAsDictionary(dictionary);
            Creditor?.AddPropertiesAsDictionary(dictionary);
            CdtrAgt?.AddPropertiesAsDictionary(dictionary);
        }

        //internal void ValidateRequest()
        //{
            //if (string.IsNullOrWhiteSpace(InterBankSettlementDate))
            //    throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_IntrBkSttlmDt Null.", 1038);
            //if (string.IsNullOrWhiteSpace(RequestedExecutionDate))
            //    throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_ReqdExctnDt Null.", 1038);
            //if (InterBankSettlement == null)
            //    throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_IntrBkSttlmAmt Null.", 1038);
            //if (PaymentTypeInformation == null)
            //    throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_PmtTpInf Null.", 1038);
            //if (Purp == null)
            //    throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_Purp Null.", 1038);
            //if (Debtor == null)
            //    throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_Debtor Null.", 1038);
            //if (DbtrAcct == null)
            //    throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_DbtrAcct Null.", 1038);
            //if (CdtrAcct == null)
            //    throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_CdtrAcct Null.", 1038);
            //if (DbtrAgt == null)
            //    throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_DbtrAgt Null.", 1038);
            //if (Creditor == null)
            //    throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_Creditor Null.", 1038);
            //if (CdtrAgt == null)
            //    throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_CdtrAgt Null.", 1038);

            //InterBankSettlement.ValidateRequest();
            //PaymentTypeInformation.ValidateRequest();
            //Purp.ValidateRequest();
            //Debtor.ValidateRequest();
            //DbtrAcct.ValidateRequest();
            //CdtrAcct.ValidateRequest();
            //DbtrAgt.ValidateRequest();
            //Creditor.ValidateRequest();
            //CdtrAgt.ValidateRequest();
        //}
    }

    [XmlRoot(ElementName = "IntrBkSttlmAmt")]
    public class InterBankSettlement
    {
        [XmlText]
        public string InterBankSettlementAmount { get; set; }

        [XmlAttribute("Ccy")]
        public string InterBankSettlementCcy { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("interBankSettlementAmount", InterBankSettlementAmount);
            dictionary.Add("interBankSettlementCcy", InterBankSettlementCcy);
        }

        //internal void ValidateRequest()
        //{
        //    if (string.IsNullOrWhiteSpace(InterBankSettlementAmount))
        //        throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_IntrBkSttlmAmt_InterBankSettlementAmount Null.", 1038);
        //    if (string.IsNullOrWhiteSpace(InterBankSettlementCcy))
        //        throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_IntrBkSttlmAmt_Ccy Attr Null.", 1038);
        //}
    }

    #region Creditor

    [XmlRoot(ElementName = "CdtrAcct")]
    public class CdtrAcct
    {
        [XmlElement(ElementName = "Id")]
        public CdtrAcctId Id { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            Id?.AddPropertiesAsDictionary(dictionary);
        }

        //internal void ValidateRequest()
        //{
        //    if (Id == null)
        //        throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_CdtrAcct_Id Null.", 1038);

        //    Id.ValidateRequest();
        //}
    }

    [XmlRoot(ElementName = "Id")]
    public class CdtrAcctId
    {
        [XmlElement(ElementName = "IBAN")]
        public string CreditorAccountIBAN { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("creditorAccountIBAN", CreditorAccountIBAN);
        }
        //internal void ValidateRequest()
        //{
        //    if (string.IsNullOrWhiteSpace(CreditorAccountIBAN))
        //        throw new MediatorException("InvalidDataTxInfAndSts_OrgnlTxRef_CdtrAcct_Id_IBAN Null.", 1038);
        //}
    }

    [XmlRoot(ElementName = "Cdtr")]
    public class Creditor
    {
        [XmlElement(ElementName = "Nm")]
        public string CreditorName { get; set; }

        [XmlElement(ElementName = "PstlAdr")]
        public CreditorPostalAddress PostalAddress { get; set; }

        [XmlElement(ElementName = "Id")]
        public CreditorId CreditorId { get; set; }


        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("creditorName", CreditorName);

            PostalAddress?.AddPropertiesAsDictionary(dictionary);
            CreditorId?.AddPropertiesAsDictionary(dictionary);
        }

        //internal void ValidateRequest()
        //{
        //    if (string.IsNullOrWhiteSpace(CreditorName))
        //        throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_Creditor_Nm Null.", 1038);
        //}
    }

    [XmlRoot(ElementName = "PstlAdr")]
    public class CreditorPostalAddress
    {
        [XmlElement(ElementName = "AdrLine")]
        public string CreditorAddressLine { get; set; }

        [XmlElement(ElementName = "Ctry")]
        public string CreditorCountry { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("creditorAddressLine", CreditorAddressLine);
            dictionary.Add("creditorCountry", CreditorCountry);
        }
    }

    [XmlRoot(ElementName = "Id")]
    public class CreditorId
    {
        [XmlElement(ElementName = "PrvtId")]
        public CreditorPrvtId PrvtId { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            PrvtId?.AddPropertiesAsDictionary(dictionary);
        }
    }

    [XmlRoot(ElementName = "PrvtId")]
    public class CreditorPrvtId
    {
        [XmlElement(ElementName = "OthrId")]
        public CreditorOtherId OthrId { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            OthrId?.AddPropertiesAsDictionary(dictionary);
        }
    }

    [XmlRoot(ElementName = "OthrId")]
    public class CreditorOtherId
    {
        [XmlElement(ElementName = "Id")]
        public string CreditorId { get; set; }
        [XmlElement(ElementName = "IdTp")]
        public string CreditorIdType { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("creditorId", CreditorId);
            dictionary.Add("creditorIdType", CreditorIdType);
        }
    }

    [XmlRoot(ElementName = "CdtrAgt")]
    public class CdtrAgt
    {
        [XmlElement(ElementName = "FinInstnId")]
        public CreditorFinInstnId FinInstnId { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            FinInstnId?.AddPropertiesAsDictionary(dictionary);
        }

        //internal void ValidateRequest()
        //{
        //    if (FinInstnId == null)
        //        throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_CdtrAgt_FinInstnId Null.", 1038);

        //    FinInstnId.ValidateRequest();
        //}
    }

    [XmlRoot(ElementName = "FinInstnId")]
    public class CreditorFinInstnId
    {
        [XmlElement(ElementName = "BICFI")]
        public string CreditorAgentBIC { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("creditorAgentBIC", CreditorAgentBIC);
        }

        //internal void ValidateRequest()
        //{
        //    if (string.IsNullOrWhiteSpace(CreditorAgentBIC))
        //        throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_CdtrAgt_FinInstnId_BICFI Null.", 1038);
        //}
    }

    #endregion

    #region Debtor

    [XmlRoot(ElementName = "DbtrAcct")]
    public class DbtrAcct
    {
        [XmlElement(ElementName = "Id")]
        public DbtrAcctId Id { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            Id?.AddPropertiesAsDictionary(dictionary);
        }

        //internal void ValidateRequest()
        //{
        //    if (Id == null)
        //        throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_DbtrAcct_Id Null.", 1038);

        //    Id.ValidateRequest();
        //}
    }

    [XmlRoot(ElementName = "Id")]
    public class DbtrAcctId
    {
        [XmlElement(ElementName = "IBAN")]
        public string DebtorAccountIBAN { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("debtorAccountIBAN", DebtorAccountIBAN);
        }

        //internal void ValidateRequest()
        //{
        //    if (string.IsNullOrWhiteSpace(DebtorAccountIBAN))
        //        throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_DbtrAcct_Id_IBAN Null.", 1038);
        //}
    }

    [XmlRoot(ElementName = "Dbtr")]
    public class Debtor
    {
        [XmlElement(ElementName = "Nm")]
        public string DebtorName { get; set; }

        [XmlElement(ElementName = "PstlAdr")]
        public DebtorPostalAddress PostalAddress { get; set; }

        [XmlElement(ElementName = "Id")]
        public DebtorId DebtorId { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("debtorName", DebtorName);
            PostalAddress?.AddPropertiesAsDictionary(dictionary);
            DebtorId?.AddPropertiesAsDictionary(dictionary);
        }

        //internal void ValidateRequest()
        //{
        //    if (string.IsNullOrWhiteSpace(DebtorName))
        //        throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_Debtor_Nm Null.", 1038);
        //}
    }

    [XmlRoot(ElementName = "PstlAdr")]
    public class DebtorPostalAddress
    {
        [XmlElement(ElementName = "AdrLine")]
        public string DebtorAddressLine { get; set; }

        [XmlElement(ElementName = "Ctry")]
        public string DebtorCountry { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("debtorAddressLine", DebtorAddressLine);
            dictionary.Add("debtorCountry", DebtorCountry);
        }
    }

    [XmlRoot(ElementName = "Id")]
    public class DebtorId
    {
        [XmlElement(ElementName = "PrvtId")]
        public DebtorPrvtId PrvtId { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            PrvtId?.AddPropertiesAsDictionary(dictionary);
        }
    }

    [XmlRoot(ElementName = "PrvtId")]
    public class DebtorPrvtId
    {
        [XmlElement(ElementName = "OthrId")]
        public DebtorOtherId OthrId { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            OthrId?.AddPropertiesAsDictionary(dictionary);
        }
    }

    [XmlRoot(ElementName = "OthrId")]
    public class DebtorOtherId
    {
        [XmlElement(ElementName = "Id")]
        public string DebtorId { get; set; }
        [XmlElement(ElementName = "IdTp")]
        public string DebtorIdType { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("debtorId", DebtorId);
            dictionary.Add("debtorIdType", DebtorIdType);
        }
    }

    [XmlRoot(ElementName = "DbtrAgt")]
    public class DbtrAgt
    {
        [XmlElement(ElementName = "FinInstnId")]
        public DebtorFinInstnId FinInstnId { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            FinInstnId?.AddPropertiesAsDictionary(dictionary);
        }

        //internal void ValidateRequest()
        //{
        //    if (FinInstnId == null)
        //        throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_DbtrAgt_FinInstnId Null.", 1038);

        //    FinInstnId.ValidateRequest();
        //}
    }

    [XmlRoot(ElementName = "FinInstnId")]
    public class DebtorFinInstnId
    {
        [XmlElement(ElementName = "BICFI")]
        public string DebtorAgentBIC { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("debtorAgentBIC", DebtorAgentBIC);
        }

        //internal void ValidateRequest()
        //{
        //    if (string.IsNullOrWhiteSpace(DebtorAgentBIC))
        //        throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_DbtrAgt_FinInstnId_BICFI Null.", 1038);
        //}
    }

    #endregion

    [XmlRoot(ElementName = "RmtInf")]
    public class RmtInf
    {
        [XmlElement(ElementName = "Ustrd")]
        public string RemittanceUnstructured { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("remittanceUnstructured", RemittanceUnstructured);
        }
    }

    [XmlRoot(ElementName = "Purp")]
    public class Purp
    {
        [XmlElement(ElementName = "Cd")]
        public string PurposeCode { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("purposeCode", PurposeCode);
        }
        //internal void ValidateRequest()
        //{
        //    if (string.IsNullOrWhiteSpace(PurposeCode))
        //        throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_Purp_Cd Null.", 1038);
        //}
    }

    [XmlRoot(ElementName = "PmtTpInf")]
    public class PaymentTypeInformation
    {
        public SvcLvl SvcLvl { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            SvcLvl?.AddPropertiesAsDictionary(dictionary);
        }

        //internal void ValidateRequest()
        //{
        //    if (SvcLvl == null)
        //        throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_PmtTpInf_SvcLvl Null.", 1038);

        //    SvcLvl.ValidateRequest();
        //}
    }

    [XmlRoot(ElementName = "SvcLvl")]
    public class SvcLvl
    {
        [XmlElement(ElementName = "Cd")]
        public string ServiceLevelCode { get; set; }

        internal void AddPropertiesAsDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("serviceLevelCode", ServiceLevelCode);
        }

        //internal void ValidateRequest()
        //{
        //    if (string.IsNullOrWhiteSpace(ServiceLevelCode))
        //        throw new MediatorException("InvalidData TxInfAndSts_OrgnlTxRef_PmtTpInf_SvcLvl_Cd Null.", 1038);
        //}
    }

    #endregion

}
