using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.GetProvinces.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.GetProvinces.Builders.RequestModelBuilder.ExceptionsProperties;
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

namespace Digital.Test.Unit.Mediators.Pod.Podium.GetProvinces
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.Podium.GetProvinces.Mediator>
    {

        #region Private Methods

        private void SetApiConfigs()
        {
            DispatcherMessage.ApiOptions["country"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Dgt-PodPodiumGetProvinces-ScProductId"] = RandomGenerator.StringMaker.GetNumeric(5);
            DispatcherMessage.ApiOptions["Dgt-PodPodiumGetProvinces-ScApiKey"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["Dgt-PodPodiumGetProvinces-TokenIssuer"] = RandomGenerator.StringMaker.GetNumeric(1);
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
            Assert.Equal(DispatcherMessage.RequestHeaders["_token_issuer_"][0], DispatcherMessage.ApiOptions["Dgt-PodPodiumGetProvinces-TokenIssuer"]);
            Assert.Equal(DispatcherMessage.RequestHeaders["_token_"][0], DispatcherMessage.ApiOptions["PodToken"]);

            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scProductId").Single().Value, DispatcherMessage.ApiOptions["Dgt-PodPodiumGetProvinces-ScProductId"]);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scApiKey").Single().Value, DispatcherMessage.ApiOptions["Dgt-PodPodiumGetProvinces-ScApiKey"]);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "country").Single().Value, BaseRequestModelBuilder.ValidModel.Country);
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
    }
}
