using Xunit;
using System;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Resources.ThirdParty;
using System.IO;
using System.Xml.Linq;
using Test.Unit.Mediators.Public.Siagh.SiaghCalculateResult.Builders.ResponseModels;

namespace Test.Unit.Mediators.Public.Siagh.CalculateResult
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Siagh.CalculateResult.Mediator>
    {
        private readonly ResponseModelBuilderBlockRestSuccess _responseModelBuilderBlockRestSuccess;
        private readonly ResponseModelBuilderBlockSoapSuccess _responseModelBuilderBlockSoapSuccess;
        private readonly ResponseModelBuilderUnBlockRestSuccess _responseModelBuilderUnBlockRestSuccess;
        private readonly ResponseModelBuilderUnBlockSoapSuccess _responseModelBuilderUnBlockSoapSuccess;
        private readonly ResponseModelBuilderInquiryRestSuccess _responseModelBuilderInquiryRestSuccess;
        private readonly ResponseModelBuilderInquirySoapSuccess _responseModelBuilderInquirySoapSuccess;

        private readonly ResponseModelBuilderBlockRestFailed _responseModelBuilderBlockRestFailed;
        private readonly ResponseModelBuilderBlockSoapFailed _responseModelBuilderBlockSoapFailed;
        private readonly ResponseModelBuilderUnBlockRestFailed _responseModelBuilderUnBlockRestFailed;
        private readonly ResponseModelBuilderUnBlockSoapFailed _responseModelBuilderUnBlockSoapFailed;
        private readonly ResponseModelBuilderInquiryRestFailed _responseModelBuilderInquiryRestFailed;
        private readonly ResponseModelBuilderInquirySoapFailed _responseModelBuilderInquirySoapFailed;

        public MediateInFlowTest()
        {
            _responseModelBuilderBlockRestSuccess = new ResponseModelBuilderBlockRestSuccess();
            _responseModelBuilderBlockSoapSuccess = new ResponseModelBuilderBlockSoapSuccess();
            _responseModelBuilderUnBlockRestSuccess = new ResponseModelBuilderUnBlockRestSuccess();
            _responseModelBuilderUnBlockSoapSuccess = new ResponseModelBuilderUnBlockSoapSuccess();
            _responseModelBuilderInquiryRestSuccess = new ResponseModelBuilderInquiryRestSuccess();
            _responseModelBuilderInquirySoapSuccess = new ResponseModelBuilderInquirySoapSuccess();

            _responseModelBuilderBlockRestFailed = new ResponseModelBuilderBlockRestFailed();
            _responseModelBuilderBlockSoapFailed = new ResponseModelBuilderBlockSoapFailed();
            _responseModelBuilderUnBlockRestFailed = new ResponseModelBuilderUnBlockRestFailed();
            _responseModelBuilderUnBlockSoapFailed = new ResponseModelBuilderUnBlockSoapFailed();
            _responseModelBuilderInquiryRestFailed = new ResponseModelBuilderInquiryRestFailed();
            _responseModelBuilderInquirySoapFailed = new ResponseModelBuilderInquirySoapFailed();

            FillOptionsData();
        }

        [Fact]
        public async Task MediateInFlow_ValidBlockRest_Success_NonProxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderBlockRestSuccess.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderBlockRestSuccess.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "block");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", null);
            DispatcherMessage.SetExtraValue("HttpStatusCode", null);
            DispatcherMessage.SetExtraValue("IsSoap", false);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Empty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }

        [Fact]
        public async Task MediateInFlow_ValidBlockRest_Success_Proxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderBlockRestSuccess.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderBlockRestSuccess.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "block");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("HttpStatusCode", "OK");
            DispatcherMessage.SetExtraValue("IsSoap", false);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", null);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Empty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }

        [Fact]
        public async Task MediateInFlow_ValidBlockRest_Failed_Proxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderBlockRestFailed.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderBlockRestFailed.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "block");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("HttpStatusCode", "BadRequest");
            DispatcherMessage.SetExtraValue("IsSoap", false);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", null);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var expected = inputTest.RequestBody.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(expected.GetJsonPropValue("ErrorCode"), actual.GetJsonPropValue("ErrorCode"));
            Assert.Equal(expected.GetJsonPropValue("ErrorMessage"), actual.GetJsonPropValue("ErrorMessage"));
        }

        [Fact]
        public async Task MediateInFlow_ValidBlockSoap_Success_NonProxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderBlockSoapSuccess.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderBlockSoapSuccess.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "block");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", null);
            DispatcherMessage.SetExtraValue("HttpStatusCode", null);
            DispatcherMessage.SetExtraValue("IsSoap", true);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            var expected = inputTest.ExtraData.FirstOrDefault().ToString().ToJobject();
            var actual = DispatcherMessage.EndPointResponse.LoadXml().Value.ToJobject();

            Assert.Equal("text/xml", DispatcherMessage.ContentType);

            Assert.Equal(expected.GetJsonPropValue("LetterNumber"), actual.GetJsonPropValue("LetterNumber"));
            Assert.Equal(expected.GetJsonPropValue("Organization"), actual.GetJsonPropValue("Organization"));
            Assert.Equal(expected.GetJsonPropValue("AccountNumber"), actual.GetJsonPropValue("AccountNumber"));
            Assert.Equal(expected.GetJsonPropValue("PersonType"), actual.GetJsonPropValue("PersonType"));
            Assert.Equal(expected.GetJsonPropValue("PersonCode"), actual.GetJsonPropValue("PersonCode"));
            Assert.Equal(expected.GetJsonPropValue("IsReal"), actual.GetJsonPropValue("IsReal"));
            Assert.Equal(expected.GetJsonPropValue("BlockAmount"), actual.GetJsonPropValue("BlockAmount"));
            Assert.Empty(expected.GetJsonPropValue("Confirmation"));
            Assert.Contains(DispatcherMessage.ApiOptions["ExAhkamBankName"], actual.GetJsonPropValue("Confirmation"));
            Assert.Contains("ﻣﺴﺪودي ﺣﺴﺎب ﺑﺎ ﻣﺒﻠﻎ ﺗﻌﯿﯿﻦ ﺷﺪه", actual.GetJsonPropValue("Confirmation"));
        }

        [Fact]
        public async Task MediateInFlow_ValidBlockSoap_Success_Proxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderBlockSoapSuccess.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderBlockSoapSuccess.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "block");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("HttpStatusCode", "OK");
            DispatcherMessage.SetExtraValue("IsSoap", true);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", null);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            var expected = inputTest.ExtraData.FirstOrDefault().ToString().ToJobject();
            var actual = DispatcherMessage.EndPointResponse.LoadXml().Value.ToJobject();

            Assert.Equal("text/xml", DispatcherMessage.ContentType);

            Assert.Equal(expected.GetJsonPropValue("LetterNumber"), actual.GetJsonPropValue("LetterNumber"));
            Assert.Equal(expected.GetJsonPropValue("Organization"), actual.GetJsonPropValue("Organization"));
            Assert.Equal(expected.GetJsonPropValue("AccountNumber"), actual.GetJsonPropValue("AccountNumber"));
            Assert.Equal(expected.GetJsonPropValue("PersonType"), actual.GetJsonPropValue("PersonType"));
            Assert.Equal(expected.GetJsonPropValue("PersonCode"), actual.GetJsonPropValue("PersonCode"));
            Assert.Equal(expected.GetJsonPropValue("IsReal"), actual.GetJsonPropValue("IsReal"));
            Assert.Equal(expected.GetJsonPropValue("BlockAmount"), actual.GetJsonPropValue("BlockAmount"));
            Assert.Empty(expected.GetJsonPropValue("Confirmation"));
            Assert.Contains(DispatcherMessage.ApiOptions["ExAhkamBankName"], actual.GetJsonPropValue("Confirmation"));
            Assert.Contains("ﻣﺴﺪودي ﺣﺴﺎب ﺑﺎ ﻣﺒﻠﻎ ﺗﻌﯿﯿﻦ ﺷﺪه", actual.GetJsonPropValue("Confirmation"));
        }

        [Fact]
        public async Task MediateInFlow_ValidBlockSoap_Failed_Proxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderBlockSoapFailed.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderBlockSoapFailed.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "block");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("HttpStatusCode", "BadRequest");
            DispatcherMessage.SetExtraValue("IsSoap", true);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", null);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("text/xml", DispatcherMessage.ContentType);

            var expected = inputTest.RequestBody.LoadXml().Value.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.LoadXml().Value.ToJobject();

            Assert.Equal(expected.GetJsonPropValue("ErrorCode"), actual.GetJsonPropValue("ErrorCode"));
            Assert.Equal(expected.GetJsonPropValue("ErrorMessage"), actual.GetJsonPropValue("ErrorMessage"));
        }

        [Fact]
        public async Task MediateInFlow_ValidUnBlockRest_Success_NonProxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderUnBlockRestSuccess.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderUnBlockRestSuccess.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "unblock");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", null);
            DispatcherMessage.SetExtraValue("HttpStatusCode", null);
            DispatcherMessage.SetExtraValue("IsSoap", false);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Empty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }

        [Fact]
        public async Task MediateInFlow_ValidUnBlockRest_Success_Proxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderUnBlockRestSuccess.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderUnBlockRestSuccess.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "unblock");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("HttpStatusCode", "OK");
            DispatcherMessage.SetExtraValue("IsSoap", false);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", null);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Empty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }

        [Fact]
        public async Task MediateInFlow_ValidUnBlockRest_Failed_Proxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderUnBlockRestFailed.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderUnBlockRestFailed.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "unblock");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("HttpStatusCode", "BadRequest");
            DispatcherMessage.SetExtraValue("IsSoap", false);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", null);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var expected = inputTest.RequestBody.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(expected.GetJsonPropValue("ErrorCode"), actual.GetJsonPropValue("ErrorCode"));
            Assert.Equal(expected.GetJsonPropValue("ErrorMessage"), actual.GetJsonPropValue("ErrorMessage"));
        }

        [Fact]
        public async Task MediateInFlow_ValidUnBlockSoap_Success_NonProxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderUnBlockSoapSuccess.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderUnBlockSoapSuccess.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "unblock");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", null);
            DispatcherMessage.SetExtraValue("HttpStatusCode", null);
            DispatcherMessage.SetExtraValue("IsSoap", true);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            var expected = inputTest.ExtraData.FirstOrDefault().ToString().ToJobject();
            var actual = DispatcherMessage.EndPointResponse.LoadXml().Value.ToJobject();

            Assert.Equal("text/xml", DispatcherMessage.ContentType);

            Assert.Equal(expected.GetJsonPropValue("LetterNumber"), actual.GetJsonPropValue("LetterNumber"));
            Assert.Equal(expected.GetJsonPropValue("Organization"), actual.GetJsonPropValue("Organization"));
            Assert.Equal(expected.GetJsonPropValue("AccountNumber"), actual.GetJsonPropValue("AccountNumber"));
            Assert.Equal(expected.GetJsonPropValue("PersonType"), actual.GetJsonPropValue("PersonType"));
            Assert.Equal(expected.GetJsonPropValue("PersonCode"), actual.GetJsonPropValue("PersonCode"));
            Assert.Equal(expected.GetJsonPropValue("IsReal"), actual.GetJsonPropValue("IsReal"));
            Assert.Equal(expected.GetJsonPropValue("BlockAmount"), actual.GetJsonPropValue("BlockAmount"));
            Assert.Empty(expected.GetJsonPropValue("Confirmation"));
            Assert.Contains(DispatcherMessage.ApiOptions["ExAhkamBankName"], actual.GetJsonPropValue("Confirmation"));
            Assert.Contains("ابطال مسدودی حساب", actual.GetJsonPropValue("Confirmation"));
        }

        [Fact]
        public async Task MediateInFlow_ValidUnBlockSoap_Success_Proxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderUnBlockSoapSuccess.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderUnBlockSoapSuccess.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "unblock");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("HttpStatusCode", "OK");
            DispatcherMessage.SetExtraValue("IsSoap", true);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", null);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            var expected = inputTest.ExtraData.FirstOrDefault().ToString().ToJobject();
            var actual = DispatcherMessage.EndPointResponse.LoadXml().Value.ToJobject();

            Assert.Equal("text/xml", DispatcherMessage.ContentType);

            Assert.Equal(expected.GetJsonPropValue("LetterNumber"), actual.GetJsonPropValue("LetterNumber"));
            Assert.Equal(expected.GetJsonPropValue("Organization"), actual.GetJsonPropValue("Organization"));
            Assert.Equal(expected.GetJsonPropValue("AccountNumber"), actual.GetJsonPropValue("AccountNumber"));
            Assert.Equal(expected.GetJsonPropValue("PersonType"), actual.GetJsonPropValue("PersonType"));
            Assert.Equal(expected.GetJsonPropValue("PersonCode"), actual.GetJsonPropValue("PersonCode"));
            Assert.Equal(expected.GetJsonPropValue("IsReal"), actual.GetJsonPropValue("IsReal"));
            Assert.Equal(expected.GetJsonPropValue("BlockAmount"), actual.GetJsonPropValue("BlockAmount"));
            Assert.Empty(expected.GetJsonPropValue("Confirmation"));
            Assert.Contains(DispatcherMessage.ApiOptions["ExAhkamBankName"], actual.GetJsonPropValue("Confirmation"));
            Assert.Contains("ابطال مسدودی حساب", actual.GetJsonPropValue("Confirmation"));
        }

        [Fact]
        public async Task MediateInFlow_ValidUnBlockSoap_Failed_Proxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderUnBlockSoapFailed.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderUnBlockSoapFailed.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "unblock");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("HttpStatusCode", "BadRequest");
            DispatcherMessage.SetExtraValue("IsSoap", true);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", null);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("text/xml", DispatcherMessage.ContentType);

            var expected = inputTest.RequestBody.LoadXml().Value.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.LoadXml().Value.ToJobject();

            Assert.Equal(expected.GetJsonPropValue("ErrorCode"), actual.GetJsonPropValue("ErrorCode"));
            Assert.Equal(expected.GetJsonPropValue("ErrorMessage"), actual.GetJsonPropValue("ErrorMessage"));
        }

        [Fact]
        public async Task MediateInFlow_ValidInquiryRest_Success_NonProxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderInquiryRestSuccess.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderInquiryRestSuccess.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "inquiry");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", null);
            DispatcherMessage.SetExtraValue("HttpStatusCode", null);
            DispatcherMessage.SetExtraValue("IsSoap", false);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var expected = inputTest.RequestBody.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(expected.GetJsonPropValue("TotalBalance"), actual.GetJsonPropValue("TotalBalance"));
            Assert.Equal(expected.GetJsonPropValue("AvailableBalance"), actual.GetJsonPropValue("AvailableBalance"));
            Assert.Equal(expected.GetJsonPropValue("AccountStatus"), actual.GetJsonPropValue("AccountStatus"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].PersonType"), actual.GetJsonPropValue("Persons[0].PersonType"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].PersonCode"), actual.GetJsonPropValue("Persons[0].PersonCode"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].FirstName"), actual.GetJsonPropValue("Persons[0].FirstName"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].LastName"), actual.GetJsonPropValue("Persons[0].LastName"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].OwnerPercent"), actual.GetJsonPropValue("Persons[0].OwnerPercent"));
        }

        [Fact]
        public async Task MediateInFlow_ValidInquiryRest_Success_Proxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderInquiryRestSuccess.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderInquiryRestSuccess.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "inquiry");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("HttpStatusCode", "OK");
            DispatcherMessage.SetExtraValue("IsSoap", false);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", null);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var expected = inputTest.RequestBody.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(expected.GetJsonPropValue("TotalBalance"), actual.GetJsonPropValue("TotalBalance"));
            Assert.Equal(expected.GetJsonPropValue("AvailableBalance"), actual.GetJsonPropValue("AvailableBalance"));
            Assert.Equal(expected.GetJsonPropValue("AccountStatus"), actual.GetJsonPropValue("AccountStatus"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].PersonType"), actual.GetJsonPropValue("Persons[0].PersonType"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].PersonCode"), actual.GetJsonPropValue("Persons[0].PersonCode"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].FirstName"), actual.GetJsonPropValue("Persons[0].FirstName"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].LastName"), actual.GetJsonPropValue("Persons[0].LastName"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].OwnerPercent"), actual.GetJsonPropValue("Persons[0].OwnerPercent"));
        }

        [Fact]
        public async Task MediateInFlow_ValidInquiryRest_Failed_Proxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderInquiryRestFailed.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderInquiryRestFailed.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "inquiry");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("HttpStatusCode", "BadRequest");
            DispatcherMessage.SetExtraValue("IsSoap", false);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", null);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("application/json", DispatcherMessage.ContentType);

            var expected = inputTest.RequestBody.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(expected.GetJsonPropValue("ErrorCode"), actual.GetJsonPropValue("ErrorCode"));
            Assert.Equal(expected.GetJsonPropValue("ErrorMessage"), actual.GetJsonPropValue("ErrorMessage"));
        }


        [Fact]
        public async Task MediateInFlow_ValidInquirySoap_Success_NonProxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderInquirySoapSuccess.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderInquirySoapSuccess.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "inquiry");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", null);
            DispatcherMessage.SetExtraValue("HttpStatusCode", null);
            DispatcherMessage.SetExtraValue("IsSoap", true);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("text/xml", DispatcherMessage.ContentType);

            var expected = inputTest.RequestBody.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.LoadXml().Value.ToJobject();

            Assert.Equal(expected.GetJsonPropValue("TotalBalance"), actual.GetJsonPropValue("TotalBalance"));
            Assert.Equal(expected.GetJsonPropValue("AvailableBalance"), actual.GetJsonPropValue("AvailableBalance"));
            Assert.Equal(expected.GetJsonPropValue("AccountStatus"), actual.GetJsonPropValue("AccountStatus"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].PersonType"), actual.GetJsonPropValue("Persons[0].PersonType"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].PersonCode"), actual.GetJsonPropValue("Persons[0].PersonCode"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].FirstName"), actual.GetJsonPropValue("Persons[0].FirstName"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].LastName"), actual.GetJsonPropValue("Persons[0].LastName"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].OwnerPercent"), actual.GetJsonPropValue("Persons[0].OwnerPercent"));
        }

        [Fact]
        public async Task MediateInFlow_ValidInquirySoap_Success_Proxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderInquirySoapSuccess.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderInquirySoapSuccess.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "inquiry");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("HttpStatusCode", "OK");
            DispatcherMessage.SetExtraValue("IsSoap", true);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", null);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("text/xml", DispatcherMessage.ContentType);

            var expected = inputTest.RequestBody.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.LoadXml().Value.ToJobject();

            Assert.Equal(expected.GetJsonPropValue("TotalBalance"), actual.GetJsonPropValue("TotalBalance"));
            Assert.Equal(expected.GetJsonPropValue("AvailableBalance"), actual.GetJsonPropValue("AvailableBalance"));
            Assert.Equal(expected.GetJsonPropValue("AccountStatus"), actual.GetJsonPropValue("AccountStatus"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].PersonType"), actual.GetJsonPropValue("Persons[0].PersonType"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].PersonCode"), actual.GetJsonPropValue("Persons[0].PersonCode"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].FirstName"), actual.GetJsonPropValue("Persons[0].FirstName"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].LastName"), actual.GetJsonPropValue("Persons[0].LastName"));
            Assert.Equal(expected.GetJsonPropValue("Persons[0].OwnerPercent"), actual.GetJsonPropValue("Persons[0].OwnerPercent"));
        }

        [Fact]
        public async Task MediateInFlow_ValidInquirySoap_Failed_Proxy()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderInquirySoapFailed.InFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderInquirySoapFailed.InFlowValidData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.SIAGH.INITORDER", inputTest.ExtraData.FirstOrDefault().ToString());
            DispatcherMessage.SetExtraValue("ApiName", "inquiry");
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.CALLESBV2", inputTest.RequestBody);
            DispatcherMessage.SetExtraValue("HttpStatusCode", "BadRequest");
            DispatcherMessage.SetExtraValue("IsSoap", true);
            DispatcherMessage.SetExtraValue("IsPod", false);
            DispatcherMessage.SetExtraValue($"REQUEST-MEDIATOR.SIAGH.CALCULATERESULT", null);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("text/xml", DispatcherMessage.ContentType);

            var expected = inputTest.RequestBody.LoadXml().Value.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.LoadXml().Value.ToJobject();

            Assert.Equal(expected.GetJsonPropValue("ErrorCode"), actual.GetJsonPropValue("ErrorCode"));
            Assert.Equal(expected.GetJsonPropValue("ErrorMessage"), actual.GetJsonPropValue("ErrorMessage"));
        }

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions["Ex-InitOrder-SiaghUseEncryption"] = "false";
            DispatcherMessage.ApiOptions["ExAhkamBankName"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Ex-InitOrder-SiaghAESKey"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.MediatorNamespaces[0] = "MEDIATOR.SIAGH.CALCULATERESULT";
        }

        #endregion
    }
}
