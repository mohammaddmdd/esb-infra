using ServiceBus.ApiGateway.BTM.Helpers;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Builders.RequestModelBuilders;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Builders.RequestModelBuilders.ExceptionProperties;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Models;
using Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew.Shared;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchGroupPayaDetailsNew
{
    public class MediateInFlow : MediatorInitializer<Mediator.In.Core.SearchGroupPayaDetails.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(BaseRequestModelBuilder.SuccessRequestModel.ToSafeJson());
            SetApiOptions();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.X_Www_Form_Urlencoded_Content.LoadXml();

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.Null(DispatcherMessage.UrlEncodeParams);
            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded.ToLower(), DispatcherMessage.ContentType);
            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.Username], actual.Elements("usecases").Select(x => x.Attribute("username").Value).Single());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.Password], actual.Elements("usecases").Select(x => x.Attribute("password").Value).Single());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.IP], actual.Elements("usecases").Select(x => x.Attribute("ip").Value).Single());
            Assert.Equal(DispatcherMessage.ApiOptions[Settings.CurrentBranch], actual.Elements("usecases").Select(x => x.Attribute("currentBranch").Value).Single());
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.AsyncTrackerId, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "asyncTrackerId").Select(x => x.Attribute("value")).Single().Value);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.FromTransactionDate, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "fromTXDate").Select(x => x.Attribute("value")).Single().Value);
            Assert.Equal(BaseRequestModelBuilder.SuccessRequestModel.ToTransactionDate, actual.Element("usecases").Element("usecase").Elements("parameter").Where(x => x.Attribute("key").Value == "toTXDate").Select(x => x.Attribute("value")).Single().Value);
            Assert.Equal(DispatcherMessage.X_Www_Form_Urlencoded_Content, OutputRequestTest.Create(BaseRequestModelBuilder.SuccessRequestModel,
                DispatcherMessage.ApiOptions[Settings.CurrentBranch], DispatcherMessage.ApiOptions[Settings.Username], DispatcherMessage.ApiOptions[Settings.Password], DispatcherMessage.ApiOptions[Settings.IP]));
        }

        [Theory]
        [MemberData(nameof(AsyncTrackerId.InvalidModel), MemberType = typeof(AsyncTrackerId))]
        public async Task MediateInFlow_GenerateInvalidAsyncTrackerId_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(FromTransactionDate.InvalidModel), MemberType = typeof(FromTransactionDate))]
        public async Task MediateInFlow_GenerateInvalidFromTransactionDate_ThrowsException(InputTest inputTest)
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
            }
        }

        [Theory]
        [MemberData(nameof(ToTransactionDate.InvalidModel), MemberType = typeof(ToTransactionDate))]
        public async Task MediateInFlow_GenerateInvalidToTransactionDate_ThrowsException(InputTest inputTest)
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
            }
        }

        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions[Settings.CurrentBranch] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.Username] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.Password] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[Settings.IP] = RandomGenerator.StringMaker.Get();
        }
    }
}