using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Edgham.Ghavamin.Card.ChangeGhavaminPin1Card.Builders;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Edgham.Ghavamin.Card.ChangeGhavaminPin1Card
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Edgham.ChangeGhavaminPin1Card.Mediator>
    {
        #region PrivateFields

        private readonly ResponseModelBuilder _responseModelBuilder;

        #endregion

        #region Constructors

        public MediateOutFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilder();
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_GhavaminSuccessResponseModel_SuccessResult()
        {

            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildGhavaminSuccessResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_GhavaminPinMatchFailedResponseModel_WrongPassword()
        {

            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildPinMatchFailedResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.WrongPassword.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateOutFlow_GhavaminInvalidCardFailedResponseModel_CardNotFound()
        {

            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildInvalidCardFailedResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

            Assert.Equal(RsCodeResource.CardNotFound.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }
    }
}
