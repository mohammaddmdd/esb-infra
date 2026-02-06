using System.Text;
using UnitTest.Infrastructure;
using Xunit;
using System.Threading.Tasks;
using FluentAssertions;
using System.Xml;

namespace MediatorTests.Public.Pol.CBI.CbiPacs002
{
    public class FlowTest : MediatorInitializer<Mediator.Pol.CbiPacs002.Mediator>
    {
        [Fact]
        public async Task With_Valid_inputs_Xml_Should_Build_ProperlyAsync()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GetValidRequestModel());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);         

            var acctual = DispatcherMessage.GetExtraValue<string>("PaymentXmlRequest");
            var actualDoc = new XmlDocument();
            actualDoc.LoadXml(acctual);

            actualDoc.ToString().Contains(GetValidRequestAsXml());
        }

        [Fact]
        public async Task If_Optional_Properties_Like_Creditor_Properties_Sent_with_Empty_Values_Xml_Should_Build_Without_Relevant_XmlTags()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GetValidRequestModelWithCreditorWithEmptyProperties());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);                      

            var acctual = DispatcherMessage.GetExtraValue<string>("PaymentXmlRequest");
            var actualDoc = new XmlDocument();
            actualDoc.LoadXml(acctual);

            actualDoc.ToString().Contains(GetValidRequestWithEmptyCreditorAsXml());
        }

        [Fact]
        public async Task If_Optional_Properties_Like_Creditor_Properties_Not_Sent_Xml_Should_Build_Without_Relevant_XmlTags()
        {
            DispatcherMessage.RequestHeaders = new System.Collections.Generic.Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(GetValidRequestModelWithEmptyCreditor());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);            

            var acctual = DispatcherMessage.GetExtraValue<string>("PaymentXmlRequest");
            var actualDoc = new XmlDocument();
            actualDoc.LoadXml(acctual);

            actualDoc.ToString().Contains(GetValidRequestWithEmptyCreditorAsXml());
        }


        #region private methods
        private string GetValidRequestModel()
        {
            return @"{
                        ""messageIdentification"": ""1"",
                        ""creationDateTime"": ""1"",
                        ""originalMessageIdentification"": ""1"",
                        ""originalMessageNameIdentification"": ""1"",
                        ""statusIdentification"": ""1"",
                        ""originalInstructionIdentification"": ""1"",
                        ""originalEndToEndIdentification"": ""1"",
                        ""originalTransactionIdentification"": ""1"",
                        ""transactionStatus"": ""1"",
                        ""statusOriginator"": ""1"",
                        ""statusReasonCode"": ""1"",
                        ""statusReasonProprietary"": ""1"",
                        ""additionalInformation"": ""1"",
                        ""acceptanceDateTime"": ""1"",
                        ""interBankSettlementCcy"": ""1"",
                        ""interBankSettlementAmount"": 1,
                        ""interBankSettlementDate"": ""1"",
                        ""requestedExecutionDate"": ""1"",
                        ""serviceLevelCode"": ""1"",
                        ""purposeCode"": ""1"",
                        ""remittanceUnstructured"": ""1"",
                        ""debtorName"": ""1"",
                        ""debtorAddressLine"": ""1"",
                        ""debtorCountry"": ""1"",
                        ""debtorId"": ""1"",
                        ""debtorIdType"": ""1"",
                        ""debtorAccountIBAN"": ""1"",
                        ""debtorAgentBIC"": ""1"",
                        ""creditorName"": ""1"",
                        ""creditorAddressLine"": ""1"",
                        ""creditorCountry"": ""1"",
                        ""creditorId"": ""1"",
                        ""creditorIdType"": ""1"",
                        ""creditorAgentBIC"": ""1"",
                        ""creditorAccountIBAN"": ""1"",
                        ""overrideTime"":true

                    }";
        }

        private string GetValidRequestAsXml()
        {
            return @"
                                <OrgnlTxRef>
                                    <IntrBkSttlmAmt Ccy=""1"">1</IntrBkSttlmAmt>
                                    <IntrBkSttlmDt>1</IntrBkSttlmDt>
                                    <ReqdExctnDt>1</ReqdExctnDt>
                                    <PmtTpInf>
                                        <SvcLvl>
                                            <Cd>1</Cd>
                                        </SvcLvl>
                                    </PmtTpInf>
                                    <Purp>
                                        <Cd>1</Cd>
                                    </Purp>
                                    
                                    <RmtInf>
                                        <Ustrd>1</Ustrd>
                                    </RmtInf>
                                    <Dbtr>
                                        <Nm>1</Nm>
                                        
                                        <PstlAdr>
                                            <AdrLine>1</AdrLine>
                                            <Ctry>1</Ctry>
                                        </PstlAdr>
                                        
                                        <Id>
                                             <OthrId>
                                                  <PrvtId>
                                                      <Id>1</Id>
                                                      <IdTp>1</IdTp>
                                                  </PrvtId>
                                             </OthrId>
                                        </Id>
                                    </Dbtr>
                                    <DbtrAcct>
                                        <Id>
                                            <IBAN>1</IBAN>
                                        </Id>
                                    </DbtrAcct>
                                    <DbtrAgt>
                                        <FinInstnId>
                                            <BICFI>1</BICFI>
                                        </FinInstnId>
                                    </DbtrAgt>
                                    <CdtrAgt>
                                        <FinInstnId>
                                            <BICFI>1</BICFI>
                                        </FinInstnId>
                                    </CdtrAgt>
                                    <Cdtr>
                                        <Nm>1</Nm>
                                        
                                        <PstlAdr>
                                            <AdrLine>1</AdrLine>
                                            <Ctry>1</Ctry>
                                        </PstlAdr>
                                        
                                        <Id>
                                           <OthrId>
                                                <PrvtId>
                                                    <Id>1</Id>
                                                    <IdTp>1</IdTp>
                                                </PrvtId>
                                           </OthrId>
                                        </Id>
                                    </Cdtr>
                                    <CdtrAcct>
                                        <Id>
                                            <IBAN>1</IBAN>
                                        </Id>
                                    </CdtrAcct>
                                </OrgnlTxRef>
                            </TxInfAndSts>
                        </FIToFIPmtStsRpt>
                    </Document>";
        }

        private string GetValidRequestModelWithCreditorWithEmptyProperties()
        {
            return @"
             {
                ""messageIdentification"": ""1"",
                ""creationDateTime"": ""1"",
                ""originalMessageIdentification"": ""1"",
                ""originalMessageNameIdentification"": ""1"",
                ""statusIdentification"": ""1"",
                ""originalInstructionIdentification"": ""1"",
                ""originalEndToEndIdentification"": ""1"",
                ""originalTransactionIdentification"": ""1"",
                ""transactionStatus"": ""1"",
                ""statusOriginator"": ""1"",
                ""statusReasonCode"": ""1"",
                ""statusReasonProprietary"": ""1"",
                ""additionalInformation"": ""1"",
                ""acceptanceDateTime"": ""1"",
                ""interBankSettlementCcy"": ""1"",
                ""interBankSettlementAmount"": 1,
                ""interBankSettlementDate"": ""1"",
                ""requestedExecutionDate"": ""1"",
                ""serviceLevelCode"": ""1"",
                ""purposeCode"": ""1"",
                ""remittanceUnstructured"": ""1"",
                ""debtorName"": ""1"",
                ""debtorAddressLine"": ""1"",
                ""debtorCountry"": ""1"",
                ""debtorId"": ""1"",
                ""debtorIdType"": ""1"",
                ""debtorAccountIBAN"": ""1"",
                ""debtorAgentBIC"": ""1"",
                ""creditorName"": ""1"",
                ""creditorAddressLine"": """",
                ""creditorCountry"": """",
                ""creditorId"": """",
                ""creditorIdType"": """",
                ""creditorAgentBIC"": ""1"",
                ""creditorAccountIBAN"": ""1"",
                ""overrideTime"":true

            }";
        }

        private string GetValidRequestModelWithEmptyCreditor()
        {
            return @"
              {
                  ""messageIdentification"": ""1"",
                  ""creationDateTime"": ""1"",
                  ""originalMessageIdentification"": ""1"",
                  ""originalMessageNameIdentification"": ""1"",
                  ""statusIdentification"": ""1"",
                  ""originalInstructionIdentification"": ""1"",
                  ""originalEndToEndIdentification"": ""1"",
                  ""originalTransactionIdentification"": ""1"",
                  ""transactionStatus"": ""1"",
                  ""statusOriginator"": ""1"",
                  ""statusReasonCode"": ""1"",
                  ""statusReasonProprietary"": ""1"",
                  ""additionalInformation"": ""1"",
                  ""acceptanceDateTime"": ""1"",
                  ""interBankSettlementCcy"": ""1"",
                  ""interBankSettlementAmount"": 1,
                  ""interBankSettlementDate"": ""1"",
                  ""requestedExecutionDate"": ""1"",
                  ""serviceLevelCode"": ""1"",
                  ""purposeCode"": ""1"",
                  ""remittanceUnstructured"": ""1"",
                  ""debtorName"": ""1"",
                  ""debtorAddressLine"": ""1"",
                  ""debtorCountry"": ""1"",
                  ""debtorId"": ""1"",
                  ""debtorIdType"": ""1"",
                  ""debtorAccountIBAN"": ""1"",
                  ""debtorAgentBIC"": ""1"",
                  ""creditorName"": ""1"",                 
                  ""creditorAgentBIC"": ""1"",
                  ""creditorAccountIBAN"": ""1"",
                  ""overrideTime"":true
              }";
        }

        private string GetValidRequestWithEmptyCreditorAsXml()
        {
            return
                @"
                                <OrgnlTxRef>
                                    <IntrBkSttlmAmt Ccy=""1"">1</IntrBkSttlmAmt>
                                    <IntrBkSttlmDt>1</IntrBkSttlmDt>
                                    <ReqdExctnDt>1</ReqdExctnDt>
                                    <PmtTpInf>
                                        <SvcLvl>
                                            <Cd>1</Cd>
                                        </SvcLvl>
                                    </PmtTpInf>
                                    <Purp>
                                        <Cd>1</Cd>
                                    </Purp>
                                    
                                    <RmtInf>
                                        <Ustrd>1</Ustrd>
                                    </RmtInf>
                                    <Dbtr>
                                        <Nm>1</Nm>
                                        
                                        <PstlAdr>
                                            <AdrLine>1</AdrLine>
                                            <Ctry>1</Ctry>
                                        </PstlAdr>
                                        
                                        <Id>
                                             <PrvtId>
                                                  <OthrId>
                                                      <Id>1</Id>
                                                      <IdTp>1</IdTp>
                                                  </OthrId>
                                             </PrvtId>
                                        </Id>
                                    </Dbtr>
                                    <DbtrAcct>
                                        <Id>
                                            <IBAN>1</IBAN>
                                        </Id>
                                    </DbtrAcct>
                                    <DbtrAgt>
                                        <FinInstnId>
                                            <BICFI>1</BICFI>
                                        </FinInstnId>
                                    </DbtrAgt>
                                    <CdtrAgt>
                                        <FinInstnId>
                                            <BICFI>1</BICFI>
                                        </FinInstnId>
                                    </CdtrAgt>
                                    <Cdtr>
                                        <Nm>1</Nm>
                                        
                                        
                                    </Cdtr>
                                    <CdtrAcct>
                                        <Id>
                                            <IBAN>1</IBAN>
                                        </Id>
                                    </CdtrAcct>
                                </OrgnlTxRef>
                            </TxInfAndSts>
                        </FIToFIPmtStsRpt>
                    </Document>";
        }

        #endregion
    }
}
