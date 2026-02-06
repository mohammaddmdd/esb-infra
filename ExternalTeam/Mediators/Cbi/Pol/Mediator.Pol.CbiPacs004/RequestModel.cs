using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pol.CbiPacs004
{
    public class RequestModel
    {
        [JsonProperty("messageIdentification", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string MessageIdentification { get; set; }

        [JsonProperty("creationDateTime", Required = Required.Always)]
        public string CreationDateTime { get; set; }

        [JsonProperty("numberOfTransactions", Required = Required.Always)]
        public int NumberOfTransactions { get; set; }

        [JsonProperty("totalReturnedInterBankSettlementCcy", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string TotalReturnedInterBankSettlementCcy { get; set; }

        [JsonProperty("totalReturnedInterBankSettlementAmount", Required = Required.Always)]
        public double TotalReturnedInterBankSettlementAmount { get; set; }

        [JsonProperty("interBankSettlementDate", Required = Required.Always)]
        public string InterBankSettlementDate { get; set; }

        [JsonProperty("settlementMethod", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string SettlementMethod { get; set; }

        [JsonProperty("clearingSystem")]
        public string ClearingSystem { get; set; }

        [JsonProperty("groupHeaderInstructingAgentBIC")]
        public string GroupHeaderInstructingAgentBic { get; set; }

        [JsonProperty("groupHeaderInstructedAgentBIC")]
        public string GroupHeaderInstructedAgentBic { get; set; }

        [JsonProperty("returnIdentification", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string ReturnIdentification { get; set; }

        [JsonProperty("originalMessageIdentification", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string OriginalMessageIdentification { get; set; }

        [JsonProperty("originalMessageNameIdentification", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string OriginalMessageNameIdentification { get; set; }

        [JsonProperty("originalInstructionIdentification")]
        public string OriginalInstructionIdentification { get; set; }

        [JsonProperty("originalEndToEndIdentification", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string OriginalEndToEndIdentification { get; set; }

        [JsonProperty("originalTransactionIdentification", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string OriginalTransactionIdentification { get; set; }

        [JsonProperty("originalInterBankSettlementCcy", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string OriginalInterBankSettlementCcy { get; set; }

        [JsonProperty("originalInterBankSettlementAmount", Required = Required.Always)]
        public double OriginalInterBankSettlementAmount { get; set; }

        [JsonProperty("returnedInterBankSettlementCcy", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string ReturnedInterBankSettlementCcy { get; set; }

        [JsonProperty("returnedInterBankSettlementAmount", Required = Required.Always)]
        public double ReturnedInterBankSettlementAmount { get; set; }

        [JsonProperty("chargeBearer")]
        public string ChargeBearer { get; set; }

        [JsonProperty("transactionInfoInstructingAgentBIC")]
        public string TransactionInfoInstructingAgentBic { get; set; }

        [JsonProperty("transactionInfoInstructedAgentBIC")]
        public string TransactionInfoInstructedAgentBic { get; set; }

        [JsonProperty("returnReasonOriginatorBIC", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string ReturnReasonOriginatorBic { get; set; }

        [JsonProperty("returnReasonOriginatorCode")]
        public string ReturnReasonOriginatorCode { get; set; }

        [JsonProperty("returnReasonOriginatorProprietary")]
        public string ReturnReasonOriginatorProprietary { get; set; }

        [JsonProperty("originalInterBankSettlementDate", Required = Required.Always)]
        public string OriginalInterBankSettlementDate { get; set; }

        [JsonProperty("originalServiceLevelCode", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string OriginalServiceLevelCode { get; set; }

        [JsonProperty("originalLocalInstrumentProprietary", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string OriginalLocalInstrumentProprietary { get; set; }

        [JsonProperty("purposeCode", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string PurposeCode { get; set; }

        [JsonProperty("remittanceUnstructured")]
        public string RemittanceUnstructured { get; set; }

        [JsonProperty("ultimateDebtorName")]
        public string UltimateDebtorName { get; set; }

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

        [JsonProperty("creditorAgentBIC", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string CreditorAgentBic { get; set; }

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

        [JsonProperty("creditorAccountIBAN", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string CreditorAccountIban { get; set; }

        [JsonProperty("ultimateCreditorName")]
        public string UltimateCreditorName { get; set; }

        [JsonProperty("remittancetype")]
        public string Remittancetype { get; set; }

        internal string GenerateXML()
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                      <Document>
                        <pacs.004.001.01>
                          <GrpHdr>
                              <MsgId>{MessageIdentification}</MsgId>
                              <CreDtTm>{CreationDateTime}</CreDtTm>
                              <NbOfTxs>{NumberOfTransactions}</NbOfTxs>
                              <TtlRtrdIntrBkSttlmAmt Ccy=""{TotalReturnedInterBankSettlementCcy}"">{TotalReturnedInterBankSettlementAmount}</TtlRtrdIntrBkSttlmAmt>
                              <IntrBkSttlmDt>{InterBankSettlementDate}</IntrBkSttlmDt>
                              <SttlmInf>
                                  <SttlmMtd>{SettlementMethod}</SttlmMtd>
                                  {(string.IsNullOrWhiteSpace(ClearingSystem) ? string.Empty : $@"
                                  <ClrSys>
                                      <Prtry>{ClearingSystem}</Prtry>
                                  </ClrSys>")}
                              </SttlmInf>
                          </GrpHdr>
                          <TxInf>
                              <RtrId>{ReturnIdentification}</RtrId>
                              <OrgnlGrpInf>
                                  <OrgnlMsgId>{OriginalMessageIdentification}</OrgnlMsgId>
                                  <OrgnlMsgNmId>{OriginalMessageNameIdentification}</OrgnlMsgNmId>
                              </OrgnlGrpInf>
                              {(string.IsNullOrWhiteSpace(OriginalInstructionIdentification) ? string.Empty : $@"<OrgnlInstrId>{OriginalInstructionIdentification}</OrgnlInstrId>")}
                              <OrgnlEndToEndId>{OriginalEndToEndIdentification}</OrgnlEndToEndId>
                              <OrgnlTxId>{OriginalTransactionIdentification}</OrgnlTxId>
                              <OrgnlIntrBkSttlmAmt Ccy=""{OriginalInterBankSettlementCcy}"">{OriginalInterBankSettlementAmount}</OrgnlIntrBkSttlmAmt>
                              <RtrdIntrBkSttlmAmt Ccy=""{ReturnedInterBankSettlementCcy}"">{ReturnedInterBankSettlementAmount}</RtrdIntrBkSttlmAmt>
                              {(string.IsNullOrWhiteSpace(ChargeBearer) ? string.Empty : $@"<ChrgBr>{ChargeBearer}</ChrgBr>")}
                          <RtrRsnInf>
                              <RtrOrgtr>
                                  <Id>
                                  <OrgId>
                                      <BIC>{ReturnReasonOriginatorBic}</BIC>
                                  </OrgId>
                                  </Id>
                              </RtrOrgtr>
                              {(ReturnReasonHasValue() ? $@"
                              <RtrRsn>
                                  {(string.IsNullOrWhiteSpace(ReturnReasonOriginatorProprietary) ? string.Empty : $@"<Prtry>{ReturnReasonOriginatorProprietary}</Prtry>")}
                                  {(string.IsNullOrWhiteSpace(ReturnReasonOriginatorCode) ? string.Empty : $@"<Cd>{ReturnReasonOriginatorCode}</Cd>")}
                              </RtrRsn>" : string.Empty)}
                          </RtrRsnInf>
                          <OrgnlTxRef>
                            <IntrBkSttlmDt>{OriginalInterBankSettlementDate}</IntrBkSttlmDt>
                            <PmtTpInf>
                                <SvcLvl>
                                    <Cd>{OriginalServiceLevelCode}</Cd>
                                </SvcLvl>
                                <LclInstrm>
                                    <Prtry>{OriginalLocalInstrumentProprietary}</Prtry>
                                </LclInstrm>
                            </PmtTpInf>
                            <Purp>
                                <Cd>{PurposeCode}</Cd>
                            </Purp>
                            {(string.IsNullOrWhiteSpace(RemittanceUnstructured) && (string.IsNullOrWhiteSpace(Remittancetype)) ? string.Empty : $@"
                            <RmtInf>
                                {(string.IsNullOrWhiteSpace(RemittanceUnstructured) ? string.Empty : $@"<Ustrd>{RemittanceUnstructured}</Ustrd>")}
                                <Strd>
                                    <RfrdDocInf>
                                        <RfrdDocTp>
                                            {(string.IsNullOrWhiteSpace(Remittancetype) ? string.Empty : $@"<Prtry>{Remittancetype}</Prtry>")}
                                        </RfrdDocTp>
                                    </RfrdDocInf>
                                </Strd>
                            </RmtInf>")}
                            <Dbtr>
                                <Nm>{DebtorName}</Nm>
                                {(DebtorPostalAddressHasValue() ? $@"
                                <PstlAdr>
                                    {(string.IsNullOrWhiteSpace(DebtorAddressLine) ? string.Empty : $@"<AdrLine>{DebtorAddressLine}</AdrLine>")}
                                    {(string.IsNullOrWhiteSpace(DebtorCountry) ? string.Empty : $@"<Ctry>{DebtorCountry}</Ctry>")}
                                </PstlAdr>" : string.Empty)}
                                {(DebtorGenericIdentificationHasValue() ? $@"
                                <Id>
                                    <PrvtId>
                                        <OthrId>
                                            {(string.IsNullOrWhiteSpace(DebtorId) ? string.Empty : $@"<Id>{DebtorId}</Id>")}
                                            {(string.IsNullOrWhiteSpace(DebtorIdType) ? string.Empty : $@"<IdTp>{DebtorIdType}</IdTp>")}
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
                                  <BIC>{DebtorAgentBic}</BIC>
                                </FinInstnId>
                            </DbtrAgt>
                            <CdtrAgt>
                                <FinInstnId>
                                  <BIC>{CreditorAgentBic}</BIC>
                                </FinInstnId>
                            </CdtrAgt>
                            <Cdtr>
                                <Nm>{CreditorName}</Nm>
                                {(CreditorPostalAddressHasValue() ? $@"
                                <PstlAdr>
                                    {(string.IsNullOrWhiteSpace(CreditorAddressLine) ? string.Empty : $@"<AdrLine>{CreditorAddressLine}</AdrLine>")}
                                    {(string.IsNullOrWhiteSpace(CreditorCountry) ? string.Empty : $@"<Ctry>{CreditorCountry}</Ctry>")}
                                </PstlAdr>" : string.Empty)}
                                {(CreditorGenericIdentificationHasValue() ? $@"<Id>
                                    <PrvtId>
                                        <OthrId>
                                             {(string.IsNullOrWhiteSpace(CreditorId) ? string.Empty : $@"<Id>{CreditorId}</Id>")}
                                             {(string.IsNullOrWhiteSpace(CreditorIdType) ? string.Empty : $@"<IdTp>{CreditorIdType}</IdTp>")}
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
                          </TxInf>
                        </pacs.004.001.01>
                      </Document>";
        }

        internal void Validate()
        {
            var errorList = new List<ErrorItem>();

            if (string.IsNullOrWhiteSpace(CreationDateTime))
                errorList.Add(new ErrorItem() { Code = 1313, ParamName = "CreationDateTime", ParamPath = "CreationDateTime" });

            if (string.IsNullOrWhiteSpace(InterBankSettlementDate))
                errorList.Add(new ErrorItem() { Code = 1313, ParamName = "InterbankSettlementDate", ParamPath = "InterbankSettlementDate" });

            if (string.IsNullOrWhiteSpace(OriginalInterBankSettlementDate))
                errorList.Add(new ErrorItem() { Code = 1313, ParamName = "OriginalInterBankSettlementDate", ParamPath = "OriginalInterBankSettlementDate" });

            if (errorList.Any())
                throw new MediatorException("Invalid date params", 1038, errorList);
        }

        #region Private Methods

        private bool ReturnReasonHasValue() => !string.IsNullOrWhiteSpace(ReturnReasonOriginatorCode) || !string.IsNullOrWhiteSpace(ReturnReasonOriginatorProprietary);

        private bool DebtorPostalAddressHasValue() => !string.IsNullOrWhiteSpace(DebtorAddressLine) || !string.IsNullOrWhiteSpace(DebtorCountry);

        private bool DebtorGenericIdentificationHasValue() => !string.IsNullOrWhiteSpace(DebtorId) || !string.IsNullOrWhiteSpace(DebtorIdType);

        private bool CreditorPostalAddressHasValue() => !string.IsNullOrWhiteSpace(CreditorAddressLine) || !string.IsNullOrWhiteSpace(CreditorCountry);

        private bool CreditorGenericIdentificationHasValue() => !string.IsNullOrWhiteSpace(CreditorId) || !string.IsNullOrWhiteSpace(CreditorIdType);

        #endregion
    }
}

