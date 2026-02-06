using Mediator.Ex.Ipg.Charge.TopUpPayment;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace MediatorTests.Public.Ipg.ChargeTopupPayment
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.Ipg.Charge.TopUpPayment.Mediator>
    {
        public static IEnumerable<object[]> TestData;

        static FlowTest()
        {
            TestData = new List<object[]>
            {

                //CardNumber
                new object[] { new RequestModel() {
                    CardNumber = "",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                new object[] { new RequestModel() {
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                 new object[] { new RequestModel() {
                    CardNumber = "5022291012341234000000",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },
                //Pin2
                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "12",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "1234560000000000000000000000000",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },
                //Cvv2
                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "123456",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },
                //ExpireMonth
                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "120",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "1",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },
                //ExpireYear
                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "0",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "020",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },
                //TransactionId
                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    TransactionId = "",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },
                //Terminal
                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },

                 new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "EESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937
                }.ToJson() },
                 //TransactionDate
                  new object[] { new RequestModel() {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    ProductCode = "13",
                    CardAmount = 10000,
                    Mobile = "09123453609",
                    ChargeCompany = 9937,
                    TransactionDate = "2021/07/25 15:70:30"
                }.ToJson() },

            };
        }

        [Theory]
        [MemberData(nameof(TestData))]
        public async Task Mediator_InvalidData(string testData)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ValidData_Success()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                ""CardNumber"":""5022291012341234"",
                                                ""Pin2"":""123456"",
                                                ""Cvv2"":""123"",
                                                ""ExpireMonth"":""12"",
                                                ""ExpireYear"":""02"",
                                                ""Email"": """",
                                                ""ClientIP"": """",
                                                ""TransactionDate"": """",
                                                ""TransactionId"": ""C5163-E7161a5634de94dc7b8ce9c0215191baf-2583"",
                                                ""DestCommandID"": 0,
                                                ""Terminal"": ""ESB"",
                                                ""MerchantCode"": ""3"",
                                                ""TerminalCode"": ""115"",
                                                ""ProductCode"": ""13"",
                                                ""CardAmount"": 10000,
                                                ""Mobile"": ""09123453609"",
                                                ""AppName"": """",
                                                ""chargeCompany"": ""9937"",
                                                ""verifyIndex"": """"
                                            }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<?xml version=""1.0"" encoding=""utf-8""?>
                                            <soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
                                                <soap:Body>
                                                    <ChargeTopupPaymentResponse xmlns=""http://gateway.fanap.co.ir/"">
                                                        <ChargeTopupPaymentResult>
                                                            <IsSuccess>true</IsSuccess>
                                                            <ResultData xsi:type=""xsd:string"">147852369357951</ResultData>
                                                            <Message>عملیات با موفقیت انجام شد#عمليات با موفقيت انجام شد</Message>
                                                            <SeqNumber>4291</SeqNumber>
                                                            <RefrenceNumber>147852369357951</RefrenceNumber>
                                                            <TransDate>2021/07/12 10:18:00</TransDate>
                                                            <Result>Success</Result>
                                                        </ChargeTopupPaymentResult>
                                                    </ChargeTopupPaymentResponse>
                                                </soap:Body>
                                            </soap:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidData_Unsuccess()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                ""CardNumber"":""5022291012341234"",
                                                ""Pin2"":""123456"",
                                                ""Cvv2"":""123"",
                                                ""ExpireMonth"":""12"",
                                                ""ExpireYear"":""02"",
                                                ""Email"": """",
                                                ""ClientIP"": """",
                                                ""TransactionDate"": """",
                                                ""TransactionId"": ""C5163-E7161a5634de94dc7b8ce9c0215191baf-2583"",
                                                ""DestCommandID"": 0,
                                                ""Terminal"": ""ESB"",
                                                ""MerchantCode"": ""3"",
                                                ""TerminalCode"": ""115"",
                                                ""ProductCode"": ""13"",
                                                ""CardAmount"": 10000,
                                                ""Mobile"": ""09123453609"",
                                                ""AppName"": """",
                                                ""chargeCompany"": ""9937"",
                                                ""verifyIndex"": """"
                                            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<?xml version=""1.0"" encoding=""utf-8""?>
                                                   <soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
                                                       <soap:Body>
                                                           <ChargeTopupPaymentResponse xmlns=""http://gateway.fanap.co.ir/"">
                                                               <ChargeTopupPaymentResult>
                                                                   <IsSuccess>false</IsSuccess>
                                                                   <Message>مبلغ ورودي صحيح نيست</Message>
                                                                   <SeqNumber>4287</SeqNumber>
                                                                   <RefrenceNumber>1217065</RefrenceNumber>
                                                                   <TransDate>2021/07/12 09:51:12</TransDate>
                                                                   <Result>IncorrectAmount</Result>
                                                               </ChargeTopupPaymentResult>
                                                           </ChargeTopupPaymentResponse>
                                                       </soap:Body>
                                                   </soap:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("Message : مبلغ ورودي صحيح نيست", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));




        }
    }
}
