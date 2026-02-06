using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Edgham.Tosan.PinValidation.ValidatePin.Builders;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Edgham.Tosan.PinValidation.ValidatePin
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Edgham.TosanValidatePin.Mediator>
    {
        #region PrivateFields

        private readonly ResponseModelBuilder _responseModelBuilder;
        private readonly ResponseStatusCodeBuilder _responseStatusCodeBuilder;


        #endregion

        #region Constructors

        public MediateOutFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilder();
            _responseStatusCodeBuilder = new ResponseStatusCodeBuilder();
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_TosanSuccessResponseModel_SuccessResult()
        {
            _responseStatusCodeBuilder.BuildTosanSuccessStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildTosanSuccessResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_TosanInvalidPinFailedResponseModel_InvalidPin()
        {
            _responseStatusCodeBuilder.BuildTosanFailedStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildInvalidPinFailedResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.WrongPassword.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_TosanInvalidPinBlockFailedResponseModel_InvalidPinBlock()
        {
            _responseStatusCodeBuilder.BuildTosanFailedStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildInvalidPinBlockFailedResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.PinBlockInvalid.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }
    }
}
