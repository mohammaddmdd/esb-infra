using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cms.IssuePin.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cms.IssuePin.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cms.IssuePin.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.IssuePin
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Cms.IssuePin.Mediator>
    {
        [Theory]
        [MemberData(nameof(CardNumber.InFlowInvalidData), MemberType = typeof(CardNumber))]
        public async Task MediateInFlow_InvalidCardNumber_ThrowsException(InputTest inputTest)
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
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(PinType.InFlowInvalidData), MemberType = typeof(PinType))]
        public async Task MediateInFlow_InvalidPinType_ThrowsException(InputTest inputTest)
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
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                }
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            DispatcherMessage.ApiOptions.Add(Consts.CmsUsername, RandomGenerator.StringMaker.Get());
            DispatcherMessage.ApiOptions.Add(Consts.CmsPassword, RandomGenerator.StringMaker.Get());
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var queryStrings = DispatcherMessage.EndPointModel.QueryStrings;
            Assert.True(queryStrings.Count == 6);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CardNumber"), queryStrings["cardPAN"]);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PinType"), queryStrings["pinType"]);
            Assert.Equal(Consts.OutputContentType, DispatcherMessage.ContentType);
        }
    }
}
