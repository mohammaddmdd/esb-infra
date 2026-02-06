using Digital.Test.Unit.Shared.Generators;
using Digital.Test.Unit.Shared.Helpers;
using Digital.Test.Unit.Shared.Resources;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using Digital.Test.Unit.Infrastructure;
using System.Web;
using Digital.Test.Unit.Mediators.Pod.Notinou.TrafficRelle.Models;
using Digital.Test.Unit.Mediators.Pod.Notinou.TrafficRelle.Shared;
using System.Collections.Specialized;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.TrafficRelle
{
    public class MediateInFlow : MediatorInitializer<Mediator.Dgt.PodNotinou.TrafficRelle.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_SuccessRequest_Success()
        {
            SetApiOptions();
            DispatcherMessage.RequestResponse.QueryString = HttpUtility.ParseQueryString(ConstVariables.SuccessQueryString);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, OutputRequestTest.Create(InputRequestTest.Create((NameValueCollection)DispatcherMessage.RequestResponse.QueryString)));
            Assert.Equal(0,DispatcherMessage.MediatorIndex);
        }

        [Fact]
        public async Task MediateInFlow_UnSuccessRequest_SkipMediator()
        {
            SetApiOptions();
            DispatcherMessage.RequestResponse.QueryString = HttpUtility.ParseQueryString(ConstVariables.SkipMediatorQueryString);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(ValidTestData.HttpMethodGet.ToLower(), DispatcherMessage.HttpMethod.ToString().ToLower());
            Assert.Empty(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.Equal(1, DispatcherMessage.MediatorIndex);
        }

        [Fact]
        public async Task MediateInFlow_InvalidTo_Failed()
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.RequestResponse.QueryString = HttpUtility.ParseQueryString(ConstVariables.InvalidPropertyToQueryString);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateInFlow_InvalidFrom_Failed()
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.RequestResponse.QueryString = HttpUtility.ParseQueryString(ConstVariables.InvalidPropertyFromQueryString);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateInFlow_InvalidText_Failed()
        {
            try
            {
                SetApiOptions();
                DispatcherMessage.RequestResponse.QueryString = HttpUtility.ParseQueryString(ConstVariables.InvalidPropertyTextQueryString);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        #region private methods
        private void SetApiOptions()
        {
            DispatcherMessage.ApiOptions["Dgt-PodNotinouTrafficRelle-RelleMapDictionary"] = new Dictionary<string, List<RelleMapTest>>()
            {
                { "09122000000",
                    new List<RelleMapTest>
                    {
                        new RelleMapTest { Name = "KashfTaghalob", Url = "www.Kt.com" } ,
                        new RelleMapTest { Name = "Talk", Url = "www.Talk.com" } ,
                        new RelleMapTest { Name = "Wepod", Url = "www.Wepod.com" }
                    }
                },
                { "09123000000",
                    new List<RelleMapTest>
                    {
                        new RelleMapTest { Name = "KashfTaghalob", Url = "www.Kt.com" } ,
                        new RelleMapTest { Name = "Talk", Url = "www.Talk.com" }
                    }
                }

            }.ToJson();

            DispatcherMessage.EndPointModel.EndPointUri = "www.Kt.com";
        }
        #endregion
    }
}
