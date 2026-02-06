using Mediator.Ipg.BillPayment.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Ipg.BillPayment
{
    public class FlowTest : MediatorInitializer<Mediator.Ipg.BillPayment.Mediator>
    {
        public static IEnumerable<object[]> TestData;
        static FlowTest()
        {
            TestData = new List<object[]>
            {
                //CardNumber
                new object[] { new BillPaymentRequest {
                    CardNumber = "",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },

                new object[] { new BillPaymentRequest {
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },

                new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234000000",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },

                //Pin2
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "12",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },

                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },

                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "12345678900000000",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    //CVV2
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "1222222",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    //ExpireMonth
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "122",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "2",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    //ExpireYear
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "1",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "111",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    //BillIdentificationArg
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    //PaymentIdentificationArg
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    //TransactionId
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    //DestCommandID
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    //Terminal
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    DestCommandID= 123456789,
                    Terminal = "",
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    DestCommandID= 123456789,
                    MerchantCode = 3,
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    //MerchantCode
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    TerminalCode = 115
                    //TransactionDate="14000416"
                }.ToJson() },
                    //TerminalCode
                    new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "12",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3
                    //TransactionDate="14000416"
                }.ToJson() },
                    //TransactionDate
                new object[] { new BillPaymentRequest {
                    CardNumber = "5022291012341234",
                    Pin2 = "123456",
                    Cvv2 = "123",
                    ExpireMonth = "12",
                    ExpireYear = "02",
                    BillIdentificationArg="1234",
                    PaymentIdentificationArg="12345679",
                    TransactionId = "C5163-E7161a5634de94dc7b8ce9c0215191baf-2583",
                    DestCommandID= 123456789,
                    Terminal = "ESB",
                    MerchantCode = 3,
                    TerminalCode = 115,
                    //TransactionDate = "2021/07/25 15:70:30"
                    TransactionDate="14000416"
                }.ToJson() },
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
        public async Task Mediator_ValidData_ESBSuccessResponse()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                ""CardNumber"":""5022291012341234"",
                                                ""Pin2"":""123456"",
                                                ""Cvv2"":""123"",
                                                ""ExpireMonth"":""12"",
                                                ""ExpireYear"":""02"",
                                                ""Email"": """",
                                                ""ClientIP"": """",
                                                ""BillIdentificationArg"": ""123"",
                                                ""PaymentIdentificationArg"": ""123456789"",
                                                ""TransactionId"": ""C5163-E7161a5634de94dc7b8ce9c0215191baf-2583"",
                                                ""DestCommandID"": 0,
                                                ""Terminal"": ""ESB"",
                                                ""MerchantCode"": 3,
                                                ""TerminalCode"": 115,
                                                ""Mobile"": """",
                                                ""TransactionDate"": """"
                                            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.True(DispatcherMessage.SecondaryBodyBytes.Any());
        }

        [Fact]
        public async Task Mediator_ValidData_IPGSuccessResponse()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                ""CardNumber"":""5022291012341234"",
                                                ""Pin2"":""123456"",
                                                ""Cvv2"":""123"",
                                                ""ExpireMonth"":""12"",
                                                ""ExpireYear"":""02"",
                                                ""Email"": """",
                                                ""ClientIP"": """",
                                                ""BillIdentificationArg"": ""تست"",
                                                ""PaymentIdentificationArg"": ""تست"",
                                                ""TransactionId"": ""C5163-E7161a5634de94dc7b8ce9c0215191baf-2583"",
                                                ""DestCommandID"": 0,
                                                ""Terminal"": ""ESB"",
                                                ""MerchantCode"": 3,
                                                ""TerminalCode"": 115,
                                                ""Mobile"": """",
                                                ""TransactionDate"": """"
                                            }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<?xml version=""1.0"" encoding=""utf-8""?>
                                            <soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
                                                <soap:Body>
                                                    <BillPaymentResponse xmlns=""http://gateway.fanap.co.ir/"">
                                                        <BillPaymentResult>
                                                            <IsSuccess>true</IsSuccess> 
                                                            <Message>عملیات با موفقیت انجام شد#عمليات با موفقيت انجام شد</Message>
                                                            <SeqNumber>4291</SeqNumber>
                                                            <RefrenceNumber>147852369357951</RefrenceNumber>
                                                            <TransDate>2021/07/12 10:18:00</TransDate>
                                                            <Result>Success</Result>
                                                        </BillPaymentResult>
                                                    </BillPaymentResponse>
                                                </soap:Body>
                                            </soap:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
