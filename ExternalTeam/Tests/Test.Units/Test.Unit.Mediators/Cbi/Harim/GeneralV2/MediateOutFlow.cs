using Xunit;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Harim.General.v2.Shares;
using Test.Unit.Mediators.Cbi.Harim.GeneralV2.Models;
using Test.Unit.Mediators.Cbi.Harim.GeneralV2.Shares;
using Test.Unit.Mediators.Cbi.Harim.GeneralV2.Builders.ResponseModel;

namespace Test.Unit.Mediators.Cbi.Harim.GeneralV2
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Harim.General.v2.Mediator>
    {

        private readonly BaseResponseModelBuilder _responseModelBuilder;

        public MediateOutFlow()
        {
            DispatcherMessage.MediatorNamespaces[DispatcherMessage.MediatorIndex] = "MEDIATOR.HARIM.GENERAL.V2";
            _responseModelBuilder = new BaseResponseModelBuilder();
        }
        [Fact]
        public async Task MediateOutFlow_EmptyEndpointResponse_UnsuccessResult()
        {
            DispatcherMessage.SetExtraValue(GenerateOtpConst.MethodType, MethodType.Acquiry);
            DispatcherMessage.EndPointResponse = String.Empty;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(((int)RsCodeType.UnknownError).ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
        }
        [Fact]
        public async Task MediateOutFlow_HarimResponseAcquiryUnsuccess_UnsuccessResult()
        {
            DispatcherMessage.SetExtraValue(GenerateOtpConst.MethodType, MethodType.Acquiry);
            DispatcherMessage.EndPointResponse = (new HarimResponseTest { status = ((int)HarimStatusType.Unsuccess).ToString() }).ToJson();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(((int)RsCodeType.UnknownError).ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("Rscode"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("MobileNumber"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("OtpTimeout"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("Otp"));
            Assert.Equal(HarimConst.JsonContentType, DispatcherMessage.ContentType);
            var responseExtra = DispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.HARIM.GENERAL.V2");
            Assert.NotEmpty(responseExtra);
            Assert.Equal("False", responseExtra.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(((int)RsCodeType.UnknownError).ToString(), responseExtra.GetJsonStrPropValue("Rscode"));
            Assert.Empty(responseExtra.GetJsonStrPropValue("MobileNumber"));
            Assert.Empty(responseExtra.GetJsonStrPropValue("OtpTimeout"));
            Assert.Empty(responseExtra.GetJsonStrPropValue("Otp"));
        }
        [Fact]
        public async Task MediateOutFlow_HarimResponseAcquirySuccess_SuccessResult()
        {
            DispatcherMessage.SetExtraValue(GenerateOtpConst.MethodType, MethodType.Acquiry);
            DispatcherMessage.EndPointResponse = (new HarimResponseTest { status = ((int)HarimStatusType.Success).ToString() }).ToJson();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal("True", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(((int)RsCodeType.SuccessResult).ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("Rscode"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("MobileNumber"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("OtpTimeout"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("Otp"));
            Assert.Equal(HarimConst.JsonContentType, DispatcherMessage.ContentType);
            var responseExtra = DispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.HARIM.GENERAL.V2");
            Assert.NotEmpty(responseExtra);
            Assert.Equal("True", responseExtra.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(((int)RsCodeType.SuccessResult).ToString(), responseExtra.GetJsonStrPropValue("Rscode"));
            Assert.Empty(responseExtra.GetJsonStrPropValue("MobileNumber"));
            Assert.Empty(responseExtra.GetJsonStrPropValue("OtpTimeout"));
            Assert.Empty(responseExtra.GetJsonStrPropValue("Otp"));
        }
        [Fact]
        public async Task MediateOutFlow_TosanResponseAcquiryUnsuccess_UnsuccessResult()
        {
            DispatcherMessage.SetExtraValue(GenerateOtpConst.MethodType, MethodType.Tosan);
            DispatcherMessage.EndPointResponse = (new HarimResponseTest { status = ((int)HarimStatusType.Unsuccess).ToString() }).ToJson();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(((int)RsCodeType.UnknownError).ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("Rscode"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("MobileNumber"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("OtpTimeout"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("Otp"));
            Assert.Equal(HarimConst.JsonContentType, DispatcherMessage.ContentType);
            var responseExtra = DispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.HARIM.GENERAL.V2");
            Assert.NotEmpty(responseExtra);
            Assert.Equal("False", responseExtra.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(((int)RsCodeType.UnknownError).ToString(), responseExtra.GetJsonStrPropValue("Rscode"));
            Assert.Empty(responseExtra.GetJsonStrPropValue("MobileNumber"));
            Assert.Empty(responseExtra.GetJsonStrPropValue("OtpTimeout"));
            Assert.Empty(responseExtra.GetJsonStrPropValue("Otp"));
        }
        [Fact]
        public async Task MediateOutFlow_TosanResponseAcquirySuccess_SuccessResult()
        {
            DispatcherMessage.SetExtraValue(GenerateOtpConst.MethodType, MethodType.Tosan);
            DispatcherMessage.EndPointResponse = (new HarimResponseTest { status = ((int)HarimStatusType.Success).ToString() }).ToJson();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal("True", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(((int)RsCodeType.SuccessResult).ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("Rscode"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("MobileNumber"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("OtpTimeout"));
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("Otp"));
            Assert.Equal(HarimConst.JsonContentType, DispatcherMessage.ContentType);
            var responseExtra = DispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.HARIM.GENERAL.V2");
            Assert.NotEmpty(responseExtra);
            Assert.Equal("True", responseExtra.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(((int)RsCodeType.SuccessResult).ToString(), responseExtra.GetJsonStrPropValue("Rscode"));
            Assert.Empty(responseExtra.GetJsonStrPropValue("MobileNumber"));
            Assert.Empty(responseExtra.GetJsonStrPropValue("OtpTimeout"));
            Assert.Empty(responseExtra.GetJsonStrPropValue("Otp"));
        }
        [Fact]
        public async Task MediateOutFlow_IssuarySuccess_SuccessResult()
        {
            var body = _responseModelBuilder.SuccessModel.RequestBody;
            DispatcherMessage.SetExtraValue(GenerateOtpConst.MethodType, MethodType.Issuary);
            DispatcherMessage.EndPointResponse = body;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal("True", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(((int)RsCodeType.SuccessResult).ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
            var expectedXml = body.LoadXml();
            var mobile = expectedXml.GetXmlPropValue("mobileNumber");
            var mobileNumber = mobile.Substring(0, 4) + "*****" + mobile.Substring(mobile.Length - 2, 2);
            Assert.Equal(mobileNumber, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("MobileNumber"));
            Assert.Equal(expectedXml.GetXmlPropValue("code"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("Otp"));
            Assert.Equal(expectedXml.GetXmlPropValue("dataValidUntilTimestamp"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("OtpTimeout"));
            Assert.Equal(HarimConst.JsonContentType, DispatcherMessage.ContentType);
            var responseExtra = DispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.HARIM.GENERAL.V2");
            Assert.NotEmpty(responseExtra);
            Assert.Equal("True", responseExtra.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(((int)RsCodeType.SuccessResult).ToString(), responseExtra.GetJsonStrPropValue("RsCode"));
            Assert.Equal(mobileNumber, responseExtra.GetJsonStrPropValue("MobileNumber"));
            Assert.Equal(expectedXml.GetXmlPropValue("code"), responseExtra.GetJsonStrPropValue("Otp"));
            Assert.Equal(expectedXml.GetXmlPropValue("dataValidUntilTimestamp"), responseExtra.GetJsonStrPropValue("OtpTimeout"));
        }
        [Fact]
        public async Task MediateOutFlow_IssuaryMobileNotConfirmedRsCode_UnsuccessResult()
        {
            var unsuccessModel = new BaseResponseModelBuilderUnsuccess(RsCodeResource.MobileNumberIsNotConfirmed.ToInt(),"MobileNotConfirmed", "MobileNumber").UnsuccessModel;
            DispatcherMessage.SetExtraValue(GenerateOtpConst.MethodType, MethodType.Issuary);
            DispatcherMessage.EndPointResponse = unsuccessModel.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(HarimConst.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(unsuccessModel.RsCode.First().ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
            var responseExtra = DispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.HARIM.GENERAL.V2");
            Assert.NotEmpty(responseExtra);
            Assert.Equal("False", responseExtra.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(unsuccessModel.RsCode.First().ToString(), responseExtra.GetJsonStrPropValue("RsCode"));
        }
        [Fact]
        public async Task MediateOutFlow_IssuaryBusinessExceptionRsCode_UnsuccessResult()
        {
            var unsuccessModel = new BaseResponseModelBuilderUnsuccess(RsCodeResource.PinValidationTypeIsStatic.ToInt(),"BusinessException", "PinValidationType").UnsuccessModel;
            DispatcherMessage.SetExtraValue(GenerateOtpConst.MethodType, MethodType.Issuary);
            DispatcherMessage.EndPointResponse = unsuccessModel.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(HarimConst.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(unsuccessModel.RsCode.First().ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
            var responseExtra = DispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.HARIM.GENERAL.V2");
            Assert.NotEmpty(responseExtra);
            Assert.Equal("False", responseExtra.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(unsuccessModel.RsCode.First().ToString(), responseExtra.GetJsonStrPropValue("RsCode"));
        }
        [Fact]
        public async Task MediateOutFlow_IssuaryOtherRsCode_UnsuccessResult()
        {
            var unsuccessModel = new BaseResponseModelBuilderUnsuccess(RsCodeResource.NotApproval.ToInt(), RandomGenerator.StringMaker.Get(), RandomGenerator.StringMaker.Get()).UnsuccessModel;
            DispatcherMessage.SetExtraValue(GenerateOtpConst.MethodType, MethodType.Issuary);
            DispatcherMessage.EndPointResponse = unsuccessModel.RequestBody;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal(HarimConst.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(unsuccessModel.RsCode.First().ToString(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
            var responseExtra = DispatcherMessage.GetExtraValue<string>($"RESPONSE-MEDIATOR.HARIM.GENERAL.V2");
            Assert.NotEmpty(responseExtra);
            Assert.Equal("False", responseExtra.GetJsonStrPropValue("IsSuccess"));
            Assert.Equal(unsuccessModel.RsCode.First().ToString(), responseExtra.GetJsonStrPropValue("RsCode"));
        }
    }
}
