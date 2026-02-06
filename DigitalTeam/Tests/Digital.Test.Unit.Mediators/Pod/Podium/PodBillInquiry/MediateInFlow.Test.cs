using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.PodBillInquiry.Builders.RequestModelBuilders;
using Digital.Test.Unit.Mediators.Pod.Podium.PodBillInquiry.Builders.RequestModelBuilders.Properties;
using Digital.Test.Unit.Mediators.Pod.Podium.PodBillInquiry.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.PodBillInquiry
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodDgt.PodBillInquiry.Mediator>
    {
        [Theory]
        [MemberData(nameof(Builders.RequestModelBuilders.Properties.Type.InvalidModel), MemberType = typeof(Builders.RequestModelBuilders.Properties.Type))]
        public async Task MediateInFlow_GenerateInvalidType_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        [Theory]
        [MemberData(nameof(Parameter.InvalidModel), MemberType = typeof(Parameter))]
        public async Task MediateInFlow_GenerateInvalidParameter_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {

            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetStaticAndApiValues();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("Authorization", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
        }

        [Theory]
        [MemberData(nameof(CarBillInquiry.InvalidModel), MemberType = typeof(CarBillInquiry))]
        public async Task MediateInFlow_Error_CarBillInquiry(InputTest inputTest)
        {

            try
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.StaticValues[ConstVariables.TotalApiProgressTimeOut] = RandomGenerator.IntegerMaker.Get().ToSafeString();
                SetStaticAndApiValues();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        private void SetStaticAndApiValues()
        {
            DispatcherMessage.ApiOptions["PodToken"] = RandomGenerator.StringMaker.GetNumeric(3);
            DispatcherMessage.ApiOptions["PodDgtScApiKey"] = RandomGenerator.StringMaker.GetNumeric(4);
            DispatcherMessage.StaticValues["ScProductIdToken"] = RandomGenerator.StringMaker.GetNumeric(3);
            DispatcherMessage.StaticValues["DrivingOffense"] = "DrivingOffense";
            DispatcherMessage.StaticValues["ScProductIdAsreDadeGetToken"] = RandomGenerator.StringMaker.GetNumeric(3);
            DispatcherMessage.StaticValues["PodDgtTokenIssuer"] = "1";
        }

    }
}