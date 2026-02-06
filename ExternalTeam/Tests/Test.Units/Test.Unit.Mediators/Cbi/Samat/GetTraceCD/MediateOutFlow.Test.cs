using Test.Unit.Infrastructure;
using Xunit;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;
using Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Builders.ResponseModels;
using Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Shared;

namespace Test.Unit.Mediators.Cbi.Samat.GetTraceCD
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Samat.GetTraceCD.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;
        private readonly ResponseModelBuilderFailed _responseModelBuilderFailed;

        public MediateOutFlow()
        {
            FillOptionsData();
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
            _responseModelBuilderFailed = new ResponseModelBuilderFailed();
        }

        [Fact]
        public async Task MediateOutFlow_FailedResponse_FailedNewResult()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderFailed.OutFlowInValidNewData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderFailed.OutFlowInValidNewData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.ApiOptions[SamatConsts.IsNew] = "true";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expectedString = inputTest.RequestBody;
            var expected = expectedString.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            var expectedJson = await expectedString.XmlDeserialize<NewEnvelope>();
            var expectedErrorList = expectedJson?.Body?.GetTashilat_TraceCDResponse?.GetTashilat_TraceCDResult?.Errors;
            var expectedEsbErrorList = expectedErrorList?.Error.Select(async er => await RequestManager.GetThirdPartyResultMessages("Samat", er.ErrorCd));

            foreach (var item in expectedEsbErrorList)
            {
                Assert.Equal(item.Result.RsCode.ToString(), actual.GetJsonPropValue("RsCode"));
            }

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ReturnValue"));
            Assert.Equal(!expected.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Equal(expected.GetXmlPropValue("ReturnValue"), actual.GetJsonPropValue("ResultData"));
            Assert.Equal(expected.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("EndPointResponse.HasError").ToBool());
        }

        [Fact]
        public async Task MediateOutFlow_FailedResponse_FailedOldResult()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderFailed.OutFlowInValidOldData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderFailed.OutFlowInValidOldData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.ApiOptions[SamatConsts.IsNew] = "false";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expectedString = inputTest.RequestBody;
            var expected = expectedString.LoadXml();

            var expectedJson = await expectedString.XmlDeserialize<OldEnvelope>();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            var expectedErrorList = expectedJson?.Body?.GetTraceCDResponse?.GetTraceCDResult?.Errors;
            var expectedEsbErrorList = expectedErrorList?.Error.Select(async er => await RequestManager.GetThirdPartyResultMessages("Samat", er.ErrorCd));

            foreach (var item in expectedEsbErrorList)
            {
                Assert.Contains(item.Result.RsCode.ToString(), actual.GetJsonPropValue("RsCode"));
            }

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ReturnValue"));
            Assert.Equal(!expected.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Equal(expected.GetXmlPropValue("ReturnValue"), actual.GetJsonPropValue("ResultData"));
            Assert.Equal(expected.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("EndPointResponse.HasError").ToBool());
        }

        [Fact]
        public async Task MediateOutFlow_SuccessfullResponse_SuccessfulNewResult()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderSuccess.OutFlowValidNewData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidNewData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.ApiOptions[SamatConsts.IsNew] = "true";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(!expected.GetXmlPropValue("HasError").ToBool(), string.IsNullOrWhiteSpace(actual.GetJsonPropValue("ErrorList")));
            Assert.Equal(!expected.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Equal(expected.GetXmlPropValue("ReturnValue"), actual.GetJsonPropValue("ResultData"));
            Assert.Equal(expected.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("EndPointResponse.HasError").ToBool());
        }

        [Fact]
        public async Task MediateOutFlow_SuccessfullResponse_SuccessfulOldResult()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderSuccess.OutFlowValidOldData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidOldData.RequestBody;

            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.ApiOptions[SamatConsts.IsNew] = "false";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(!expected.GetXmlPropValue("HasError").ToBool(), string.IsNullOrWhiteSpace(actual.GetJsonPropValue("ErrorList")));
            Assert.Equal(!expected.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Equal(expected.GetXmlPropValue("ReturnValue"), actual.GetJsonPropValue("ResultData"));
            Assert.Equal(expected.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("EndPointResponse.HasError").ToBool());

        }

        [Fact]
        public async Task MediateOutFlow_FailedResponse_IsPure_New()
        {
            var strResponse = @"";
            DispatcherMessage.RequestHeaders.Add("IsPure", new string[] { "true" });

            var inputTest = _responseModelBuilderFailed.OutFlowInValidNewData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderFailed.OutFlowInValidNewData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.ApiOptions[SamatConsts.IsNew] = "true";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expectedString = inputTest.RequestBody;
            var expected = expectedString.LoadXml();

            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(expected.GetXmlPropValue("ReturnValue"), actual.GetJsonPropValue("ResultData"));
            Assert.Equal(expected.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("HasError").ToBool());

            var expectedJson = await expectedString.XmlDeserialize<NewEnvelope>();
            var expectedErrorList = expectedJson?.Body?.GetTashilat_TraceCDResponse?.GetTashilat_TraceCDResult?.Errors;
            var expectedEsbErrorList = expectedErrorList?.Error.Select(er => er.ErrorCd);

            foreach (var item in expectedEsbErrorList)
            {
                Assert.Contains(item, actual.GetJsonPropValue("Errors.Error"));
            }
        }

        [Fact]
        public async Task MediateOutFlow_FailedResponse_IsPure_Old()
        {
            var strResponse = @"";
            DispatcherMessage.RequestHeaders.Add("IsPure", new string[] { "true" });

            var inputTest = _responseModelBuilderFailed.OutFlowInValidOldData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderFailed.OutFlowInValidOldData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.ApiOptions[SamatConsts.IsNew] = "false";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expectedString = inputTest.RequestBody;
            var expected = expectedString.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal(expected.GetXmlPropValue("ReturnValue"), actual.GetJsonPropValue("ResultData"));
            Assert.Equal(expected.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("HasError").ToBool());

            var expectedJson = await expectedString.XmlDeserialize<OldEnvelope>();
            var expectedErrorList = expectedJson?.Body?.GetTraceCDResponse?.GetTraceCDResult?.Errors;
            var expectedEsbErrorList = expectedErrorList?.Error.Select(er => er.ErrorCd);

            foreach (var item in expectedEsbErrorList)
            {
                Assert.Contains(item, actual.GetJsonPropValue("Errors.Error"));
            }
        }

        [Fact]
        public async Task MediateOutFlow_SuccessfullResponse_IsPure_New()
        {
            var strResponse = @"";
            DispatcherMessage.RequestHeaders.Add("IsPure", new string[] { "true" });

            var inputTest = _responseModelBuilderSuccess.OutFlowValidNewData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidNewData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.ApiOptions[SamatConsts.IsNew] = "true";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(!expected.GetXmlPropValue("HasError").ToBool(), string.IsNullOrWhiteSpace(actual.GetJsonPropValue("ErrorList")));
            Assert.Equal(!expected.GetXmlPropValue("HasError").ToBool(), !actual.GetJsonPropValue("HasError").ToBool());
            Assert.Equal(expected.GetXmlPropValue("ReturnValue"), actual.GetJsonPropValue("ReturnValue"));
            Assert.Equal(expected.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("HasError").ToBool());
        }

        [Fact]
        public async Task MediateOutFlow_SuccessfullResponse_IsPure_Old()
        {
            var strResponse = @"";
            DispatcherMessage.RequestHeaders.Add("IsPure", new string[] { "true" });
            var inputTest = _responseModelBuilderSuccess.OutFlowValidOldData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidOldData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            DispatcherMessage.ApiOptions[SamatConsts.IsNew] = "false";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(!expected.GetXmlPropValue("HasError").ToBool(), string.IsNullOrWhiteSpace(actual.GetJsonPropValue("ErrorList")));
            Assert.Equal(!expected.GetXmlPropValue("HasError").ToBool(), !actual.GetJsonPropValue("HasError").ToBool());
            Assert.Equal(expected.GetXmlPropValue("ReturnValue"), actual.GetJsonPropValue("ReturnValue"));
            Assert.Equal(expected.GetXmlPropValue("HasError").ToBool(), actual.GetJsonPropValue("HasError").ToBool());
        }

        #region PrivateMethods
        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions[SamatConsts.SamatUsername] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[SamatConsts.SamatPassword] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.StaticValues.Add(SamatConsts.GetTraceCDSoapAction, SamatConsts.SoapActionValue);
        }

        #endregion
    }
}
