using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.SamaCheque.AddCustomer.Models;

namespace MediatorTests.Public.SamaCheque.AddCustomer
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.SamaCheque.AddCustomer.Mediator>
    {
        public static IEnumerable<object[]> TestData;

        static FlowTest()
        {

            TestData = new List<object[]>
            {                              
                //ShahabId
                new object[] { new InputRequest() {
                     Customer = new Customer()
                     {
                          CustomerType = 1,
                          PersonType = 1,
                          Gender = 2,
                          IdCheque = 47001,
                          NationalId = "1610165330",
                     },
                     RequestInfo = "9151711128"
                }.ToJson() },

                new object[] { new InputRequest() {
                     Customer = new Customer()
                     {
                          CustomerType = 1,
                          PersonType = 1,
                          Gender = 2,
                          IdCheque = 47001,
                          ShahabId = "",
                          NationalId = "1610165330",
                     },
                     RequestInfo = "9151711128"
                }.ToJson() },
                //NationalId
                new object[] { new InputRequest() {
                     Customer = new Customer()
                     {
                          CustomerType = 1,
                          PersonType = 1,
                          Gender = 2,
                          IdCheque = 47001,
                          ShahabId = "1000001610165338",
                     },
                     RequestInfo = "9151711128"
                }.ToJson() },

                new object[] { new InputRequest() {
                     Customer = new Customer()
                     {
                          CustomerType = 1,
                          PersonType = 1,
                          Gender = 2,
                          IdCheque = 47001,
                          ShahabId = "1000001610165338",
                          NationalId = "",
                     },
                     RequestInfo = "9151711128"
                }.ToJson() },
                //RequestInfo
                new object[] { new InputRequest() {
                     Customer = new Customer()
                     {
                          CustomerType = 1,
                          PersonType = 1,
                          Gender = 2,
                          IdCheque = 47001,
                          ShahabId = "1000001610165338",
                          NationalId = "1610165330",
                     },
                }.ToJson() },

                new object[] { new InputRequest() {
                     Customer = new Customer()
                     {
                          CustomerType = 1,
                          PersonType = 1,
                          Gender = 2,
                          IdCheque = 47001,
                          ShahabId = "1000001610165338",
                          NationalId = "1610165330",
                     },
                     RequestInfo = ""
                }.ToJson() },
                //Customer
                new object[] { new InputRequest() {
                     RequestInfo = "9151711128"
                }.ToJson() },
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

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""Customer"":{
                                                                                 ""CustomerType"":1,
                                                                                 ""Gender"":2,
                                                                                 ""IdCheque"":47001,
                                                                                 ""NationalId"":""1610165330"",
                                                                                 ""PersonType"":1,
                                                                                 ""ShahabId"":""1000001610165338""
                                                                                 },
                                                                    ""RequestInfo"":""9151711128""
                                                                    }");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                 <s:Body>
                 <AddCustomerResponse xmlns=""http://tempuri.org/"">
                 <AddCustomerResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                 <a:ErrorList/>
                 <a:IsValid>true</a:IsValid>
                 <a:RequestDateTime>2021-07-12T11:32:03.5300246+04:30</a:RequestDateTime>
                 <a:RequestInfo>9151711128</a:RequestInfo>
                 <a:ReturnValue>true</a:ReturnValue>
                 </AddCustomerResult>
                 </AddCustomerResponse>
                 </s:Body>
                </s:Envelope>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :true", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidData_Unsuccess_FieldError()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""Customer"":{
                                                                                 ""CustomerType"":1,
                                                                                 ""Gender"":2,
                                                                                 ""IdCheque"":47001,
                                                                                 ""NationalId"":""1610165330"",
                                                                                 ""PersonType"":1,
                                                                                 ""ShahabId"":""100000161016533""
                                                                                 },
                                                                    ""RequestInfo"":""9151711128""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                 <s:Body>
                 <AddCustomerResponse xmlns=""http://tempuri.org/"">
                 <AddCustomerResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                 <a:ErrorList>
                 <a:Error>
                 <a:ErrorCode>chq402</a:ErrorCode>
                 <a:Field>NationalId</a:Field>
                 </a:Error>
                 <a:Error>
                 <a:ErrorCode>chq401</a:ErrorCode>
                 <a:Field>ShahabId</a:Field>
                 </a:Error>
                 </a:ErrorList>
                 <a:IsValid>false</a:IsValid>
                 <a:RequestDateTime>2021-07-10T18:52:40.1254006+04:30</a:RequestDateTime>
                 <a:RequestInfo>1</a:RequestInfo>
                 <a:ReturnValue>false</a:ReturnValue>
                 </AddCustomerResult>
                 </AddCustomerResponse>
                 </s:Body>
                </s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1651", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidData_Unsuccess_BusinessError()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""Customer"":{
                                                                                 ""CustomerType"":1,
                                                                                 ""Gender"":2,
                                                                                 ""IdCheque"":47001,
                                                                                 ""NationalId"":""1610165330"",
                                                                                 ""PersonType"":1,
                                                                                 ""ShahabId"":""1000001610165338""
                                                                                 },
                                                                    ""RequestInfo"":""9151711128""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                <s:Body>
                <AddCustomerResponse xmlns=""http://tempuri.org/"">
                <AddCustomerResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                <a:ErrorList>
                <a:Error>
                <a:ErrorCode>chq452</a:ErrorCode>
                <a:Field/>
                </a:Error>
                </a:ErrorList>
                <a:IsValid>false</a:IsValid>
                <a:RequestDateTime>2021-07-27T10:15:30.6116762+04:30</a:RequestDateTime>
                <a:RequestInfo>9151711128</a:RequestInfo>
                <a:ReturnValue>false</a:ReturnValue>
                </AddCustomerResult>
                </AddCustomerResponse>
                </s:Body>
                </s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :3119", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task Mediator_ValidData_Unsuccess_FieldListError()
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{
                                                                    ""Customer"":{
                                                                                 ""CustomerType"":2,
                                                                                 ""Gender"":2,
                                                                                 ""IdCheque"":47001,
                                                                                 ""NationalId"":""1610165330"",
                                                                                 ""PersonType"":2,
                                                                                 ""ShahabId"":""1000001610165338""
                                                                                 },
                                                                    ""RequestInfo"":""9151711128""
                                                                    }");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
            <s:Body>
            <AddCustomerResponse xmlns=""http://tempuri.org/"">
            <AddCustomerResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
            <a:ErrorList>
            <a:Error>
            <a:ErrorCode>chq403</a:ErrorCode>
            <a:Field>Gender</a:Field>
            </a:Error>
            <a:Error>
            <a:ErrorCode>chq402</a:ErrorCode>
            <a:Field>NationalId</a:Field>
            </a:Error>
            </a:ErrorList>
            <a:IsValid>false</a:IsValid>
            <a:RequestDateTime>2021-07-27T10:17:51.9310257+04:30</a:RequestDateTime>
            <a:RequestInfo>9151711128</a:RequestInfo>
            <a:ReturnValue>false</a:ReturnValue>
            </AddCustomerResult>
            </AddCustomerResponse>
            </s:Body>
            </s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("RsCode :1651", DispatcherMessage.EndPointResponse.Replace('"', ' '));
            Assert.Contains("IsSuccess :false", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
    }
}
