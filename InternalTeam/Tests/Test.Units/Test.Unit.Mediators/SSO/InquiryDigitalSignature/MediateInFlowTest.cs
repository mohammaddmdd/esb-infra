using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.SSO.InquiryDigitalSignature.Builders.RequestModelBuilder;
using Test.Unit.Mediators.SSO.InquiryDigitalSignature.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.SSO.InquiryDigitalSignature.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.SSO.InquiryDigitalSignature
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.SSO.InquiryDigitalSignature.Mediator>
    {
        [Theory]
        [MemberData(nameof(RequestId.InFlowInvalidData), MemberType = typeof(RequestId))]
        public async Task MediateInFlow_GenerateInvalidDataRequestId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(TrackingCode.InFlowInvalidData), MemberType = typeof(TrackingCode))]
        public async Task MediateInFlow_GenerateInvalidDataTrackingCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception exception)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_EmptyOrNullAccessToken_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Equal(actual.ErrorList.Select(e => e.Code).FirstOrDefault(), RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt());
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>
            {
                ["accessToken"] = new[] { RandomGenerator.StringMaker.Get() }
            };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(Consts.ContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RequestId"), actual.GetJsonStrPropValue("request_id"));
            Assert.NotEmpty(actual.GetJsonStrPropValue("guid"));
            Assert.Equal(DispatcherMessage.Client.OrganizationCodes?.FirstOrDefault(), actual.GetJsonStrPropValue("guid").Split("-")?[0]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RequestId"), actual.GetJsonStrPropValue("guid").Split("-")?[2]);
            Assert.Equal(Consts.RequestType, actual.GetJsonStrPropValue("request_type").ToSafeInt());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TrackingCode"), actual.GetJsonStrPropValue("tracking_code"));
        }
    }
}
