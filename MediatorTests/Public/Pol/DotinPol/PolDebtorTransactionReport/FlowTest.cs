using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pol.DotinPol.PolDebtorTransactionReport
{
    public class FlowTest : MediatorInitializer<Mediator.Pol.PolDebtorTransactionReport.Mediator>
    {
        private static string GenerateStringDataModel(string referenceNumber, string transactionIdentification
                                                    , string customerNumber, string depositNumber
                                                    , string iBAN, string dateFrom, string dateTo)
        {
            return $@"{{
                        ""ReferenceNumber"":""{referenceNumber}"",
                        ""TransactionIdentification"":""{transactionIdentification}"",
                        ""CustomerNumber"":""{customerNumber}"",
                        ""DepositNumber"":""{depositNumber}"",
                        ""IBAN"":""{iBAN}"",
                        ""DateFrom"":""{dateFrom}"",
                        ""DateTo"":""{dateTo}"",
                      }}";
        }

        private static string GenerateDataModel(string referenceNumber, string transactionIdentification, string customerNumber
                                                    , string depositNumber, string iBAN, string destIBAN, string dateFrom
                                                    , string dateTo, double? amountFrom, double? amountTo
                                                    , int? numberOfTransactions, int? terminalType)
        {
            return $@"{{
                        ""ReferenceNumber"":""{referenceNumber}"",
                        ""TransactionIdentification"":""{transactionIdentification}"",
                        ""CustomerNumber"":""{customerNumber}"",
                        ""DepositNumber"":""{depositNumber}"",
                        ""IBAN"":""{iBAN}"",
                        ""DestIBAN"":""{destIBAN}"",
                        ""DateFrom"":""{dateFrom}"",
                        ""DateTo"":""{dateTo}"",
                        ""AmountFrom"":{amountFrom},
                        ""AmountTo"":{amountTo},
                        ""NumberOfTransactions"":{numberOfTransactions},
                        ""TerminalType"":{terminalType},
                      }}";
        }

        public static IEnumerable<object[]> TestData;

        static FlowTest()
        {
            TestData = new List<object[]>
            {
                //DataForValidRequest
                //new object[]{GenerateDataModel("", "SEPB14000409230722000000046", "10741", "","", "", "1400/05/28-08:20:14.000", "1400/05/31-08:20:14.000", 1,1,5,1) },

                //DateFrom
                new object[]{ GenerateStringDataModel("", "", "", "", "", "1400/05/22-22:20:14", "") },
                new object[]{ GenerateStringDataModel("", "", "", "", "", "1400/05/28-22:20:14.000", "1400/05/28-08:20:14.000") },
                new object[]{ GenerateStringDataModel("", "", "", "", "", "1400/05/31-22:20:14.000", "1400/05/27-08:20:14.000") },

                //DateTo
                new object[]{ GenerateStringDataModel("", "", "", "", "", "", "1400/05/22-22:20:14") },
                new object[]{ GenerateStringDataModel("", "", "", "", "", "1400/05/22-22:20:14", "1400/05/22-22:20:14") },

                //AmountFrom
                new object[]{GenerateDataModel("", "", "", "", "", "", "", "", -2, 1, 1, 1) },
                new object[]{GenerateDataModel("", "SEPB14000409230722000000046", "", "", "", "", "", "", 3, 1, 1, 1) },

                //AmountTo
                new object[]{GenerateDataModel("", "", "", "", "", "", "", "", 1, -2, 1, 1) },
                new object[]{GenerateDataModel("", "SEPB14000409230722000000046", "","","", "", "", "", 1, 1, 1, 1) },

                //NumberOfTransactions
                new object[]{GenerateDataModel("", "", "", "", "", "", "", "", 1, 1, 0, 1) },
                new object[]{GenerateDataModel("", "", "", "", "", "", "", "", 1, 1, 26, 1) },

            };
        }

        [Theory]
        [MemberData(nameof(TestData))]
        public async Task Mediator_InvalidRequest_ESBThrowException(string testData)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ValidData_CMSSuccessResponse()
        {
            var testData = GenerateStringDataModel("", "SEPB14000409230722000000049", "", "", "", "", "");
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);

            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse =
                                        $@"<com.fanap.pol.valueobjects.service.response.transaction.PolDebtorTransactionReportResponseVO>
                                          <rsCode>Success</rsCode>
                                          <inputData>General</inputData>
                                          <message>عمليات با موفقيت انجام شد</message>
                                          <coreRSCode></coreRSCode>
                                          <transactions>
                                            <com.fanap.pol.valueobjects.service.response.transaction.PolDebtorTransactionReportServiceVO>
                                              <customerNumber>10741</customerNumber>
                                              <depositNumber>1.10.2020.15</depositNumber>
                                              <iBAN>IR870570000101000002020015</iBAN>
                                              <destIBAN>IR760190000000100012741009</destIBAN>
                                              <debtorName>مژگان هاشمی</debtorName>
                                              <creditorName>صفدر قلی</creditorName>
                                              <originalAmount>1.0</originalAmount>
                                              <amount>1.0</amount>
                                              <originalFeeAmount>0.0</originalFeeAmount>
                                              <feeAmount>0.0</feeAmount>
                                              <date>1400/04/09</date>
                                              <time>23:07:22</time>
                                              <state>0</state>
                                              <terminalType>1</terminalType>
                                              <referenceNumber>14000409153000000046</referenceNumber>
                                              <transactionIdentification>SEPB14000409230722000000046</transactionIdentification>
                                              <transactionType>1</transactionType>
                                              <description>1</description>
                                            </com.fanap.pol.valueobjects.service.response.transaction.PolDebtorTransactionReportServiceVO>
                                          </transactions>
                                        </com.fanap.pol.valueobjects.service.response.transaction.PolDebtorTransactionReportResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:1", response);
            Assert.Contains(@"IsSuccess:true", response);
        }

        [Fact]
        public async Task Mediator_ValidData_CMSSuccessResponseWithEmptyTransaction()
        {
            var testData = GenerateStringDataModel("", "SEPB14000409230722000000049", "", "", "", "", "");
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse =
                                       $@"<com.fanap.pol.valueobjects.service.response.transaction.PolDebtorTransactionReportResponseVO>
                                          <rsCode>Success</rsCode>
                                          <inputData>General</inputData>
                                          <message>عمليات با موفقيت انجام شد</message>
                                          <coreRSCode></coreRSCode>
                                          <transactions/>
                                        </com.fanap.pol.valueobjects.service.response.transaction.PolDebtorTransactionReportResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:1122", response);
            Assert.Contains(@"IsSuccess:true", response);
        }

        [Fact]
        public async Task Mediator_CMSFailedResponse_RsCode1117()
        {
            var testData = GenerateStringDataModel("", "", "10741", "", "", "1400/04/12-18:37:01", "1400/04/30-18:37:01");
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.EndPointModel = new ServiceBus.ApiGateway.Core.Business.Models.EndPointModel();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"
                                            <com.fanap.pol.valueobjects.service.response.transaction.PolDebtorTransactionReportResponseVO>
                                              <rsCode>InvalidInputData</rsCode>
                                              <inputData>Date</inputData>
                                              <message>حداکثر بازه تاریخ مجاز برابر است با 7</message>
                                              <coreRSCode></coreRSCode>
                                            </com.fanap.pol.valueobjects.service.response.transaction.PolDebtorTransactionReportResponseVO>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace("\"", "");

            Assert.Contains(@"RsCode:0", response);
            Assert.Contains(@"IsSuccess:false", response);
        }
    }
}
