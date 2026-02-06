using Xunit;
using System;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Safteh.SettlementFinalize.Models;
using Mediator.Ex.Safteh.SettlementFinalize.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.Simata.SettlementFinalize.Models;
using Test.Unit.Mediators.Cbi.Simata.SettlementFinalize.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Cbi.Simata.SettlementFinalize
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.Safteh.SettlementFinalize.Mediator>
    {
        private readonly BaseResponseModelBuilder _baseResponseModelBuilder;

        #region Constructors

        public MediateOutFlowTest()
        {
            _baseResponseModelBuilder = new BaseResponseModelBuilder();
        }

        #endregion         

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _baseResponseModelBuilder.ValidModel.ToSafeJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(1);
            var expected = ResultTest.Create(successMessage, _baseResponseModelBuilder.ValidModel);

            Assert.Equal(SaftehConst.JsonContentType, DispatcherMessage.ContentType);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);

            var response = ObjectComparer.Compare(actual, expected);
            Assert.True(response.Count == 0);
        }

        [Fact]
        public async Task MediateOutFlow_InValidResponse_UnSuccess()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _baseResponseModelBuilder.InValidModel.ToSafeJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var message = await RequestManager.GetThirdPartyResultMessages("Simata", _baseResponseModelBuilder.InValidModel.ResCode.ToString());
            var expected = ResultTest.Create(message, _baseResponseModelBuilder.InValidModel);
            var result = ObjectComparer.Compare(actual, expected);
            Assert.Empty(result);                                                            
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }

        [Fact]
        public async Task MediateInFlow_GenerateInValidModel_NullReturnContent()
        {
            try
            {
                DispatcherMessage.EndPointResponse = _baseResponseModelBuilder.NullMultiSignedPdfModel.ToSafeJson();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.TheRequestedInformationWasNotFound.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Fact]
        public async Task MediateInFlow_GenerateInValidModel_NullEndPointResponse()
        {
            try
            {
                DispatcherMessage.EndPointResponse = "";
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.InvalidServerResponse.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }
    }
}
