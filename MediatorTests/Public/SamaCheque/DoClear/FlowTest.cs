using Xunit;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace MediatorTests.Public.SamaCheque.DoClear
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.SamaCheque.DoClear.Mediator>
    {
        private static string GenerateDataModel(int clearedBankCode, string clearedBranch, string clearedDate,
                                                int clearedType, long idCheque, string requestInfo)
        {
            return $@"{{
                        ""DoClear"": {{
                            ""ClearedBankCode"": {clearedBankCode},
                            ""ClearedBranch"": ""{clearedBranch}"",
                            ""ClearedDate"": ""{clearedDate}"",
                            ""ClearedType"": {clearedType},
                            ""IdCheque"": {idCheque}
                                           }},
                        ""RequestInfo"": ""{requestInfo}""
                      }}";
        }

        public static IEnumerable<object[]> TestData;
        static FlowTest()
        {
            TestData = new List<object[]>
            {
                //DataForValidRequest
               // new object[] {GenerateDataModel(57, "02026", "14000703", 2, 45249, "45249") }

                //ClearedBankCode
                new object[] { GenerateDataModel(571, "02026", "14000703", 2, 45249, "45249") },
                new object[] { GenerateDataModel(5, "02026", "14000703", 2, 45249, "45249") },

                //ClearedBranch
                new object[] { GenerateDataModel(57, "0202602", "14000703", 2, 45249, "45249") },
                new object[] { GenerateDataModel(57, "0202", "14000703", 2, 45249, "45249") },
                new object[] { GenerateDataModel(57, "", "14000703", 2, 45249, "45249") },

                //ClearedDate
                new object[] { GenerateDataModel(57, "02026", "1400/07/03", 2, 45249, "45249") },
                new object[] { GenerateDataModel(57, "02026", "", 2, 45249, "45249") },

               //RequestInfo
               new object[] { GenerateDataModel(57, "02026", "14000703", 2, 45249, "") }
            };
        }

        [Theory]
        [MemberData(nameof(TestData))]
        public async Task Mediator_InvalidRequest_ESBThrowException(string testData)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_ValidData_ESBSuccessResponse()
        {
            var testData = GenerateDataModel(57, "02026", "14000703", 2, 45249, "45249");
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains(DispatcherMessage.RequestHeaders, a => a.Key == "SOAPAction");
            Assert.Contains(DispatcherMessage.RequestHeaders, a => a.Key == "Authorization");
            Assert.True(DispatcherMessage.SecondaryBodyBytes.Any());
        }

        [Fact]
        public async Task Mediator_ValidData_SamaChequeSuccessResponse()
        {
            var testData = GenerateDataModel(57, "02026", "14000703", 2, 45249, "45249");
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                     <s:Body>
                                                     <DoClearResponse xmlns=""http://tempuri.org/"">
                                                     <DoClearResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                     <a:ErrorList/>
                                                     <a:IsValid>true</a:IsValid>
                                                     <a:RequestDateTime>2021-09-25T15:54:51.6733098+03:30</a:RequestDateTime>
                                                     <a:RequestInfo>45249</a:RequestInfo>
                                                     <a:ReturnValue>true</a:ReturnValue>
                                                     </DoClearResult>
                                                     </DoClearResponse>
                                                     </s:Body>
                                                    </s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("RsCode :1", response);
            Assert.Contains("RequestInfo : 45249", response);
        }

        [Fact]
        public async Task Mediator_SamaChequeFailedResponse_RsCode1651()
        {
            DispatcherMessage.EndPointResponse = $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                         <s:Body>
                                                         <DoClearResponse xmlns=""http://tempuri.org/"">
                                                         <DoClearResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                         <a:ErrorList>
                                                         <a:Error>
                                                         <a:ErrorCode>chq408</a:ErrorCode>
                                                         <a:Field>ClearedBranch</a:Field>
                                                         </a:Error>
                                                         </a:ErrorList>
                                                         <a:IsValid>false</a:IsValid>
                                                         <a:RequestDateTime>2021-09-25T16:38:28.4167488+03:30</a:RequestDateTime>
                                                         <a:RequestInfo>45035</a:RequestInfo>
                                                         <a:ReturnValue>false</a:ReturnValue>
                                                         </DoClearResult>
                                                         </DoClearResponse>
                                                         </s:Body>
                                                        </s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("RsCode :1651", response);
            Assert.Contains("RequestInfo : 45035", response);
        }

        [Fact]
        public async Task Mediator_NotSendClearedBankCode_ThrowMediatorException()
        {
            var testData = GenerateDataModel(57, "02026", "14000703", 2, 45249, "45249");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("DoClear.ClearedBankCode");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_NotSendClearedType_ThrowMediatorException()
        {
            var testData = GenerateDataModel(57, "02026", "14000703", 2, 45249, "45249");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("DoClear.ClearedType");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_NotSendIdCheque_ThrowMediatorException()
        {
            var testData = GenerateDataModel(57, "02026", "14000703", 2, 45249, "45249");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("DoClear.IdCheque");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }
    }
}
