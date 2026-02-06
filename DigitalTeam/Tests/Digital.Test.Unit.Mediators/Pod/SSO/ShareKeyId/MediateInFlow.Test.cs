using Digital.Test.Unit.Infrastructure;
using Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Builders.RequestModelBuilder;
using Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Builders.RequestModelBuilder.ExceptionsProperties;
using Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Mocks;
using Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId.Shared;
using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Models;
using Digital.Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Digital.Test.Unit.Mediators.Pod.SSO.ShareKeyId
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.Pod.SSO.ShareKeyId.Mediator>
    {
        #region Private Fields

        private readonly IRequestManager _mockRequestManagerShareKeyId;

        #endregion

        #region Constructor

        public MediateInFlow()
        {
            _mockRequestManagerShareKeyId = new MockRequestManagerShareKeyId();
        }

        #endregion

        #region Private Methods

        private void SetApiConfigs()
        {
            DispatcherMessage.ApiOptions[ConstVariables.ValueAuthorization] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions[ConstVariables.ValueAcceptLanguage] = ConstVariables.FaLanguage;
        }

        #endregion

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessRequest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            SetApiConfigs();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, _mockRequestManagerShareKeyId, CacheService);
            var expectedValues = DispatcherMessage.UrlEncodeParams.Where(a => a.Key == ConstVariables.KeyUrlEncodeParam).Select(x => x.Value).ToList();

            Assert.Equal(ValidTestData.HttpMethodPut.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(ValidTestData.ContentType_XmlFormUrlEncoded.ToLower(), DispatcherMessage.ContentType.ToLower());
            Assert.Equal(DispatcherMessage.RequestHeaders[ConstVariables.KeyAuthorization][0], $"Bearer {DispatcherMessage.ApiOptions[ConstVariables.ValueAuthorization]}");
            Assert.Equal(DispatcherMessage.RequestHeaders[ConstVariables.KeyAcceptLanguage][0], DispatcherMessage.ApiOptions[ConstVariables.ValueAcceptLanguage]);
            Assert.Equal(DispatcherMessage.EndPointModel.EndPointUri, string.Format(ConstVariables.EndPointUri, BaseRequestModelBuilder.ValidModel.KeyId));
            Assert.Equal(expectedValues, BaseRequestModelBuilder.ValidModel.ClientIds);
        }

        [Theory]
        [MemberData(nameof(KeyId.InvalidModel), MemberType = typeof(KeyId))]
        public async Task MediateInFlow_GenerateInvalidKeyId_ThrowsException(InputTest inputTest)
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
        [MemberData(nameof(ClientId.InvalidModel), MemberType = typeof(ClientId))]
        public async Task MediateInFlow_GenerateInvalidClientId_ThrowsException(InputTest inputTest)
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
