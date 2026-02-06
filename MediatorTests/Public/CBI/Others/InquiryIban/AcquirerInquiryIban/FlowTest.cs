using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Cbi.AcquirerInquiryIban.Models;

namespace MediatorTests.Public.CBI.Others.InquiryIban.AcquirerInquiryIban
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.Cbi.AcquirerInquiryIban.Mediator>
    {
        public static IEnumerable<object[]> TestData;

        static FlowTest()
        {

            TestData = new List<object[]>
            {                              
                //ApplicantBicCode
                new object[] { new InputRequest() {
                      ApplicantBicCode = "BKBPIRTHXX",
                      Iban = "IR910620000000200015443005",
                      OriginalKey = "13920112000000000001",
                      SecurityTicket = "2315939CEC384B11",
                      PaymentCode = "123456789101112",
                      Reserve01 = "",
                      Reserve02 = "",
                      Reserve03 = ""
                }.ToJson() },

                new object[] { new InputRequest() {
                      ApplicantBicCode = "BKBPIRTHXXXX",
                      Iban = "IR910620000000200015443005",
                      OriginalKey = "13920112000000000001",
                      SecurityTicket = "2315939CEC384B11",
                      PaymentCode = "123456789101112",
                      Reserve01 = "",
                      Reserve02 = "",
                      Reserve03 = ""
                }.ToJson() },

                new object[] { new InputRequest() {
                      ApplicantBicCode = "",
                      Iban = "IR910620000000200015443005",
                      OriginalKey = "13920112000000000001",
                      SecurityTicket = "2315939CEC384B11",
                      PaymentCode = "123456789101112",
                      Reserve01 = "",
                      Reserve02 = "",
                      Reserve03 = ""
                }.ToJson() },

                //new object[] { new InputRequest() {
                //      ApplicantBicCode = "BSIRIRTHXXX",
                //      Iban = "IR910620000000200015443005",
                //      OriginalKey = "13920112000000000001",
                //      SecurityTicket = "2315939CEC384B11",
                //      PaymentCode = "123456789101112",
                //      Reserve01 = "",
                //      Reserve02 = "",
                //      Reserve03 = ""
                //}.ToJson() },
                 //Iban
                new object[] { new InputRequest() {
                      ApplicantBicCode = "BKBPIRTHXXX",
                      Iban = "IR9106200000002000154430050",
                      OriginalKey = "13920112000000000001",
                      SecurityTicket = "2315939CEC384B11",
                      PaymentCode = "123456789101112",
                      Reserve01 = "",
                      Reserve02 = "",
                      Reserve03 = ""
                }.ToJson() },

                new object[] { new InputRequest() {
                      ApplicantBicCode = "BKBPIRTHXXX",
                      Iban = "IR91062000000020001544300",
                      OriginalKey = "13920112000000000001",
                      SecurityTicket = "2315939CEC384B11",
                      PaymentCode = "123456789101112",
                      Reserve01 = "",
                      Reserve02 = "",
                      Reserve03 = ""
                }.ToJson() },

                new object[] { new InputRequest() {
                      ApplicantBicCode = "BKBPIRTHXXX",
                      Iban = "",
                      OriginalKey = "13920112000000000001",
                      SecurityTicket = "2315939CEC384B11",
                      PaymentCode = "123456789101112",
                      Reserve01 = "",
                      Reserve02 = "",
                      Reserve03 = ""
                }.ToJson() },
                // //OriginalKey
                //new object[] { new InputRequest() {
                //      ApplicantBicCode = "BKBPIRTHXXX",
                //      Iban = "IR910620000000200015443005",
                //      OriginalKey = "1392011200000000000",
                //      SecurityTicket = "2315939CEC384B11",
                //      PaymentCode = "123456789101112",
                //      Reserve01 = "",
                //      Reserve02 = "",
                //      Reserve03 = ""
                //}.ToJson() },

                //new object[] { new InputRequest() {
                //      ApplicantBicCode= "BKBPIRTHXXX",
                //      Iban = "IR910620000000200015443005",
                //      OriginalKey = "139201120000000000010",
                //      SecurityTicket = "2315939CEC384B11",
                //      PaymentCode = "123456789101112",
                //      Reserve01 = "",
                //      Reserve02 = "",
                //      Reserve03 = ""
                //}.ToJson() },

                //new object[] { new InputRequest() {
                //      ApplicantBicCode = "BKBPIRTHXXX",
                //      Iban = "IR910620000000200015443005",
                //      OriginalKey = "",
                //      SecurityTicket = "2315939CEC384B11",
                //      PaymentCode = "123456789101112",
                //      Reserve01 = "",
                //      Reserve02 = "",
                //      Reserve03 = ""
                //}.ToJson() },
                // //SecurityTicket
                //new object[] { new InputRequest() {
                //      ApplicantBicCode = "BKBPIRTHXXX",
                //      Iban = "IR910620000000200015443005",
                //      OriginalKey = "13920112000000000001",
                //      SecurityTicket = "2315939CEC384B11000000000000002852",
                //      PaymentCode = "123456789101112",
                //      Reserve01 = "",
                //      Reserve02 = "",
                //      Reserve03 = ""
                //}.ToJson() },

                //new object[] { new InputRequest() {
                //      ApplicantBicCode = "BKBPIRTHXXX",
                //      Iban = "IR910620000000200015443005",
                //      OriginalKey = "13920112000000000001",
                //      SecurityTicket = "",
                //      PaymentCode = "123456789101112",
                //      Reserve01 = "",
                //      Reserve02 = "",
                //      Reserve03 = ""
                //}.ToJson() },
                 //PaymentCode
                new object[] { new InputRequest() {
                      ApplicantBicCode = "BKBPIRTHXXX",
                      Iban = "IR910620000000200015443005",
                      OriginalKey = "13920112000000000001",
                      SecurityTicket = "2315939CEC384B11",
                      PaymentCode = "1234567891011120000000000000000000000000000000000",
                      Reserve01 = "",
                      Reserve02 = "",
                      Reserve03 = ""
                }.ToJson() },
                 //Reserve01
                new object[] { new InputRequest() {
                      ApplicantBicCode = "BKBPIRTHXXX",
                      Iban = "IR910620000000200015443005",
                      OriginalKey = "13920112000000000001",
                      SecurityTicket = "2315939CEC384B11",
                      PaymentCode = "123456789101112",
                      Reserve01 = "11111111111111111111111111111111111111111111111111111111",
                      Reserve02 = "",
                      Reserve03 = ""
                }.ToJson() },
                 //Reserve02
                new object[] { new InputRequest() {
                      ApplicantBicCode = "BKBPIRTHXXX",
                      Iban = "IR910620000000200015443005",
                      OriginalKey = "13920112000000000001",
                      SecurityTicket = "2315939CEC384B11",
                      PaymentCode = "123456789101112",
                      Reserve01 = "",
                      Reserve02 = "11111111111111111111111111111111111111111111111111111111",
                      Reserve03 = ""
                }.ToJson() },
                 //Reserve03
                new object[] { new InputRequest() {
                      ApplicantBicCode = "BKBPIRTHXXX",
                      Iban = "IR910620000000200015443005",
                      OriginalKey = "13920112000000000001",
                      SecurityTicket = "2315939CEC384B11",
                      PaymentCode = "123456789101112",
                      Reserve01 = "",
                      Reserve02 = "",
                      Reserve03 = "111111111111111111111111111111111111111111111111111111111"
                }.ToJson() },
                 //ValidData
                //new object[] { new InputRequestModel() {
                //      ApplicantBicCode= "BKBPIRTHXXX",
                //      Iban = "IR910620000000200015443005",
                //      OriginalKey = "13920112000000000001",
                //      SecurityTicket = "2315939CEC384B11",
                //      PaymentCode = "123456789101112",
                //      Reserve01 = "",
                //      Reserve02 = "",
                //      Reserve03 = ""
                //}.ToJson() },              
            };
        }

        [Theory]
        [MemberData(nameof(TestData))]
        public async Task Mediator_InvalidData(string testData)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new InputRequest() {
                                                                     ApplicantBicCode = "BKBPIRTHXXX",
                                                                     Iban = "IR910620000000200015443005",
                                                                     OriginalKey = "13920112000000000001",
                                                                     SecurityTicket = "2315939CEC384B11",
                                                                     PaymentCode = "123456789101112"
                                                                 }.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"
                                    {
                                        ""RequestedIban"": ""IR200120000000003380583790"",
                                        ""AccountNumber"": ""0454048326"",
                                        ""AccountStatus"": ""02"",
                                        ""PaymentCode"": ""1"",
                                        ""PaymentCodeValid"": ""1"",
                                        ""AccountComment"": "" توضیحات شماره حساب "",
                                        ""ErrorCode"": ""00"",
                                        ""AccountOwners"": [
                                                            {
                                                                ""FirstName"": "" نام "",
                                                                ""LastName"": "" نام خانوادگی ""
                                                            }
                                                          ],
                                        ""ReferenceNumber"": ""13911208111480006""
                                    }";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidData_Unsuccess_IbanError()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new InputRequest()
            {
                ApplicantBicCode = "BKBPIRTHXXX",
                Iban = "IR910620000000200015443004",
                OriginalKey = "13920112000000000001",
                SecurityTicket = "2315939CEC384B11",
                PaymentCode = "123456789101112"
            }.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"
                                    {
                                        ""RequestedIban"": ""IR200120000000003380583790"",
                                        ""AccountNumber"": ""0454048326"",
                                        ""AccountStatus"": ""02"",
                                        ""PaymentCode"": ""1"",
                                        ""PaymentCodeValid"": ""1"",
                                        ""AccountComment"": "" توضیحات شماره حساب "",
                                        ""ErrorCode"": ""01"",
                                        ""accountOwner"": [
                                                            {
                                                                ""FirstName"": "" نام "",
                                                                ""LastName"": "" نام خانوادگی ""
                                                            }
                                                          ],
                                        ""ReferenceNumber"": ""13911208111480006""
                                    }";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1038", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("Code :1128", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidData_Unsuccess_BusinessError()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(new InputRequest()
            {
                ApplicantBicCode = "BKBPIRTHXXX",
                Iban = "IR910620000000200015443004",
                OriginalKey = "13920112000000000001",
                SecurityTicket = "2315939CEC384B11",
                PaymentCode = "123456789101112"
            }.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"
                                    {
                                        ""RequestedIban"": ""IR200120000000003380583790"",
                                        ""AccountNumber"": ""0454048326"",
                                        ""AccountStatus"": ""02"",
                                        ""PaymentCode"": ""1"",
                                        ""PaymentCodeValid"": ""1"",
                                        ""AccountComment"": "" توضیحات شماره حساب "",
                                        ""ErrorCode"": ""06"",
                                        ""accountOwner"": [
                                                            {
                                                                ""FirstName"": "" نام "",
                                                                ""LastName"": "" نام خانوادگی ""
                                                            }
                                                          ],
                                        ""ReferenceNumber"": ""13911208111480006""
                                    }";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1129", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }       
    }
}
