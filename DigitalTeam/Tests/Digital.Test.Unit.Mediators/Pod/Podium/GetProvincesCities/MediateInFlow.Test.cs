using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.GetProvincesCities.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.GetProvincesCities.Builders.RequestModelBuilder.ExceptionsProperties;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GetProvincesCities
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.Podium.GetProvincesCities.Mediator>
    {

        #region Private Methods

        private void SetApiConfigs()
        {
            DispatcherMessage.ApiOptions["Dgt-PodPodiumGetProvincesCities-ScProductId"] = RandomGenerator.StringMaker.GetNumeric(5);
            DispatcherMessage.ApiOptions["Dgt-PodPodiumGetProvincesCities-ScApiKey"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Dgt-PodPodiumGetProvincesCities-TokenIssuer"] = RandomGenerator.StringMaker.GetNumeric(1);
            DispatcherMessage.ApiOptions["PodToken"] = RandomGenerator.StringMaker.Get();
        }

        #endregion

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiConfigs();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(ValidTestData.HttpMethodPost.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded, DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.RequestHeaders["_token_issuer_"][0], DispatcherMessage.ApiOptions["Dgt-PodPodiumGetProvincesCities-TokenIssuer"]);
            Assert.Equal(DispatcherMessage.RequestHeaders["_token_"][0], DispatcherMessage.ApiOptions["PodToken"]);

            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scProductId").Single().Value, DispatcherMessage.ApiOptions["Dgt-PodPodiumGetProvincesCities-ScProductId"]);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scApiKey").Single().Value, DispatcherMessage.ApiOptions["Dgt-PodPodiumGetProvincesCities-ScApiKey"]);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "country").Single().Value, BaseRequestModelBuilder.ValidModel.Country);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "state").Single().Value, BaseRequestModelBuilder.ValidModel.State);
        }

        [Theory]
        [MemberData(nameof(Country.InvalidModel), MemberType = typeof(Country))]
        public async Task MediateInFlow_GenerateInvalidCountry_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs();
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
        [MemberData(nameof(State.InvalidModel), MemberType = typeof(State))]
        public async Task MediateInFlow_GenerateInvalidState_ThrowsException(InputTest inputTest)
        {
            try
            {
                SetApiConfigs();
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
    }
}
