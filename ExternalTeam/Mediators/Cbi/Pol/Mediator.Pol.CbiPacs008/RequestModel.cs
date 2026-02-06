using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Mediator.Pol.CbiPacs008
{
    public class RequestModel
    {
        #region GroupHeader

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string MessageIdentification { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string CreationDateTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int NumberOfTransactions { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string TotalInterBankSettlementCcy { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double TotalInterBankSettlementAmount { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string InterBankSettlementDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string SettlementMethod { get; set; }

        public string ClearingSystem { get; set; }

        public string GroupHeaderInstructingAgentBIC { get; set; }

        public string GroupHeaderInstructedAgentBIC { get; set; }

        #endregion

        #region CreditTransferTransaction

        public string InstructionIdentification { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string EndtoEndIdentification { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string TransactionIdentification { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string ServiceLevelCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string LocalInstrumentProprietary { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string InterBankSettlementCcy { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double InterBankSettlementAmount { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string AcceptanceDateTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string ChargeBearer { get; set; }

        public string TransactionInfoInstructingAgentBIC { get; set; }

        public string TransactionInfoInstructedAgentBIC { get; set; }

        public string UltimateDebtorName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string DebtorName { get; set; }

        public string DebtorAddressLine { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string DebtorCountry { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string DebtorId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string DebtorIdType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string DebtorAccountIBAN { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string DebtorAgentBIC { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string CreditorAgentBIC { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string CreditorName { get; set; }

        public string CreditorAddressLine { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string CreditorCountry { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string CreditorAccountIBAN { get; set; }

        public string UltimateCreditorName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string PurposeCode { get; set; }

        public string RemittanceUnstructured { get; set; }

        public string RfrdDocTpPrtry { get; set; }

        public string AddtlRmtInf { get; set; }

        #endregion

        [JsonProperty("overrideTime", Required = Required.Always)]
        public bool OverrideTime { get; set; }

        internal void RecalculateRequest(TimeSpan diffTime)
        {
            AcceptanceDateTime = PersianDateTimeHelper.Now.Add(diffTime).ToString("yyyy-MM-ddTHH:mm:ss");
        }

        internal string GenerateXML()
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                       <Document>
                           <pacs.008.001.01> 
                                <GrpHdr> 
                                     <MsgId>{MessageIdentification}</MsgId> 
                                     <CreDtTm>{CreationDateTime}</CreDtTm>         
                                     <NbOfTxs>{NumberOfTransactions}</NbOfTxs>         
                                     <TtlIntrBkSttlmAmt Ccy=""{TotalInterBankSettlementCcy}"">{TotalInterBankSettlementAmount}</TtlIntrBkSttlmAmt>         
                                     <IntrBkSttlmDt>{InterBankSettlementDate}</IntrBkSttlmDt>          
                                     <SttlmInf>          
                                       <SttlmMtd>{SettlementMethod}</SttlmMtd>                             
                                     </SttlmInf>                                                      
                                </GrpHdr> 
                                 <CdtTrfTxInf>
                                     <PmtId>          
                                         {(!string.IsNullOrWhiteSpace(InstructionIdentification) ? $"<InstrId>{InstructionIdentification}</InstrId>" : string.Empty)}          
                                         <EndToEndId>{EndtoEndIdentification}</EndToEndId>          
                                         <TxId>{TransactionIdentification}</TxId>          
                                     </PmtId>
                                     <PmtTpInf>
                                         <SvcLvl>
                                             <Cd>{ServiceLevelCode}</Cd>
                                         </SvcLvl>
                                         <LclInstrm>
                                             <Prtry>{LocalInstrumentProprietary}</Prtry>
                                         </LclInstrm>
                                     </PmtTpInf>
                                     <IntrBkSttlmAmt Ccy=""{InterBankSettlementCcy}"">{InterBankSettlementAmount}</IntrBkSttlmAmt>
                                     <AccptncDtTm>{AcceptanceDateTime}</AccptncDtTm>    
                                     <ChrgBr>{ChargeBearer}</ChrgBr>
                                     <Dbtr>
                                          <Nm>{DebtorName}</Nm>
                                           <PstlAdr>
                                               {(!string.IsNullOrWhiteSpace(DebtorAddressLine) ? $"<AdrLine>{DebtorAddressLine}</AdrLine>" : string.Empty)}
                                              <Ctry>{DebtorCountry}</Ctry>
                                          </PstlAdr>
                                         <Id>
                                           <PrvtId>
                                              <OthrId>
                                                  <Id>{DebtorId}</Id>
                                                  <IdTp>{DebtorIdType}</IdTp>
                                              </OthrId>
                                          </PrvtId>
                                         </Id>
                                     </Dbtr>
                                 <DbtrAcct>
                                     <Id>
                                         <IBAN>{DebtorAccountIBAN}</IBAN>
                                     </Id>
                                 </DbtrAcct>
                                 <DbtrAgt>
                                     <FinInstnId>
                                         <BIC>{DebtorAgentBIC}</BIC>
                                     </FinInstnId>
                                 </DbtrAgt>
                                 <CdtrAgt>
                                     <FinInstnId>
                                         <BIC>{CreditorAgentBIC}</BIC>
                                     </FinInstnId>
                                 </CdtrAgt>
                                 <Cdtr>
                                    <Nm>{CreditorName}</Nm>
                                      <PstlAdr>
                                          {(!string.IsNullOrWhiteSpace(CreditorAddressLine) ? $"<AdrLine>{CreditorAddressLine}</AdrLine>" : string.Empty)}
                                         <Ctry>{CreditorCountry}</Ctry>
                                     </PstlAdr>                        
                                 </Cdtr>
                                 <CdtrAcct>
                                     <Id>
                                         <IBAN>{CreditorAccountIBAN}</IBAN>
                                     </Id>
                                 </CdtrAcct>
                                 <Purp>
                                     <Cd>{PurposeCode}</Cd>
                                 </Purp>
                                 <RmtInf>
                                    {(!string.IsNullOrWhiteSpace(RemittanceUnstructured) ? $@" <Ustrd>{RemittanceUnstructured}</Ustrd> " : string.Empty)}
                                    <Strd>
                                        <RfrdDocInf>
                                            <RfrdDocTp>
                                                {(!string.IsNullOrWhiteSpace(RfrdDocTpPrtry) ? $@" <Prtry>{RfrdDocTpPrtry}</Prtry> " : string.Empty)}
                                            </RfrdDocTp>
                                        </RfrdDocInf>
                                        {(!string.IsNullOrWhiteSpace(AddtlRmtInf) ? $@" <AddtlRmtInf>{AddtlRmtInf}</AddtlRmtInf> " : string.Empty)}
                                    </Strd>                                  
                                 </RmtInf>                                                                                              
                             </CdtTrfTxInf>
                           </pacs.008.001.01>
                       </Document>";
        }

        internal async Task ValidateRequestAsync(IRequestManager requestManager)
        {
            var message = await requestManager.GetResultMessageByRsCode(1313);

            var errorList = new List<ErrorItem>();

            if (string.IsNullOrWhiteSpace(CreationDateTime))
                errorList.Add(new ErrorItem() { Code = message.RsCode, ParamName = "CreationDateTime", Desc = message.FaMessage, ParamPath = "CreationDateTime" });

            if (string.IsNullOrWhiteSpace(InterBankSettlementDate))
                errorList.Add(new ErrorItem() { Code = message.RsCode, ParamName = "InterBankSettlementDate", Desc = message.FaMessage, ParamPath = "InterBankSettlementDate" });

            if (string.IsNullOrWhiteSpace(AcceptanceDateTime))
                errorList.Add(new ErrorItem() { Code = message.RsCode, ParamName = "AcceptanceDateTime", Desc = message.FaMessage, ParamPath = "AcceptanceDateTime" });

            if (errorList.Any())
                throw new MediatorException("DateTime Params Required", 1038, errorList);
        }
    }
}
