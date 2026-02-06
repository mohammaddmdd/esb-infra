using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.Podium.GetProviderOptions.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.Podium.GetProviderOptions.Builders.RequestModelBuilder.ExceptionsProperties;
using Digital.Test.Unit.Mediators.Pod.Podium.GetProviderOptions.Shared;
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

namespace Digital.Test.Unit.Mediators.Pod.Podium.GetProviderOptions
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.Podium.GetProviderOptions.Mediator>
    {
        #region Private Methods

        private void SetApiConfigs()
        {
            DispatcherMessage.ApiOptions[ConstVariables.ScProductId] = RandomGenerator.StringMaker.GetNumeric(5);
            DispatcherMessage.ApiOptions[ConstVariables.ScApiKey] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.ValueTokenIssuer] = RandomGenerator.StringMaker.GetNumeric(1);
            DispatcherMessage.ApiOptions[ConstVariables.ValueToken] = RandomGenerator.StringMaker.Get();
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

            Assert.Equal(ValidTestData.HttpMethodPost, DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded, DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.RequestHeaders["_token_issuer_"][0], DispatcherMessage.ApiOptions[ConstVariables.ValueTokenIssuer]);
            Assert.Equal(DispatcherMessage.RequestHeaders["_token_"][0], DispatcherMessage.ApiOptions[ConstVariables.ValueToken]);
            Assert.Equal(DispatcherMessage.RequestHeaders["Content-Type"][0], ValidTestData.ContentType_XmlFormUrlEncoded);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scProductId").Single().Value, DispatcherMessage.ApiOptions[ConstVariables.ScProductId]);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "scApiKey").Single().Value, DispatcherMessage.ApiOptions[ConstVariables.ScApiKey]);
            Assert.Equal(DispatcherMessage.UrlEncodeParams.Where(a => a.Key == "orderId").Single().Value, BaseRequestModelBuilder.ValidModel.OrderId);
        }

        [Theory]
        [MemberData(nameof(OrderId.InvalidModel), MemberType = typeof(OrderId))]
        public async Task MediateInFlow_GenerateInvalidOrderId_ThrowsException(InputTest inputTest)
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
