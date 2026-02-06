using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Pol.PolPacs004.Models
{
    [XmlRoot(ElementName = "GrpHdr")]
    public class GroupHeader
    {
        [XmlElement(ElementName = "MsgId")]
        public string MessageIdentification { get; set; }
        [XmlElement(ElementName = "CreDtTm")]
        public string CreationDateTime { get; set; }
        [XmlElement(ElementName = "NbOfTxs")]
        public string NumberOfTransactions { get; set; }
        [XmlElement(ElementName = "TtlRtrdIntrBkSttlmAmt")]
        public TotalReturnedInterbankSettlementAmount TotalReturnedInterbankSettlementAmount { get; set; }
        [XmlElement(ElementName = "IntrBkSttlmDt")]
        public string InterBankSettlementDate { get; set; }
        [XmlElement(ElementName = "SttlmInf")]
        public SettlementInformation SettlementInformation { get; set; }
        [XmlElement(ElementName = "InstgAgt")]
        public GroupHeaderInstructingAgent InstructingAgent { get; set; }
        [XmlElement(ElementName = "InstdAgt")]
        public GroupHeaderInstructedAgent InstructedAgent { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("messageIdentification", MessageIdentification);
            dictionary.Add("creationDateTime", CreationDateTime);
            dictionary.Add("numberOfTransactions", NumberOfTransactions);
            dictionary.Add("interBankSettlementDate", InterBankSettlementDate);

            TotalReturnedInterbankSettlementAmount?.AddToDictionary(dictionary);
            SettlementInformation?.AddToDictionary(dictionary);
            InstructingAgent?.AddToDictionary(dictionary);
            InstructedAgent?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(MessageIdentification))
                throw new MediatorException("GrpHdr_MsgId is empty", 1038);

            if (string.IsNullOrWhiteSpace(CreationDateTime))
                throw new MediatorException("GrpHdr_CreDtTm is empty", 1038);

            if (string.IsNullOrWhiteSpace(NumberOfTransactions))
                throw new MediatorException("GrpHdr_NbOfTxs is empty", 1038);

            if (TotalReturnedInterbankSettlementAmount == null)
                throw new MediatorException("GrpHdr_TtlRtrdIntrBkSttlmAmt is null", 1038);

            if (string.IsNullOrWhiteSpace(InterBankSettlementDate))
                throw new MediatorException("GrpHdr_IntrBkSttlmDt is empty", 1038);

            if (SettlementInformation == null)
                throw new MediatorException("GrpHdr_SttlmInf is null", 1038);

            TotalReturnedInterbankSettlementAmount.Validate();
            SettlementInformation.Validate();
        }
    }

    #region TotalReturnedInterbankSettlementAmount

    [XmlRoot(ElementName = "TtlRtrdIntrBkSttlmAmt")]
    public class TotalReturnedInterbankSettlementAmount
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        [XmlText]
        public string Amount { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("totalReturnedInterBankSettlementCcy", Ccy);
            dictionary.Add("totalReturnedInterBankSettlementAmount", Amount);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(Ccy))
                throw new MediatorException("GrpHdr_TtlRtrdIntrBkSttlmAmt_Ccy is empty", 1038);

            if (string.IsNullOrWhiteSpace(Amount))
                throw new MediatorException("GrpHdr_TtlRtrdIntrBkSttlmAmt is empty", 1038);
        }
    }

    #endregion

    #region SettlementInformation

    [XmlRoot(ElementName = "SttlmInf")]
    public class SettlementInformation
    {
        [XmlElement(ElementName = "SttlmMtd")]
        public string SettlementMethod { get; set; }
        [XmlElement(ElementName = "ClrSys")]
        public ClearingSystem ClearingSystem { get; set; }//optional

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("settlementMethod", SettlementMethod);

            ClearingSystem?.AddToDictionary(dictionary);
        }

        internal void Validate()
        {
            if (string.IsNullOrWhiteSpace(SettlementMethod))
                throw new MediatorException("GrpHdr_SttlmInf_SttlmMtd is empty", 1038);
        }
    }

    #region ClearingSystem

    [XmlRoot(ElementName = "ClrSys")]
    public class ClearingSystem
    {
        [XmlElement(ElementName = "Prtry")]
        public string Proprietary { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("clearingSystem", Proprietary);
        }
    }

    #endregion

    #endregion

    #region GroupHeaderInstructingAgent

    [XmlRoot(ElementName = "InstgAgt")]
    public class GroupHeaderInstructingAgent
    {
        [XmlElement(ElementName = "FinInstnId")]
        public GroupHeaderInstructingAgentFinancialInstitutionIdentification FinancialInstitutionIdentification { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            FinancialInstitutionIdentification?.AddToDictionary(dictionary);
        }
    }

    #region GroupHeaderInstructingAgentFinancialInstitutionIdentification

    [XmlRoot(ElementName = "FinInstnId")]
    public class GroupHeaderInstructingAgentFinancialInstitutionIdentification
    {
        [XmlElement(ElementName = "BIC")]
        public string BIC { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("groupHeaderInstructingAgentBIC", BIC);
        }
    }

    #endregion

    #endregion

    #region GroupHeaderInstructedAgent

    [XmlRoot(ElementName = "InstdAgt")]
    public class GroupHeaderInstructedAgent
    {
        [XmlElement(ElementName = "FinInstnId")]
        public GroupHeaderInstructedAgentFinancialInstitutionIdentification FinancialInstitutionIdentification { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            FinancialInstitutionIdentification?.AddToDictionary(dictionary);
        }
    }

    #region GroupHeaderInstructedAgentFinancialInstitutionIdentification

    [XmlRoot(ElementName = "FinInstnId")]
    public class GroupHeaderInstructedAgentFinancialInstitutionIdentification
    {
        [XmlElement(ElementName = "BIC")]
        public string BIC { get; set; }

        internal void AddToDictionary(Dictionary<string, string> dictionary)
        {
            dictionary.Add("groupHeaderInstructedAgentBIC", BIC);
        }
    }

    #endregion

    #endregion

}
