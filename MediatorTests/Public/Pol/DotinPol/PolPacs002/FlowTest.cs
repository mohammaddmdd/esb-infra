using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pol.DotinPol.PolPacs002
{
    public class FlowTest : MediatorInitializer<Mediator.Pol.PolPacs002.Mediator>
    {
        public static IEnumerable<object[]> TestData;

        static FlowTest()
        {
            TestData = new List<object[]>
            {
                //new object[]{GenerateDataModel("MessageIdentification", "CreationDateTime", "originalMessageIdentification", "originalMessageNameIdentification", "statusIdentification", "", "originalEndToEndIdentification", "originalTransactionIdentification", "transactionStatus", "", "", "", "", "acceptanceDateTime", "interBankSettlementCcy", "interBankSettlementAmount", "interBankSettlementDate", "requestedExecutionDate", "serviceLevelCode", "purposeCode", "", "debtorName", "", "", "", "", "debtorAccountIBAN", "debtorAgentBIC", "creditorAgentBIC", "creditorName", "", "", "", "", "creditorAccountIBAN") },

                //OriginalGroupInformationAndStatus -- OriginalMessageIdentification
                //new object[]{GenerateDataModel("MessageIdentification", "CreationDateTime", "", "originalMessageNameIdentification", "statusIdentification", "", "originalEndToEndIdentification", "originalTransactionIdentification", "transactionStatus", "", "", "", "", "acceptanceDateTime", "interBankSettlementCcy", "interBankSettlementAmount", "interBankSettlementDate", "requestedExecutionDate", "serviceLevelCode", "purposeCode", "", "debtorName", "", "", "", "", "debtorAccountIBAN", "debtorAgentBIC", "creditorAgentBIC", "creditorName", "", "", "", "", "creditorAccountIBAN") },

                //OriginalGroupInformationAndStatus -- originalMessageNameIdentification
                new object[]{GenerateDataModel("MessageIdentification", "CreationDateTime", "originalMessageIdentification", "", "statusIdentification", "", "originalEndToEndIdentification", "originalTransactionIdentification", "transactionStatus", "", "", "", "", "acceptanceDateTime", "interBankSettlementCcy", "interBankSettlementAmount", "interBankSettlementDate", "requestedExecutionDate", "serviceLevelCode", "purposeCode", "", "debtorName", "", "", "", "", "debtorAccountIBAN", "debtorAgentBIC", "creditorAgentBIC", "creditorName", "", "", "", "", "creditorAccountIBAN") },

                //TransactionInformationAndStatus -- OriginalTransactionIdentification
                new object[]{GenerateDataModel("MessageIdentification", "CreationDateTime", "originalMessageIdentification", "originalMessageNameIdentification", "statusIdentification", "", "originalEndToEndIdentification", "", "transactionStatus", "", "", "", "", "acceptanceDateTime", "interBankSettlementCcy", "interBankSettlementAmount", "interBankSettlementDate", "requestedExecutionDate", "serviceLevelCode", "purposeCode", "", "debtorName", "", "", "", "", "debtorAccountIBAN", "debtorAgentBIC", "creditorAgentBIC", "creditorName", "", "", "", "", "creditorAccountIBAN") },

                //TransactionInformationAndStatus -- TransactionStatus
                new object[]{GenerateDataModel("MessageIdentification", "CreationDateTime", "originalMessageIdentification", "originalMessageNameIdentification", "statusIdentification", "", "originalEndToEndIdentification", "originalTransactionIdentification", "", "", "", "", "", "acceptanceDateTime", "interBankSettlementCcy", "interBankSettlementAmount", "interBankSettlementDate", "requestedExecutionDate", "serviceLevelCode", "purposeCode", "", "debtorName", "", "", "", "", "debtorAccountIBAN", "debtorAgentBIC", "creditorAgentBIC", "creditorName", "", "", "", "", "creditorAccountIBAN") },
            };
        }

        private static string GenerateDataModel(params string[] parameters)
        {
            return $@"<Document>
                        <FIToFIPmtStsRpt>
                            <GrpHdr>
                                <MsgId>{parameters[0]}</MsgId>
                                <CreDtTm>{parameters[1]}</CreDtTm>
                            </GrpHdr>
                            <OrgnlGrpInfAndSts>
                                <OrgnlMsgId>{parameters[2]}</OrgnlMsgId>
                                <OrgnlMsgNmId>{parameters[3]}</OrgnlMsgNmId>
                            </OrgnlGrpInfAndSts>
                            <TxInfAndSts>
                                <StsId>{parameters[4]}</StsId>
                                <OrgnlInstrId>{parameters[5]}</OrgnlInstrId>
                                <OrgnlEndToEndId>{parameters[6]}</OrgnlEndToEndId>
                                <OrgnlTxId>{parameters[7]}</OrgnlTxId>
                                <TxSts>{parameters[8]}</TxSts>
                                <StsRsnInf>
                                    <Orgtr>
                                        <Id>
                                            <OrgId>
                                                <AnyBIC>{parameters[9]}</AnyBIC>
                                            </OrgId>
                                        </Id>
                                    </Orgtr>
                                    <Rsn>
                                        <Cd>{parameters[10]}</Cd>
                                        <Prtry>{parameters[11]}</Prtry>
                                    </Rsn>
                                    <AddtlInf>{parameters[12]}</AddtlInf>
                                </StsRsnInf>
                                <AccptncDtTm>{parameters[13]}</AccptncDtTm>
                                <OrgnlTxRef>
                                    <IntrBkSttlmAmt Ccy=""{parameters[14]}"">{parameters[15]}</IntrBkSttlmAmt>
                                    <IntrBkSttlmDt>{parameters[16]}</IntrBkSttlmDt>
                                    <ReqdExctnDt>{parameters[17]}</ReqdExctnDt>
                                    <PmtTpInf>
                                        <SvcLvl>
                                            <Cd>{parameters[18]}</Cd>
                                        </SvcLvl>
                                    </PmtTpInf>
                                    <Purp>
                                        <Cd>{parameters[19]}</Cd>
                                    </Purp>
                                    <RmtInf>
                                        <Ustrd>{parameters[20]}</Ustrd>
                                    </RmtInf>
                                    <Dbtr>
                                        <Nm>{parameters[21]}</Nm>
                                        <PstlAdr>
                                            <AdrLine>{parameters[22]}</AdrLine>
                                            <Ctry>{parameters[23]}</Ctry>
                                        </PstlAdr>
                                        <Id>
                                            <PrvtId>
                                                <OthrId>
                                                    <Id>{parameters[24]}</Id>
                                                    <IdTp>{parameters[25]}</IdTp>
                                                </OthrId>
                                            </PrvtId>
                                        </Id>
                                    </Dbtr>
                                    <DbtrAcct>
                                        <Id>
                                            <IBAN>{parameters[26]}</IBAN>
                                        </Id>
                                    </DbtrAcct>
                                    <DbtrAgt>
                                        <FinInstnId>
                                            <BICFI>{parameters[27]}</BICFI>
                                        </FinInstnId>
                                    </DbtrAgt>
                                    <CdtrAgt>
                                        <FinInstnId>
                                            <BICFI>{parameters[28]}</BICFI>
                                        </FinInstnId>
                                    </CdtrAgt>
                                    <Cdtr>
                                        <Nm>{parameters[29]}</Nm>
                                        <PstlAdr>
                                            <AdrLine>{parameters[30]}</AdrLine>
                                            <Ctry>{parameters[31]}</Ctry>
                                        </PstlAdr>
                                        <Id>
                                            <PrvtId>
                                                <OthrId>
                                                    <Id>{parameters[32]}</Id>
                                                    <IdTp>{parameters[33]}</IdTp>
                                                </OthrId>
                                            </PrvtId>
                                        </Id>
                                    </Cdtr>
                                    <CdtrAcct>
                                        <Id>
                                            <IBAN>{parameters[34]}</IBAN>
                                        </Id>
                                    </CdtrAcct>
                                </OrgnlTxRef>
                            </TxInfAndSts>
                        </FIToFIPmtStsRpt>
                    </Document>";
        }

        public void PrereqiuisitProvider(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();
            var random = new Random();
            dispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                { "x-tx-id", new string[] { random.Next().ToString() } },
                { "x-message-type", new string[] { random.Next().ToString() } },
                { "x-creditor-bic", new string[] { random.Next().ToString() } },
                { "x-debtor-bic", new string[] { random.Next().ToString() } },
                { "x-ip-date-time-gregorian", new string[] { "2021-04-14T13:56:90" } },
                { "x-ip-date-time-solar", new string[] { "1400-01-25T13:56:30" } }
            };
        }

        [Theory]
        [MemberData(nameof(TestData))]
        public async Task Mediator_InvalidData(string data)
        {
            PrereqiuisitProvider(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(data);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"StatusCode:400", response);

        }

        [Fact]
        public async Task Mediator_Success()
        {
            PrereqiuisitProvider(DispatcherMessage);
            var testData = GenerateDataModel(new string[] {"MessageIdentification","CreationDateTime","originalMessageIdentification","originalMessageNameIdentification","statusIdentification","","originalEndToEndIdentification","originalTransactionIdentification","transactionStatus","","","","","acceptanceDateTime","interBankSettlementCcy","interBankSettlementAmount","interBankSettlementDate","requestedExecutionDate","serviceLevelCode","purposeCode","","debtorName","","","","","debtorAccountIBAN","debtorAgentBIC","creditorAgentBIC","creditorName","","","","","creditorAccountIBAN"});
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"
                                                    <com.fanap.cms.service.valueobjects.ResponseVO>
                                                      <rsCode>Success</rsCode>
                                                      <inputData>General</inputData>
                                                      <message>عمليات با موفقيت انجام شد</message>
                                                      <coreRSCode></coreRSCode>
                                                    </com.fanap.cms.service.valueobjects.ResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"StatusCode:200", response);
        }
    }
}
