using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pol.CBI.CbliPacs004
{
    public class FlowTest : MediatorInitializer<Mediator.Pol.CbiPacs004.Mediator>
    {
        public static IEnumerable<object[]> BadInputs;

        static FlowTest()
        {
            BadInputs = new List<object[]>()
            {              
                 new object[]{  @"{ ""messageIdentification"": """", ""creationDateTime"": ""1"", ""numberOfTransactions"": 1, ""totalReturnedInterBankSettlementCcy"": ""1"", ""totalReturnedInterBankSettlementAmount"": 1, ""interBankSettlementDate"": ""1"", ""settlementMethod"": ""1"", ""clearingSystem"": ""1"", ""groupHeaderInstructingAgentBIC"": ""1"", ""groupHeaderInstructedAgentBIC"": ""1"", ""returnIdentification"": ""1"", ""originalMessageIdentification"": ""1"", ""originalMessageNameIdentification"": ""1"", ""originalInstructionIdentification"": ""1"", ""originalEndToEndIdentification"": ""1"", ""originalTransactionIdentification"": ""1"", ""originalInterBankSettlementCcy"": ""1"", ""originalInterBankSettlementAmount"": 1, ""returnedInterBankSettlementCcy"": ""1"", ""returnedInterBankSettlementAmount"": 1, ""chargeBearer"": ""1"", ""transactionInfoInstructingAgentBIC"": ""1"", ""transactionInfoInstructedAgentBIC"": ""1"", ""returnReasonOriginatorBIC"": ""1"", ""returnReasonOriginatorCode"": ""1"", ""returnReasonOriginatorProprietary"": ""1"", ""originalInterBankSettlementDate"": ""1"", ""originalServiceLevelCode"": ""1"", ""originalLocalInstrumentProprietary"": ""1"", ""purposeCode"": ""1"", ""ultimateDebtorName"": ""1"", ""debtorName"": ""1"", ""debtorAddressLine"": ""1"", ""debtorCountry"": ""1"", ""debtorId"": ""1"", ""debtorIdType"": ""1"", ""debtorAccountIBAN"": ""1"", ""debtorAgentBIC"": ""1"", ""creditorAgentBIC"": ""1"", ""creditorName"": ""1"", ""creditorAddressLine"": ""1"", ""creditorCountry"": ""1"", ""creditorId"": ""1"", ""creditorIdType"": ""1"", ""creditorAccountIBAN"": ""1"", ""ultimateCreditorName"": ""1"", ""remittanceUnstructured"": ""1"" }" }, 
                 new object[]{  @"{ ""messageIdentification"": ""1"", ""creationDateTime"": """", ""numberOfTransactions"": 1, ""totalReturnedInterBankSettlementCcy"": ""1"", ""totalReturnedInterBankSettlementAmount"": 1, ""interBankSettlementDate"": ""1"", ""settlementMethod"": ""1"", ""clearingSystem"": ""1"", ""groupHeaderInstructingAgentBIC"": ""1"", ""groupHeaderInstructedAgentBIC"": ""1"", ""returnIdentification"": ""1"", ""originalMessageIdentification"": ""1"", ""originalMessageNameIdentification"": ""1"", ""originalInstructionIdentification"": ""1"", ""originalEndToEndIdentification"": ""1"", ""originalTransactionIdentification"": ""1"", ""originalInterBankSettlementCcy"": ""1"", ""originalInterBankSettlementAmount"": 1, ""returnedInterBankSettlementCcy"": ""1"", ""returnedInterBankSettlementAmount"": 1, ""chargeBearer"": ""1"", ""transactionInfoInstructingAgentBIC"": ""1"", ""transactionInfoInstructedAgentBIC"": ""1"", ""returnReasonOriginatorBIC"": ""1"", ""returnReasonOriginatorCode"": ""1"", ""returnReasonOriginatorProprietary"": ""1"", ""originalInterBankSettlementDate"": ""1"", ""originalServiceLevelCode"": ""1"", ""originalLocalInstrumentProprietary"": ""1"", ""purposeCode"": ""1"", ""ultimateDebtorName"": ""1"", ""debtorName"": ""1"", ""debtorAddressLine"": ""1"", ""debtorCountry"": ""1"", ""debtorId"": ""1"", ""debtorIdType"": ""1"", ""debtorAccountIBAN"": ""1"", ""debtorAgentBIC"": ""1"", ""creditorAgentBIC"": ""1"", ""creditorName"": ""1"", ""creditorAddressLine"": ""1"", ""creditorCountry"": ""1"", ""creditorId"": ""1"", ""creditorIdType"": ""1"", ""creditorAccountIBAN"": ""1"", ""ultimateCreditorName"": ""1"", ""remittanceUnstructured"": ""1"" }" }, 
                 new object[]{  @"{ ""messageIdentification"": ""1"", ""creationDateTime"": ""1"", ""totalReturnedInterBankSettlementCcy"": ""1"", ""totalReturnedInterBankSettlementAmount"": 1, ""interBankSettlementDate"": ""1"", ""settlementMethod"": ""1"", ""clearingSystem"": ""1"", ""groupHeaderInstructingAgentBIC"": ""1"", ""groupHeaderInstructedAgentBIC"": ""1"", ""returnIdentification"": ""1"", ""originalMessageIdentification"": ""1"", ""originalMessageNameIdentification"": ""1"", ""originalInstructionIdentification"": ""1"", ""originalEndToEndIdentification"": ""1"", ""originalTransactionIdentification"": ""1"", ""originalInterBankSettlementCcy"": ""1"", ""originalInterBankSettlementAmount"": 1, ""returnedInterBankSettlementCcy"": ""1"", ""returnedInterBankSettlementAmount"": 1, ""chargeBearer"": ""1"", ""transactionInfoInstructingAgentBIC"": ""1"", ""transactionInfoInstructedAgentBIC"": ""1"", ""returnReasonOriginatorBIC"": ""1"", ""returnReasonOriginatorCode"": ""1"", ""returnReasonOriginatorProprietary"": ""1"", ""originalInterBankSettlementDate"": ""1"", ""originalServiceLevelCode"": ""1"", ""originalLocalInstrumentProprietary"": ""1"", ""purposeCode"": ""1"", ""ultimateDebtorName"": ""1"", ""debtorName"": ""1"", ""debtorAddressLine"": ""1"", ""debtorCountry"": ""1"", ""debtorId"": ""1"", ""debtorIdType"": ""1"", ""debtorAccountIBAN"": ""1"", ""debtorAgentBIC"": ""1"", ""creditorAgentBIC"": ""1"", ""creditorName"": ""1"", ""creditorAddressLine"": ""1"", ""creditorCountry"": ""1"", ""creditorId"": ""1"", ""creditorIdType"": ""1"", ""creditorAccountIBAN"": ""1"", ""ultimateCreditorName"": ""1"", ""remittanceUnstructured"": ""1"" }" }, 
                 new object[]{  @"{ ""messageIdentification"": ""1"", ""creationDateTime"": ""1"", ""numberOfTransactions"": 1, ""totalReturnedInterBankSettlementCcy"": """", ""totalReturnedInterBankSettlementAmount"": 1, ""interBankSettlementDate"": ""1"", ""settlementMethod"": ""1"", ""clearingSystem"": ""1"", ""groupHeaderInstructingAgentBIC"": ""1"", ""groupHeaderInstructedAgentBIC"": ""1"", ""returnIdentification"": ""1"", ""originalMessageIdentification"": ""1"", ""originalMessageNameIdentification"": ""1"", ""originalInstructionIdentification"": ""1"", ""originalEndToEndIdentification"": ""1"", ""originalTransactionIdentification"": ""1"", ""originalInterBankSettlementCcy"": ""1"", ""originalInterBankSettlementAmount"": 1, ""returnedInterBankSettlementCcy"": ""1"", ""returnedInterBankSettlementAmount"": 1, ""chargeBearer"": ""1"", ""transactionInfoInstructingAgentBIC"": ""1"", ""transactionInfoInstructedAgentBIC"": ""1"", ""returnReasonOriginatorBIC"": ""1"", ""returnReasonOriginatorCode"": ""1"", ""returnReasonOriginatorProprietary"": ""1"", ""originalInterBankSettlementDate"": ""1"", ""originalServiceLevelCode"": ""1"", ""originalLocalInstrumentProprietary"": ""1"", ""purposeCode"": ""1"", ""ultimateDebtorName"": ""1"", ""debtorName"": ""1"", ""debtorAddressLine"": ""1"", ""debtorCountry"": ""1"", ""debtorId"": ""1"", ""debtorIdType"": ""1"", ""debtorAccountIBAN"": ""1"", ""debtorAgentBIC"": ""1"", ""creditorAgentBIC"": ""1"", ""creditorName"": ""1"", ""creditorAddressLine"": ""1"", ""creditorCountry"": ""1"", ""creditorId"": ""1"", ""creditorIdType"": ""1"", ""creditorAccountIBAN"": ""1"", ""ultimateCreditorName"": ""1"", ""remittanceUnstructured"": ""1"" }" }, 
                 new object[]{  @"{ ""messageIdentification"": ""1"", ""creationDateTime"": ""1"", ""numberOfTransactions"": 1, ""totalReturnedInterBankSettlementCcy"": ""1"", ""interBankSettlementDate"": ""1"", ""settlementMethod"": ""1"", ""clearingSystem"": ""1"", ""groupHeaderInstructingAgentBIC"": ""1"", ""groupHeaderInstructedAgentBIC"": ""1"", ""returnIdentification"": ""1"", ""originalMessageIdentification"": ""1"", ""originalMessageNameIdentification"": ""1"", ""originalInstructionIdentification"": ""1"", ""originalEndToEndIdentification"": ""1"", ""originalTransactionIdentification"": ""1"", ""originalInterBankSettlementCcy"": ""1"", ""originalInterBankSettlementAmount"": 1, ""returnedInterBankSettlementCcy"": ""1"", ""returnedInterBankSettlementAmount"": 1, ""chargeBearer"": ""1"", ""transactionInfoInstructingAgentBIC"": ""1"", ""transactionInfoInstructedAgentBIC"": ""1"", ""returnReasonOriginatorBIC"": ""1"", ""returnReasonOriginatorCode"": ""1"", ""returnReasonOriginatorProprietary"": ""1"", ""originalInterBankSettlementDate"": ""1"", ""originalServiceLevelCode"": ""1"", ""originalLocalInstrumentProprietary"": ""1"", ""purposeCode"": ""1"", ""ultimateDebtorName"": ""1"", ""debtorName"": ""1"", ""debtorAddressLine"": ""1"", ""debtorCountry"": ""1"", ""debtorId"": ""1"", ""debtorIdType"": ""1"", ""debtorAccountIBAN"": ""1"", ""debtorAgentBIC"": ""1"", ""creditorAgentBIC"": ""1"", ""creditorName"": ""1"", ""creditorAddressLine"": ""1"", ""creditorCountry"": ""1"", ""creditorId"": ""1"", ""creditorIdType"": ""1"", ""creditorAccountIBAN"": ""1"", ""ultimateCreditorName"": ""1"", ""remittanceUnstructured"": ""1"" }" }, 
                 new object[]{  @"{ ""messageIdentification"": ""1"", ""creationDateTime"": ""1"", ""numberOfTransactions"": 1, ""totalReturnedInterBankSettlementCcy"": ""1"", ""totalReturnedInterBankSettlementAmount"": 1, ""interBankSettlementDate"": """", ""settlementMethod"": ""1"", ""clearingSystem"": ""1"", ""groupHeaderInstructingAgentBIC"": ""1"", ""groupHeaderInstructedAgentBIC"": ""1"", ""returnIdentification"": ""1"", ""originalMessageIdentification"": ""1"", ""originalMessageNameIdentification"": ""1"", ""originalInstructionIdentification"": ""1"", ""originalEndToEndIdentification"": ""1"", ""originalTransactionIdentification"": ""1"", ""originalInterBankSettlementCcy"": ""1"", ""originalInterBankSettlementAmount"": 1, ""returnedInterBankSettlementCcy"": ""1"", ""returnedInterBankSettlementAmount"": 1, ""chargeBearer"": ""1"", ""transactionInfoInstructingAgentBIC"": ""1"", ""transactionInfoInstructedAgentBIC"": ""1"", ""returnReasonOriginatorBIC"": ""1"", ""returnReasonOriginatorCode"": ""1"", ""returnReasonOriginatorProprietary"": ""1"", ""originalInterBankSettlementDate"": ""1"", ""originalServiceLevelCode"": ""1"", ""originalLocalInstrumentProprietary"": ""1"", ""purposeCode"": ""1"", ""ultimateDebtorName"": ""1"", ""debtorName"": ""1"", ""debtorAddressLine"": ""1"", ""debtorCountry"": ""1"", ""debtorId"": ""1"", ""debtorIdType"": ""1"", ""debtorAccountIBAN"": ""1"", ""debtorAgentBIC"": ""1"", ""creditorAgentBIC"": ""1"", ""creditorName"": ""1"", ""creditorAddressLine"": ""1"", ""creditorCountry"": ""1"", ""creditorId"": ""1"", ""creditorIdType"": ""1"", ""creditorAccountIBAN"": ""1"", ""ultimateCreditorName"": ""1"", ""remittanceUnstructured"": ""1"" }" }, 
                 new object[]{  @"{ ""messageIdentification"": ""1"", ""creationDateTime"": ""1"", ""numberOfTransactions"": 1, ""totalReturnedInterBankSettlementCcy"": ""1"", ""totalReturnedInterBankSettlementAmount"": 1, ""interBankSettlementDate"": ""1"", ""settlementMethod"": """", ""clearingSystem"": ""1"", ""groupHeaderInstructingAgentBIC"": ""1"", ""groupHeaderInstructedAgentBIC"": ""1"", ""returnIdentification"": ""1"", ""originalMessageIdentification"": ""1"", ""originalMessageNameIdentification"": ""1"", ""originalInstructionIdentification"": ""1"", ""originalEndToEndIdentification"": ""1"", ""originalTransactionIdentification"": ""1"", ""originalInterBankSettlementCcy"": ""1"", ""originalInterBankSettlementAmount"": 1, ""returnedInterBankSettlementCcy"": ""1"", ""returnedInterBankSettlementAmount"": 1, ""chargeBearer"": ""1"", ""transactionInfoInstructingAgentBIC"": ""1"", ""transactionInfoInstructedAgentBIC"": ""1"", ""returnReasonOriginatorBIC"": ""1"", ""returnReasonOriginatorCode"": ""1"", ""returnReasonOriginatorProprietary"": ""1"", ""originalInterBankSettlementDate"": ""1"", ""originalServiceLevelCode"": ""1"", ""originalLocalInstrumentProprietary"": ""1"", ""purposeCode"": ""1"", ""ultimateDebtorName"": ""1"", ""debtorName"": ""1"", ""debtorAddressLine"": ""1"", ""debtorCountry"": ""1"", ""debtorId"": ""1"", ""debtorIdType"": ""1"", ""debtorAccountIBAN"": ""1"", ""debtorAgentBIC"": ""1"", ""creditorAgentBIC"": ""1"", ""creditorName"": ""1"", ""creditorAddressLine"": ""1"", ""creditorCountry"": ""1"", ""creditorId"": ""1"", ""creditorIdType"": ""1"", ""creditorAccountIBAN"": ""1"", ""ultimateCreditorName"": ""1"", ""remittanceUnstructured"": ""1"" }" }, 
                 new object[]{  @"{ ""messageIdentification"": ""1"", ""creationDateTime"": ""1"", ""numberOfTransactions"": 1, ""totalReturnedInterBankSettlementCcy"": ""1"", ""totalReturnedInterBankSettlementAmount"": 1, ""interBankSettlementDate"": ""1"", ""settlementMethod"": ""1"", ""clearingSystem"": ""1"", ""groupHeaderInstructingAgentBIC"": ""1"", ""groupHeaderInstructedAgentBIC"": ""1"", ""returnIdentification"": """", ""originalMessageIdentification"": ""1"", ""originalMessageNameIdentification"": ""1"", ""originalInstructionIdentification"": ""1"", ""originalEndToEndIdentification"": ""1"", ""originalTransactionIdentification"": ""1"", ""originalInterBankSettlementCcy"": ""1"", ""originalInterBankSettlementAmount"": 1, ""returnedInterBankSettlementCcy"": ""1"", ""returnedInterBankSettlementAmount"": 1, ""chargeBearer"": ""1"", ""transactionInfoInstructingAgentBIC"": ""1"", ""transactionInfoInstructedAgentBIC"": ""1"", ""returnReasonOriginatorBIC"": ""1"", ""returnReasonOriginatorCode"": ""1"", ""returnReasonOriginatorProprietary"": ""1"", ""originalInterBankSettlementDate"": ""1"", ""originalServiceLevelCode"": ""1"", ""originalLocalInstrumentProprietary"": ""1"", ""purposeCode"": ""1"", ""ultimateDebtorName"": ""1"", ""debtorName"": ""1"", ""debtorAddressLine"": ""1"", ""debtorCountry"": ""1"", ""debtorId"": ""1"", ""debtorIdType"": ""1"", ""debtorAccountIBAN"": ""1"", ""debtorAgentBIC"": ""1"", ""creditorAgentBIC"": ""1"", ""creditorName"": ""1"", ""creditorAddressLine"": ""1"", ""creditorCountry"": ""1"", ""creditorId"": ""1"", ""creditorIdType"": ""1"", ""creditorAccountIBAN"": ""1"", ""ultimateCreditorName"": ""1"", ""remittanceUnstructured"": ""1"" }" }, 
                 new object[]{  @"{ ""messageIdentification"": ""1"", ""creationDateTime"": ""1"", ""numberOfTransactions"": 1, ""totalReturnedInterBankSettlementCcy"": ""1"", ""totalReturnedInterBankSettlementAmount"": 1, ""interBankSettlementDate"": ""1"", ""settlementMethod"": ""1"", ""clearingSystem"": ""1"", ""groupHeaderInstructingAgentBIC"": ""1"", ""groupHeaderInstructedAgentBIC"": ""1"", ""returnIdentification"": ""1"", ""originalMessageIdentification"": """", ""originalMessageNameIdentification"": ""1"", ""originalInstructionIdentification"": ""1"", ""originalEndToEndIdentification"": ""1"", ""originalTransactionIdentification"": ""1"", ""originalInterBankSettlementCcy"": ""1"", ""originalInterBankSettlementAmount"": 1, ""returnedInterBankSettlementCcy"": ""1"", ""returnedInterBankSettlementAmount"": 1, ""chargeBearer"": ""1"", ""transactionInfoInstructingAgentBIC"": ""1"", ""transactionInfoInstructedAgentBIC"": ""1"", ""returnReasonOriginatorBIC"": ""1"", ""returnReasonOriginatorCode"": ""1"", ""returnReasonOriginatorProprietary"": ""1"", ""originalInterBankSettlementDate"": ""1"", ""originalServiceLevelCode"": ""1"", ""originalLocalInstrumentProprietary"": ""1"", ""purposeCode"": ""1"", ""ultimateDebtorName"": ""1"", ""debtorName"": ""1"", ""debtorAddressLine"": ""1"", ""debtorCountry"": ""1"", ""debtorId"": ""1"", ""debtorIdType"": ""1"", ""debtorAccountIBAN"": ""1"", ""debtorAgentBIC"": ""1"", ""creditorAgentBIC"": ""1"", ""creditorName"": ""1"", ""creditorAddressLine"": ""1"", ""creditorCountry"": ""1"", ""creditorId"": ""1"", ""creditorIdType"": ""1"", ""creditorAccountIBAN"": ""1"", ""ultimateCreditorName"": ""1"", ""remittanceUnstructured"": ""1"" }" }, 
                 new object[]{  @"{ ""messageIdentification"": ""1"", ""creationDateTime"": ""1"", ""numberOfTransactions"": 1, ""totalReturnedInterBankSettlementCcy"": ""1"", ""totalReturnedInterBankSettlementAmount"": 1, ""interBankSettlementDate"": ""1"", ""settlementMethod"": ""1"", ""clearingSystem"": ""1"", ""groupHeaderInstructingAgentBIC"": ""1"", ""groupHeaderInstructedAgentBIC"": ""1"", ""returnIdentification"": ""1"", ""originalMessageIdentification"": ""1"", ""originalMessageNameIdentification"": """", ""originalInstructionIdentification"": ""1"", ""originalEndToEndIdentification"": ""1"", ""originalTransactionIdentification"": ""1"", ""originalInterBankSettlementCcy"": ""1"", ""originalInterBankSettlementAmount"": 1, ""returnedInterBankSettlementCcy"": ""1"", ""returnedInterBankSettlementAmount"": 1, ""chargeBearer"": ""1"", ""transactionInfoInstructingAgentBIC"": ""1"", ""transactionInfoInstructedAgentBIC"": ""1"", ""returnReasonOriginatorBIC"": ""1"", ""returnReasonOriginatorCode"": ""1"", ""returnReasonOriginatorProprietary"": ""1"", ""originalInterBankSettlementDate"": ""1"", ""originalServiceLevelCode"": ""1"", ""originalLocalInstrumentProprietary"": ""1"", ""purposeCode"": ""1"", ""ultimateDebtorName"": ""1"", ""debtorName"": ""1"", ""debtorAddressLine"": ""1"", ""debtorCountry"": ""1"", ""debtorId"": ""1"", ""debtorIdType"": ""1"", ""debtorAccountIBAN"": ""1"", ""debtorAgentBIC"": ""1"", ""creditorAgentBIC"": ""1"", ""creditorName"": ""1"", ""creditorAddressLine"": ""1"", ""creditorCountry"": ""1"", ""creditorId"": ""1"", ""creditorIdType"": ""1"", ""creditorAccountIBAN"": ""1"", ""ultimateCreditorName"": ""1"", ""remittanceUnstructured"": ""1"" }" }, 
                 new object[]{  @"{ ""messageIdentification"": ""1"", ""creationDateTime"": ""1"", ""numberOfTransactions"": 1, ""totalReturnedInterBankSettlementCcy"": ""1"", ""totalReturnedInterBankSettlementAmount"": 1, ""interBankSettlementDate"": ""1"", ""settlementMethod"": ""1"", ""clearingSystem"": ""1"", ""groupHeaderInstructingAgentBIC"": ""1"", ""groupHeaderInstructedAgentBIC"": ""1"", ""returnIdentification"": ""1"", ""originalMessageIdentification"": ""1"", ""originalMessageNameIdentification"": ""1"", ""originalInstructionIdentification"": ""1"", ""originalEndToEndIdentification"": """", ""originalTransactionIdentification"": ""1"", ""originalInterBankSettlementCcy"": ""1"", ""originalInterBankSettlementAmount"": 1, ""returnedInterBankSettlementCcy"": ""1"", ""returnedInterBankSettlementAmount"": 1, ""chargeBearer"": ""1"", ""transactionInfoInstructingAgentBIC"": ""1"", ""transactionInfoInstructedAgentBIC"": ""1"", ""returnReasonOriginatorBIC"": ""1"", ""returnReasonOriginatorCode"": ""1"", ""returnReasonOriginatorProprietary"": ""1"", ""originalInterBankSettlementDate"": ""1"", ""originalServiceLevelCode"": ""1"", ""originalLocalInstrumentProprietary"": ""1"", ""purposeCode"": ""1"", ""ultimateDebtorName"": ""1"", ""debtorName"": ""1"", ""debtorAddressLine"": ""1"", ""debtorCountry"": ""1"", ""debtorId"": ""1"", ""debtorIdType"": ""1"", ""debtorAccountIBAN"": ""1"", ""debtorAgentBIC"": ""1"", ""creditorAgentBIC"": ""1"", ""creditorName"": ""1"", ""creditorAddressLine"": ""1"", ""creditorCountry"": ""1"", ""creditorId"": ""1"", ""creditorIdType"": ""1"", ""creditorAccountIBAN"": ""1"", ""ultimateCreditorName"": ""1"", ""remittanceUnstructured"": ""1"" }" }, 
            };
        }

        [Fact]
        public async Task Mediator_validData_success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(
                @"{
                    ""messageIdentification"": ""1"",
                    ""creationDateTime"": ""1"",
                    ""numberOfTransactions"": 1,
                    ""totalReturnedInterBankSettlementCcy"": ""1"",
                    ""totalReturnedInterBankSettlementAmount"": 1,
                    ""interBankSettlementDate"": ""1"",
                    ""settlementMethod"": ""1"",
                    ""clearingSystem"": ""1"",
                    ""groupHeaderInstructingAgentBIC"": ""1"",
                    ""groupHeaderInstructedAgentBIC"": ""1"",
                    ""returnIdentification"": ""1"",
                    ""originalMessageIdentification"": ""1"",
                    ""originalMessageNameIdentification"": ""1"",
                    ""originalInstructionIdentification"": ""1"",
                    ""originalEndToEndIdentification"": ""1"",
                    ""originalTransactionIdentification"": ""1"",
                    ""originalInterBankSettlementCcy"": ""1"",
                    ""originalInterBankSettlementAmount"": 1,
                    ""returnedInterBankSettlementCcy"": ""1"",
                    ""returnedInterBankSettlementAmount"": 1,
                    ""chargeBearer"": ""1"",
                    ""transactionInfoInstructingAgentBIC"": ""1"",
                    ""transactionInfoInstructedAgentBIC"": ""1"",
                    ""returnReasonOriginatorBIC"": ""1"",
                    ""returnReasonOriginatorCode"": ""1"",
                    ""returnReasonOriginatorProprietary"": ""1"",
                    ""originalInterBankSettlementDate"": ""1"",
                    ""originalServiceLevelCode"": ""1"",
                    ""originalLocalInstrumentProprietary"": ""1"",
                    ""purposeCode"": ""1"",
                    ""ultimateDebtorName"": ""1"",
                    ""debtorName"": ""1"",
                    ""debtorAddressLine"": ""1"",
                    ""debtorCountry"": ""1"",
                    ""debtorId"": ""1"",
                    ""debtorIdType"": ""1"",
                    ""debtorAccountIBAN"": ""1"",
                    ""debtorAgentBIC"": ""1"",
                    ""creditorAgentBIC"": ""1"",
                    ""creditorName"": ""1"",
                    ""creditorAddressLine"": """",
                    ""creditorCountry"": """",
                    ""creditorId"": """",
                    ""creditorIdType"": """",
                    ""creditorAccountIBAN"": ""1"",
                    ""ultimateCreditorName"": ""1"",
                    ""remittanceUnstructured"": ""1""
                }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var extraValue = DispatcherMessage.GetExtraValue<string>("PaymentXmlRequest");

            Assert.Contains(@"<?xml version=""1.0"" encoding=""UTF-8""?>
                      <Document>
                        <pacs.004.001.01>
                          <GrpHdr>
                              <MsgId>1</MsgId>
                              <CreDtTm>1</CreDtTm>
                              <NbOfTxs>1</NbOfTxs>
                              <TtlRtrdIntrBkSttlmAmt Ccy=""1"">1</TtlRtrdIntrBkSttlmAmt>
                              <IntrBkSttlmDt>1</IntrBkSttlmDt>
                              <SttlmInf>
                                  <SttlmMtd>1</SttlmMtd>
                                  
                                  <ClrSys>
                                      <Prtry>1</Prtry>
                                  </ClrSys>
                              </SttlmInf>
                          </GrpHdr>
                          <TxInf>
                              <RtrId>1</RtrId>
                              <OrgnlGrpInf>
                                  <OrgnlMsgId>1</OrgnlMsgId>
                                  <OrgnlMsgNmId>1</OrgnlMsgNmId>
                              </OrgnlGrpInf>
                              <OrgnlInstrId>1</OrgnlInstrId>
                              <OrgnlEndToEndId>1</OrgnlEndToEndId>
                              <OrgnlTxId>1</OrgnlTxId>
                              <OrgnlIntrBkSttlmAmt Ccy=""1"">1</OrgnlIntrBkSttlmAmt>
                              <RtrdIntrBkSttlmAmt Ccy=""1"">1</RtrdIntrBkSttlmAmt>
                              <ChrgBr>1</ChrgBr>
                          <RtrRsnInf>
                              <RtrOrgtr>
                                  <Id>
                                  <OrgId>
                                      <BIC>1</BIC>
                                  </OrgId>
                                  </Id>
                              </RtrOrgtr>
                              
                              <RtrRsn>
                                  <Prtry>1</Prtry>
                                  <Cd>1</Cd>
                              </RtrRsn>
                          </RtrRsnInf>
                          <OrgnlTxRef>
                            <IntrBkSttlmDt>1</IntrBkSttlmDt>
                            <PmtTpInf>
                                <SvcLvl>
                                    <Cd>1</Cd>
                                </SvcLvl>
                                <LclInstrm>
                                    <Prtry>1</Prtry>
                                </LclInstrm>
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
                                  <BIC>1</BIC>
                                </FinInstnId>
                            </DbtrAgt>
                            <CdtrAgt>
                                <FinInstnId>
                                  <BIC>1</BIC>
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
                          </TxInf>
                        </pacs.004.001.01>
                      </Document>", extraValue);

        }

        [Theory]
        [MemberData(nameof(BadInputs))]
        public async Task ValidationError_throw_Exception(string inputModel)
        {

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputModel);

            await Assert.ThrowsAnyAsync<MediatorException>(async () =>
               {
                   await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
               });
        }
    }
}
