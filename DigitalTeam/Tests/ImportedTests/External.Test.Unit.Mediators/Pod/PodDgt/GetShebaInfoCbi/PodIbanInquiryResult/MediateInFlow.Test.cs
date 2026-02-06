using Xunit;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Pod.PodDgt.GetShebaInfoCbi.PodIbanInquiryResult.Builders.ResultModels;
using Test.Unit.Mediators.Pod.PodDgt.GetShebaInfoCbi.PodIbanInquiryResult.Builders.ResponseModels;
using Mediator.Ex.Cbi.PodIbanInquiry.Result.Models;
using FluentAssertions;

namespace Test.Unit.Mediators.Pod.PodDgt.GetShebaInfoCbi.PodIbanInquiryResult
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Cbi.PodIbanInquiry.Result.Mediator>
    {
        #region PrivateFields

        private readonly ResponseModelBuilder _responseModelBuilder;
        private readonly ResultDataModelBuilder _resultDataModelBuilder;

        #endregion

        #region Constructors

        public MediateInFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilder();
            _resultDataModelBuilder = new ResultDataModelBuilder();

            DispatcherMessage.SetExtraValue("OriginalKey", RandomGenerator.StringMaker.Get());
        }

        #endregion

        [Fact]
        public async Task MediateInFlow_SuccessResponseModel_SuccessResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.DGT.PODDGT.GETSHEBAINFO", _responseModelBuilder.SuccessModel.ToJson());
            else
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.DGT.PODDGT.GETSHEBAINFO", strResponse);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);
            var expectedResultData = _resultDataModelBuilder.CreateSuccess(_responseModelBuilder.SuccessModel, DispatcherMessage.GetExtraValue<string>("OriginalKey"));

            actual.ResultData.Should().BeEquivalentTo(expectedResultData);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }

        [Fact]
        public async Task MediateInFlow_FailedResponseModel_FailedResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.DGT.PODDGT.GETSHEBAINFO", _responseModelBuilder.FailedModel.ToJson());
            else
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.DGT.PODDGT.GETSHEBAINFO", strResponse);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardResponse>(DispatcherMessage.EndPointResponse);

            Assert.NotEqual(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
        }        
    }
}
