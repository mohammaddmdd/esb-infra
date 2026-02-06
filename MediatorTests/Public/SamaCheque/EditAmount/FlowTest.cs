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

namespace MediatorTests.Public.SamaCheque.EditAmount
{
    public class FlowTest : MediatorInitializer<Mediator.Ex.SamaCheque.EditAmount.Mediator>
    {

        private string GenerateDataModel(long idCheque, int bankCode, long amount, long bouncedAmount, string requestInfo)
        {
            return $@"{{
                        ""EditAmount"": {{
                        ""IdCheque"": {idCheque},
                        ""BankCode"": {bankCode},
                        ""Amount"": {amount},
                        ""BouncedAmount"": {bouncedAmount}
                                       }},
                        ""RequestInfo"": ""{requestInfo}""
                      }}";
        }

        [Fact]
        public async Task Mediator_FlowSuccessResponse()
        {
            var testData = GenerateDataModel(47001, 57, 1000, 900, "9151711128");
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = $@"<s:Envelope xmlns:s=""http://schemas.xmlsoap.org/soap/envelope/"">
                                                    <s:Body>
                                                        <EditAmountResponse xmlns=""http://tempuri.org/"">
                                                            <EditAmountResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                <a:ErrorList/>
                                                                <a:IsValid>true</a:IsValid>
                                                                <a:RequestDateTime>2021-07-12T11:58:49.9461327+04:30</a:RequestDateTime>
                                                                <a:RequestInfo>9151711128</a:RequestInfo>
                                                                <a:ReturnValue>true</a:ReturnValue>
                                                                </EditAmountResult>
                                                            </EditAmountResponse>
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
            var testData = GenerateDataModel(47001, 57, 1000, 900, "9151711128");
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
                                                        <EditAmountResponse xmlns=""http://tempuri.org/"">
                                                            <EditAmountResult xmlns:a=""http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models"" xmlns:i=""http://www.w3.org/2001/XMLSchema-instance"">
                                                                <a:Error>
                                                                    <a:ErrorCode>chq407</a:ErrorCode>
                                                                    <a:Field>BankCode</a:Field>
                                                                </a:Error>
                                                                <a:IsValid>false</a:IsValid>
                                                                <a:RequestDateTime>2021-07-12T11:58:49.9461327+04:30</a:RequestDateTime>
                                                                <a:RequestInfo>9151711128</a:RequestInfo>
                                                                <a:ReturnValue>false</a:ReturnValue>
                                                                </EditAmountResult>
                                                            </EditAmountResponse>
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
            var testData = GenerateDataModel(47001, 57, 1000, 900, "");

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
            var testData = GenerateDataModel(47001, 57, 1000, 900, "");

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
            var testData = GenerateDataModel(47001, 57, 1000, 900, "9151711128");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("EditAmount.IdCheque");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_NotSendBankCode_ThrowMediatorException()
        {
            var testData = GenerateDataModel(47001, 57, 1000, 900, "9151711128");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("EditAmount.BankCode");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_NotSendAmount_ThrowMediatorException()
        {
            var testData = GenerateDataModel(47001, 57, 1000, 900, "9151711128");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("EditAmount.Amount");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_NotSendBouncedAmount_ThrowMediatorException()
        {
            var testData = GenerateDataModel(47001, 57, 1000, 900, "9151711128");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("EditAmount.BouncedAmount");
            prop.Parent.Remove();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(jObject.ToString());
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_NotSendEditAmount_ThrowMediatorException()
        {
            var testData = GenerateDataModel(47001, 57, 1000, 900, "9151711128");

            var jObject = JObject.Parse(testData);
            var prop = jObject.SelectToken("EditAmount");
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
