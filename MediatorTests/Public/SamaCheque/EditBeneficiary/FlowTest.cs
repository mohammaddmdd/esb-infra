using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.SamaCheque.EditBeneficiary
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.SamaCheque.EditBeneficiary.Mediator>
    {

        private string GenerateDataModel(int gender, long idCheque, string nationalId, int personType, string shahabId, string requestInfo)
        {
            return $@"{{
                        ""Customer"": {{
                        ""Gender"": {gender},
                        ""IdCheque"": {idCheque},
                        ""NationalId"": ""{nationalId}"",
                        ""PersonType"": {personType},
                        ""ShahabId"": ""{shahabId}""
                                       }},
                        ""RequestInfo"": ""{requestInfo}""
                      }}";
        }

        [Fact]
        public async Task Mediator_FlowSuccessResponse()
        {
            var testData = GenerateDataModel(2, 47001, "0079863442", 1, "1000000079863447", "9151711128");
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                     <s:Body>
                                                     <EditBeneficiaryResponse xmlns=""http://tempuri.org/"">
                                                     <EditBeneficiaryResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                     <a:ErrorList/>
                                                     <a:IsValid>true</a:IsValid>
                                                     <a:RequestDateTime>2021-07-12T15:54:51.6733098+04:30</a:RequestDateTime>
                                                     <a:RequestInfo>9151711128</a:RequestInfo>
                                                     <a:ReturnValue>true</a:ReturnValue>
                                                     </EditBeneficiaryResult>
                                                     </EditBeneficiaryResponse>
                                                     </s:Body>
                                                    </s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("RsCode :1", response);
            Assert.Contains("RequestInfo : 9151711128", response);
        }

        [Fact]
        public async Task Mediator_InFlowSuccessResponse()
        {
            var testData = GenerateDataModel(2, 47001, "0079863442", 1, "1000000079863447", "9151711128");
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains(DispatcherMessage.RequestHeaders, a => a.Key == "SOAPAction");
            Assert.Contains(DispatcherMessage.RequestHeaders, a => a.Key == "Authorization");
            Assert.True(DispatcherMessage.SecondaryBodyBytes.Any());
        }

        [Fact]
        public async Task Mediator_OutFlowFailedResponse_RsCode1651()
        {
            DispatcherMessage.EndPointResponse = $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                     <s:Body>
                                                     <EditBeneficiaryResponse xmlns=""http://tempuri.org/"">
                                                        <EditBeneficiaryResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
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
                                                        <a:RequestDateTime>2021-07-11T08:11:08.5572419+04:30</a:RequestDateTime>
                                                        <a:RequestInfo>9151711128</a:RequestInfo>
                                                        <a:ReturnValue>false</a:ReturnValue>
                                                        </EditBeneficiaryResult>
                                                     </EditBeneficiaryResponse>
                                                     </s:Body>
                                                    </s:Envelope>";

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var response = DispatcherMessage.EndPointResponse.Replace('"', ' ');
            Assert.Contains("RsCode :1651", response);
            Assert.Contains("RequestInfo : 9151711128", response);
        }

        #region InvalidRequest

        [Fact]
        public async Task Mediator_InvalidRequestInfo_ThrowMediatorException()
        {
            var testData = GenerateDataModel(2, 47001, "0079863442", 1, "1000000079863447", "");

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_NotSendRequestInfo_ThrowMediatorException()
        {
            var testData = GenerateDataModel(2, 47001, "0079863442", 1, "1000000079863447", "9151711128");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("RequestInfo");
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
            var testData = GenerateDataModel(2, 47001, "0079863442", 1, "1000000079863447", "9151711128");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("Customer.IdCheque");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_NotSendGender_ThrowMediatorException()
        {
            var testData = GenerateDataModel(2, 47001, "0079863442", 1, "1000000079863447", "9151711128");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("Customer.Gender");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_InvalidNationalId_ThrowMediatorException()
        {
            var testData = GenerateDataModel(2, 47001, "", 1, "1000000079863447", "9151711128");

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_NotSendNationalId_ThrowMediatorException()
        {
            var testData = GenerateDataModel(2, 47001, "0079863442", 1, "1000000079863447", "9151711128");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("Customer.NationalId");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_NotSendPersonType_ThrowMediatorException()
        {
            var testData = GenerateDataModel(2, 47001, "0079863442", 1, "1000000079863447", "9151711128");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("Customer.PersonType");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_InvalidShahabId_ThrowMediatorException()
        {
            var testData = GenerateDataModel(2, 47001, "0079863442", 1, "", "9151711128");

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_NotSendShahabId_ThrowMediatorException()
        {
            var testData = GenerateDataModel(2, 47001, "0079863442", 1, "1000000079863447", "9151711128");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("Customer.ShahabId");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        #endregion

    }
}