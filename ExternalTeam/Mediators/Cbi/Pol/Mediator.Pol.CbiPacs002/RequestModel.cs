using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pol.CbiPacs002
{
    public class RequestModel
    {
        [JsonProperty("messageIdentification", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string MessageIdentification { get; set; }

        [JsonProperty("creationDateTime", Required = Required.Always)]
        public string CreationDateTime { get; set; }

        [JsonProperty("originalMessageIdentification", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string OriginalMessageIdentification { get; set; }

        [JsonProperty("originalMessageNameIdentification", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string OriginalMessageNameIdentification { get; set; }

        [JsonProperty("statusIdentification", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string StatusIdentification { get; set; }

        [JsonProperty("originalInstructionIdentification")]
        public string OriginalInstructionIdentification { get; set; }

        [JsonProperty("originalEndToEndIdentification", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string OriginalEndToEndIdentification { get; set; }

        [JsonProperty("originalTransactionIdentification", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string OriginalTransactionIdentification { get; set; }

        [JsonProperty("transactionStatus", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string TransactionStatus { get; set; }

        [JsonProperty("statusOriginator", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string StatusOriginator { get; set; }

        [JsonProperty("statusReasonCode")]
        public string StatusReasonCode { get; set; }

        [JsonProperty("statusReasonProprietary")]
        public string StatusReasonProprietary { get; set; }

        [JsonProperty("additionalInformation")]
        public string AdditionalInformation { get; set; }

        [JsonProperty("acceptanceDateTime", Required = Required.Always)]
        public string AcceptanceDateTime { get; set; }

        [JsonProperty("interBankSettlementCcy", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string InterBankSettlementCcy { get; set; }

        [JsonProperty("interBankSettlementAmount", Required = Required.Always)]
        public double InterBankSettlementAmount { get; set; }

        [JsonProperty("interBankSettlementDate", Required = Required.Always)]
        public string InterBankSettlementDate { get; set; }

        [JsonProperty("requestedExecutionDate", Required = Required.Always)]
        public string RequestedExecutionDate { get; set; }

        [JsonProperty("serviceLevelCode", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string ServiceLevelCode { get; set; }

        [JsonProperty("purposeCode", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string PurposeCode { get; set; }

        [JsonProperty("remittanceUnstructured")]
        public string RemittanceUnstructured { get; set; }

        [JsonProperty("debtorName", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string DebtorName { get; set; }

        [JsonProperty("debtorAddressLine")]
        public string DebtorAddressLine { get; set; }

        [JsonProperty("debtorCountry")]
        public string DebtorCountry { get; set; }

        [JsonProperty("debtorId")]
        public string DebtorId { get; set; }

        [JsonProperty("debtorIdType")]
        public string DebtorIdType { get; set; }

        [JsonProperty("debtorAccountIBAN", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string DebtorAccountIban { get; set; }

        [JsonProperty("debtorAgentBIC", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string DebtorAgentBic { get; set; }

        [JsonProperty("creditorName", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string CreditorName { get; set; }

        [JsonProperty("creditorAddressLine")]
        public string CreditorAddressLine { get; set; }

        [JsonProperty("creditorCountry")]
        public string CreditorCountry { get; set; }

        [JsonProperty("creditorId")]
        public string CreditorId { get; set; }

        [JsonProperty("creditorIdType")]
        public string CreditorIdType { get; set; }

        [JsonProperty("creditorAgentBIC", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string CreditorAgentBic { get; set; }

        [JsonProperty("creditorAccountIBAN", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string CreditorAccountIban { get; set; }

        [JsonProperty("overrideTime", Required = Required.Always)]
        public bool OverrideTime { get; set; }

        internal void ValidateRequest()
        {
            var errorList = new List<ErrorItem>();
            if (string.IsNullOrWhiteSpace(CreationDateTime))
                errorList.Add(new ErrorItem { Code = 1313, ParamName = "CreationDateTime", ParamPath = "CreationDateTime" });

            if (string.IsNullOrWhiteSpace(InterBankSettlementDate))
                errorList.Add(new ErrorItem { Code = 1313, ParamName = "InterBankSettlementDate", ParamPath = "InterBankSettlementDate" });

            if (string.IsNullOrWhiteSpace(RequestedExecutionDate))
                errorList.Add(new ErrorItem { Code = 1313, ParamName = "RequestedExecutionDate", ParamPath = "RequestedExecutionDate" });

            if (string.IsNullOrWhiteSpace(AcceptanceDateTime))
                errorList.Add(new ErrorItem { Code = 1313, ParamName = "AcceptanceDateTime", ParamPath = "AcceptanceDateTime" });

            if (errorList.Any())
                throw new MediatorException("Invalid date params", 1038, errorList);
        }

        internal void RecalculateRequest(TimeSpan diffTime)
        {
            AcceptanceDateTime = PersianDateTimeHelper.Now.Add(diffTime).ToString("yyyy-MM-ddTHH:mm:ss");
        }

        internal string GenerateXML()
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                      <Document>
                        <FIToFIPmtStsRpt>
                            <GrpHdr>
                                <MsgId>{MessageIdentification}</MsgId>
                                <CreDtTm>{CreationDateTime}</CreDtTm>
                            </GrpHdr>
                            <OrgnlGrpInfAndSts>
                                <OrgnlMsgId>{OriginalMessageIdentification}</OrgnlMsgId>
                                <OrgnlMsgNmId>{OriginalMessageNameIdentification}</OrgnlMsgNmId>
                            </OrgnlGrpInfAndSts>
                            <TxInfAndSts>
                                <StsId>{StatusIdentification}</StsId>
                                {(string.IsNullOrWhiteSpace(OriginalInstructionIdentification) ? string.Empty : $"<OrgnlInstrId>{OriginalInstructionIdentification}</OrgnlInstrId>")}
                                <OrgnlEndToEndId>{OriginalEndToEndIdentification}</OrgnlEndToEndId>
                                <OrgnlTxId>{OriginalTransactionIdentification}</OrgnlTxId>
                                <TxSts>{TransactionStatus}</TxSts>
                                <StsRsnInf>
                                    <Orgtr>
                                        <Id>
                                            <OrgId>
                                                <AnyBIC>{StatusOriginator}</AnyBIC>
                                            </OrgId>
                                        </Id>
                                    </Orgtr>
                                    {(string.IsNullOrWhiteSpace(StatusReasonCode) ? string.Empty : $@"
                                    <Rsn>
                                        <Cd>{StatusReasonCode}</Cd>
                                    </Rsn>")}
                                    {(string.IsNullOrWhiteSpace(AdditionalInformation) ? string.Empty : $@"<AddtlInf>{AdditionalInformation}</AddtlInf>")}
                                </StsRsnInf>
                                <AccptncDtTm>{AcceptanceDateTime}</AccptncDtTm>
                                <OrgnlTxRef>
                                    <IntrBkSttlmAmt Ccy=""{InterBankSettlementCcy}"">{InterBankSettlementAmount}</IntrBkSttlmAmt>
                                    <IntrBkSttlmDt>{InterBankSettlementDate}</IntrBkSttlmDt>
                                    <ReqdExctnDt>{RequestedExecutionDate}</ReqdExctnDt>
                                    <PmtTpInf>
                                        <SvcLvl>
                                            <Cd>{ServiceLevelCode}</Cd>
                                        </SvcLvl>
                                    </PmtTpInf>
                                    <Purp>
                                        <Cd>{PurposeCode}</Cd>
                                    </Purp>
                                    {(string.IsNullOrWhiteSpace(RemittanceUnstructured) ? string.Empty : $@"
                                    <RmtInf>
                                        <Ustrd>{RemittanceUnstructured}</Ustrd>
                                    </RmtInf>")}
                                    <Dbtr>
                                        <Nm>{DebtorName}</Nm>
                                        {(DebtorPostalAddressHasValue() ? $@"
                                        <PstlAdr>
                                            {(string.IsNullOrWhiteSpace(DebtorAddressLine) ? string.Empty : $"<AdrLine>{DebtorAddressLine}</AdrLine>")}
                                            {(string.IsNullOrWhiteSpace(DebtorCountry) ? string.Empty : $"<Ctry>{DebtorCountry}</Ctry>")}
                                        </PstlAdr>" : string.Empty)}
                                        {(DebtorPrivateIdentificationHasValue() ? $@"
                                        <Id>
                                             <PrvtId>
                                                  <OthrId>
                                                      {(string.IsNullOrWhiteSpace(DebtorId) ? string.Empty : $"<Id>{DebtorId}</Id>")}
                                                      {(string.IsNullOrWhiteSpace(DebtorIdType) ? string.Empty : $"<IdTp>{DebtorIdType}</IdTp>")}
                                                  </OthrId>
                                             </PrvtId>
                                        </Id>" : string.Empty)}
                                    </Dbtr>
                                    <DbtrAcct>
                                        <Id>
                                            <IBAN>{DebtorAccountIban}</IBAN>
                                        </Id>
                                    </DbtrAcct>
                                    <DbtrAgt>
                                        <FinInstnId>
                                            <BICFI>{DebtorAgentBic}</BICFI>
                                        </FinInstnId>
                                    </DbtrAgt>
                                    <CdtrAgt>
                                        <FinInstnId>
                                            <BICFI>{CreditorAgentBic}</BICFI>
                                        </FinInstnId>
                                    </CdtrAgt>
                                    <Cdtr>
                                        <Nm>{CreditorName}</Nm>
                                        {(CreditorPostalAddressHasValue() ? $@"
                                        <PstlAdr>
                                            {(string.IsNullOrWhiteSpace(CreditorAddressLine) ? string.Empty : $"<AdrLine>{CreditorAddressLine}</AdrLine>")}
                                            {(string.IsNullOrWhiteSpace(CreditorCountry) ? string.Empty : $"<Ctry>{CreditorCountry}</Ctry>")}
                                        </PstlAdr>" : string.Empty)}
                                        {(CreditorPrivateIdentificationHasValue() ? $@"
                                        <Id>
                                           <PrvtId>
                                                <OthrId>
                                                    {(string.IsNullOrWhiteSpace(CreditorId) ? string.Empty : $"<Id>{CreditorId}</Id>")}
                                                    {(string.IsNullOrWhiteSpace(CreditorIdType) ? string.Empty : $"<IdTp>{CreditorIdType}</IdTp>")}
                                                </OthrId>
                                           </PrvtId>
                                        </Id>" : string.Empty)}
                                    </Cdtr>
                                    <CdtrAcct>
                                        <Id>
                                            <IBAN>{CreditorAccountIban}</IBAN>
                                        </Id>
                                    </CdtrAcct>
                                </OrgnlTxRef>
                            </TxInfAndSts>
                        </FIToFIPmtStsRpt>
                    </Document>";
        }

        #region Private Methods
        private bool DebtorPostalAddressHasValue()
        {
            return !string.IsNullOrWhiteSpace(DebtorAddressLine) || !string.IsNullOrWhiteSpace(DebtorCountry);
        }
        private bool CreditorPostalAddressHasValue()
        {
            return !string.IsNullOrWhiteSpace(CreditorAddressLine) || !string.IsNullOrWhiteSpace(CreditorCountry);
        }
        private bool DebtorPrivateIdentificationHasValue()
        {
            return !string.IsNullOrWhiteSpace(DebtorId) || !string.IsNullOrWhiteSpace(DebtorIdType);
        }
        private bool CreditorPrivateIdentificationHasValue()
        {
            return !string.IsNullOrWhiteSpace(CreditorId) || !string.IsNullOrWhiteSpace(CreditorIdType);
        }
        #endregion
    }
}
