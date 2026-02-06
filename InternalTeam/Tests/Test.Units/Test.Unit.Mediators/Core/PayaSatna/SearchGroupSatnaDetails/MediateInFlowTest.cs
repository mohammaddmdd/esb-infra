using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupSatnaDetails.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupSatnaDetails.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupSatnaDetails.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupSatnaDetails
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.In.Core.SearchGroupSatnaDetails.Mediator>
    {
        [Theory]
        [MemberData(nameof(FromTransactionDate.InvalidData), MemberType = typeof(FromTransactionDate))]
        public async Task MediateInFlow_InvalidFromTransactionDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception exception)
            {
                await InvalidDataAssertion(inputTest, exception);
            }
        }

        [Theory]
        [MemberData(nameof(ToTransactionDate.InvalidData), MemberType = typeof(ToTransactionDate))]
        public async Task MediateInFlow_InvalidToTransactionDate_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception exception)
            {
                await InvalidDataAssertion(inputTest, exception);
            }
        }

        [Theory]
        [MemberData(nameof(AsyncTrackerId.InvalidData), MemberType = typeof(AsyncTrackerId))]
        public async Task MediateInFlow_InvalidAsyncTrackerId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                Assert.True(false);
            }
            catch (Exception exception)
            {
                await InvalidDataAssertion(inputTest, exception);
            }
        }

        private async Task InvalidDataAssertion(InputTest inputTest, Exception exception)
        {
            await MockExceptionHandlerV07.HandleExceptionAsync(exception, DispatcherMessage, RequestManager);
            var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
            Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
            if (!string.IsNullOrEmpty(errorPath))
            {
                Assert.Contains(actual.ErrorList, error => error.ParamPath.Equals(errorPath));
            }
            Assert.NotEmpty(actual.ErrorList.Select(error => error.Code).Intersect(inputTest.RsCode));
        }

        [Fact]
        public async Task MediateInFlow_ValidData_Success()
        {
            var inputTest = BaseRequestModelBuilder.SuccessModel;
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { "CoreHttpUsecaseRunnerUsername", RandomGenerator.StringMaker.Get() },
                { "CoreHttpUsecaseRunnerPassword", RandomGenerator.StringMaker.Get() },
                { "CoreHttpUsecaseRunnerIP", RandomGenerator.StringMaker.Get() },
                { "CoreHttpUsecaseRunnerCurrentBranch", RandomGenerator.StringMaker.GetNumeric(3) }
            };

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.X_Www_Form_Urlencoded_Content);
            var actual = await DispatcherMessage.X_Www_Form_Urlencoded_Content.XmlDeserialize<OutputRequestModelTest>();
            var expected = inputTest.RequestBody.JsonDeserialize<InputRequestModelTest>();

            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"], actual.Usecases.Username);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"], actual.Usecases.Password);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"], actual.Usecases.Ip);
            Assert.Equal(DispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"], actual.Usecases.CurrentBranch);
            Assert.Equal(expected.FromTransactionDate, actual.Usecases.Usecase.Parameter.Single(p => p.Key == "requestFromDate").Value);
            Assert.Equal(expected.ToTransactionDate, actual.Usecases.Usecase.Parameter.Single(p => p.Key == "requestToDate").Value);
            Assert.Equal(expected.AsyncTrackerId, actual.Usecases.Usecase.Parameter.Single(p => p.Key == "asyncTrackerId").Value);

            Assert.Equal("application/x-www-form-urlencoded", DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
        }
    }
}
