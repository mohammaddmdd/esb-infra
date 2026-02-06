using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Mediators.Pod.PodDgt.InquiryDebit.Builders.RequestModelBuilder;
using Type = Test.Unit.Mediators.Pod.PodDgt.InquiryDebit.Builders.RequestModelBuilder.Type;

namespace Test.Unit.Mediators.Pod.PodDgt.InquiryDebit
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodDgt.InquiryDebit.Mediator>
    {
        [Theory]
        [MemberData(nameof(Mobile.InvalidModel), MemberType = typeof(Mobile))]
        public async Task MediateInFlow_GenerateInvalidMobile_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(Type.InvalidModel), MemberType = typeof(Type))]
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
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.StaticValues["ScProductIdInquiryDebit"] = RandomGenerator.StringMaker.GetNumeric(5);
            DispatcherMessage.StaticValues["PodDgtTokenIssuer"] = "1";
            DispatcherMessage.ApiOptions["PodDgtTeleKishScApiKey"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodDgtTeleKishScApiKey"];
            DispatcherMessage.ApiOptions["PodDgtToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodDgtToken"];

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.UrlEncodeParams);
            Assert.Contains("_token_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains("_token_issuer_", DispatcherMessage.RequestHeaders.Keys);
            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
        }
    }
}
