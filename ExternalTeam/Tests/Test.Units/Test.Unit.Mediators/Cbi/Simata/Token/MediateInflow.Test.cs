using Xunit;
using Newtonsoft.Json;
using FluentAssertions;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Safteh.Token.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Test.Unit.Mediators.Cbi.Simata.Token.Mocks;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.Simata.Token.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Simata.Token.Builders.ResultModelBuilder;

namespace Test.Unit.Mediators.Cbi.Simata.Token
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Safteh.Token.Mediator>
    {
        #region Field

        IBackendCacheService _cacheService;

        #endregion

        #region Constructor

        public MediateInFlow()
        {
            _cacheService = new MockBackendServiceToken();
        }

        #endregion


        [Fact]
        public async Task MediateInFlow_NullCacheTokenRequest_Success()
        {
            AddApiOptions(DispatcherMessage);
            DispatcherMessage.StaticValues["TotalCacheProgressTimeOut"] = "2";
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
        }

        [Fact]
        public async Task MediateInFlow_FullCacheToken_PureRequest_Success()
        {
            AddApiOptions(DispatcherMessage);
            DispatcherMessage.StaticValues["TotalCacheProgressTimeOut"] = "2";

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, _cacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = ResultDataModelBuilder.CreateSuccessResult(RedisTokenModelBuilder.ValidModel);

            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
        }

        [Fact]
        public async Task MediateInFlow_FullCacheToken_ImpureRequest_Success()
        {
            AddApiOptions(DispatcherMessage);
            DispatcherMessage.StaticValues["TotalCacheProgressTimeOut"] = "2";
            DispatcherMessage.MediatorNamespaces = new List<string> { "MEDIATOR.EX.SAFTEH.TOKEN", "MEDIATOR.EX.SAFTEH.MYPROMISSORYINQUERY" };
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, _cacheService);

            var token = DispatcherMessage.GetExtraValue<string>("SaftehToken");
            Assert.NotNull(token);
        }

        #region Private Method

        private void AddApiOptions(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ApiOptions.Add("SaftehTerminalId", SystemSettings.RequestManagerOptions.MediatorOptions["SaftehTerminalId"]);
            dispatcherMessage.ApiOptions.Add("SaftehUserName", SystemSettings.RequestManagerOptions.MediatorOptions["SaftehUserName"]);
            dispatcherMessage.ApiOptions.Add("SaftehPassword", SystemSettings.RequestManagerOptions.MediatorOptions["SaftehPassword"]);
        }

        #endregion
    }
}

