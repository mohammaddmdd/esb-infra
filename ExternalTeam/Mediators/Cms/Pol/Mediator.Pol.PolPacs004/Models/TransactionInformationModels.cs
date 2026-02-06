using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Pol.PolPacs004.Models
{
    [XmlRoot(ElementName = "TxInf")]
    public class TransactionInformation
    {
        [XmlElement(ElementName = "RtrId")]
        public string ReturnIdentification { get; set; }
        [XmlElement(ElementName = "OrgnlGrpInf")]
        public OriginalGroupInformation OriginalGroupInformation { get; set; }
        [XmlElement(ElementName = "OrgnlInstrId")]
        public string OriginalInstructionIdentification { get; set; }
        [XmlElement(ElementName = "OrgnlEndToEndId")]
        public string OriginalEndToEndIdentification { get; set; }
        [XmlElement(ElementName = "OrgnlTxId")]
        public string OriginalTransactionIdentification { get; set; }
        [XmlElement(ElementName = "OrgnlIntrBkSttlmAmt")]
        public OriginalInterbankSettlementAmount OriginalInterbankSettlementAmount { get; set; }
        [XmlElement(ElementName = "RtrdIntrBkSttlmAmt")]
        public ReturnedInterbankSettlementAmount ReturnedInterbankSettlementAmount { get; set; }
        [XmlElement(ElementName = "ChrgBr")]
        public string ChargeBearer { get; set; }
        [XmlElement(ElementName = "InstgAgt")]
        public TransactionInfoInstructingAgent InstructingAgentBIC { get; set; }
        [XmlElement(ElementName = "InstdAgt")]
        public TransactionInfoInstructedAgent InstructedAgentBIC { get; set; }
        [XmlElement(ElementName = "RtrRsnInf")]
        public ReturnReasonInformation ReturnReasonInformation { get; set; }
        [XmlElement(ElementName = "OrgnlTxRef")]
        public OriginalTransactionReference OriginalTransactionReference { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("returnIdentification", ReturnIdentification);
            dictionary.Add("originalInstructionIdentification", OriginalInstructionIdentification);
            dictionary.Add("originalEndToEndIdentification", OriginalEndToEndIdentification);
            dictionary.Add("originalTransactionIdentification", OriginalTransactionIdentification);
            dictionary.Add("chargeBearer", ChargeBearer);

            OriginalGroupInformation?.AddToDictionary(dictionary);
            OriginalInterbankSettlementAmount?.AddToDictionary(dictionary);
            ReturnedInterbankSettlementAmount?.AddToDictionary(dictionary);
            InstructedAgentBIC?.AddToDictionary(dictionary);
            InstructingAgentBIC?.AddToDictionary(dictionary);
            ReturnReasonInformation?.AddToDictionary(dictionary);
            OriginalTransactionReference?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(ReturnIdentification))
                throw new MediatorException("TxInf_RtrId is empty", 1038);

            if (OriginalGroupInformation == null)
                throw new MediatorException("TxInf_OrgnlGrpInf is null", 1038);

            if (string.IsNullOrWhiteSpace(OriginalEndToEndIdentification))
                throw new MediatorException("TxInf_OrgnlEndToEndId is empty", 1038);

            if (string.IsNullOrWhiteSpace(OriginalTransactionIdentification))
                throw new MediatorException("TxInf_OrgnlTxId is empty", 1038);

            if (OriginalInterbankSettlementAmount == null)
                throw new MediatorException("TxInf_OrgnlIntrBkSttlmAmt is null", 1038);

            if (ReturnedInterbankSettlementAmount == null)
                throw new MediatorException("TxInf_RtrdIntrBkSttlmAmt is null", 1038);

            if (ReturnReasonInformation == null)
                throw new MediatorException("TxInf_RtrRsnInf is null", 1038);

            if (OriginalTransactionReference == null)
                throw new MediatorException("TxInf_OrgnlTxRef is null", 1038);

            OriginalGroupInformation.Validate();
            OriginalInterbankSettlementAmount.Validate();
            ReturnedInterbankSettlementAmount.Validate();
            ReturnReasonInformation.Validate();
            OriginalTransactionReference.Validate();
        }
    }

    #region OriginalGroupInformation

    [XmlRoot(ElementName = "OrgnlGrpInf")]
    public class OriginalGroupInformation
    {
        [XmlElement(ElementName = "OrgnlMsgId")]
        public string OriginalMessageIdentification { get; set; }
        [XmlElement(ElementName = "OrgnlMsgNmId")]
        public string OriginalMessageNameIdentification { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("originalMessageIdentification", OriginalMessageIdentification);
            dictionary.Add("originalMessageNameIdentification", OriginalMessageNameIdentification);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(OriginalMessageIdentification))
                throw new MediatorException("TxInf_OrgnlGrpInf_OrgnlMsgId is empty", 1038);

            if (string.IsNullOrWhiteSpace(OriginalMessageNameIdentification))
                throw new MediatorException("TxInf_OrgnlGrpInf_OrgnlMsgNmId is empty", 1038);
        }
    }

    #endregion

    #region OriginalInterbankSettlementAmount

    [XmlRoot(ElementName = "OrgnlIntrBkSttlmAmt")]
    public class OriginalInterbankSettlementAmount
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        [XmlText]
        public string Amount { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("originalInterBankSettlementCcy", Ccy);
            dictionary.Add("originalInterBankSettlementAmount", Amount);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(Amount))
                throw new MediatorException("TxInf_OrgnlIntrBkSttlmAmt is empty", 1038);

            if (string.IsNullOrWhiteSpace(Ccy))
                throw new MediatorException("TxInf_OrgnlIntrBkSttlmAmt_Ccy is empty", 1038);
        }
    }

    #endregion

    #region ReturnedInterbankSettlementAmount

    [XmlRoot(ElementName = "RtrdIntrBkSttlmAmt")]
    public class ReturnedInterbankSettlementAmount
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        [XmlText]
        public string Amount { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("returnedInterBankSettlementCcy", Ccy);
            dictionary.Add("returnedInterBankSettlementAmount", Amount);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(Amount))
                throw new MediatorException("TxInf_RtrdIntrBkSttlmAmt is empty", 1038);

            if (string.IsNullOrWhiteSpace(Ccy))
                throw new MediatorException("TxInf_RtrdIntrBkSttlmAmt_Ccy is empty", 1038);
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

    #region ReturnReasonInformation

    [XmlRoot(ElementName = "RtrRsnInf")]
    public class ReturnReasonInformation
    {
        [XmlElement(ElementName = "RtrOrgtr")]
        public ReturnOriginator ReturnOriginator { get; set; }
        [XmlElement(ElementName = "RtrRsn")]
        public ReturnReason ReturnReason { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            ReturnOriginator?.AddToDictionary(dictionary);
            ReturnReason?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (ReturnOriginator == null)
                throw new MediatorException("TxInf_RtrRsnInf_RtrOrgtr is null", 1038);

            ReturnOriginator.Validate();
        }
    }

    #region ReturnOriginator

    [XmlRoot(ElementName = "RtrOrgtr")]
    public class ReturnOriginator
    {
        [XmlElement(ElementName = "Id")]
        public ReturnOriginatorIdentification Id { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            Id?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (Id == null)
                throw new MediatorException("TxInf_RtrRsnInf_RtrOrgtr_Id is null", 1038);

            Id.Validate();
        }
    }

    #region ReturnOriginatorIdentification

    [XmlRoot(ElementName = "Id")]
    public class ReturnOriginatorIdentification
    {
        [XmlElement(ElementName = "OrgId")]
        public ReturnOriginatorOrganizationIdentification OrganizationIdentification { get; set; }
        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            OrganizationIdentification?.AddToDictionary(dictionary);
        }
        internal void Validate()
        {
            if (OrganizationIdentification == null)
                throw new MediatorException("TxInf_RtrRsnInf_RtrOrgtr_Id_OrgId is null", 1038);

            OrganizationIdentification.Validate();
        }
    }

    #region ReturnOriginatorOrganizationIdentification

    [XmlRoot(ElementName = "OrgId")]
    public class ReturnOriginatorOrganizationIdentification
    {
        [XmlElement(ElementName = "BIC")]
        public string BIC { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("returnReasonOriginatorBIC", BIC);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(BIC))
                throw new MediatorException("TxInf_RtrRsnInf_RtrOrgtr_Id_OrgId_BIC is empty", 1038);
        }
    }

    #endregion

    #endregion

    #endregion

    #region ReturnReason

    [XmlRoot(ElementName = "RtrRsn")]
    public class ReturnReason
    {
        [XmlElement(ElementName = "Prtry")]
        public string Proprietary { get; set; }

        [XmlElement(ElementName = "Cd")]
        public string Code { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("returnReasonOriginatorCode", Code);
            dictionary.Add("returnReasonOriginatorProprietary", Proprietary);
        }
    }

    #endregion

    #endregion    

}


