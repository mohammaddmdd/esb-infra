using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Builders.ResponseModelBuilder;
using Newtonsoft.Json;
using Test.Unit.Shared.Helpers;
using Mediator.Pichak.IssuerInquiry;
using Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Pichak.IssuerInquiry.Mediator>
    {
        #region PrivateFields

        private readonly ResponseModelBuilder _responseModelBuilder;        
        private readonly ResponseHeaderAndStatusBuilder _responseHeaderAndStatusBuilder;

        #endregion

        #region Constructors

        public MediateOutFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilder();            
            _responseHeaderAndStatusBuilder = new ResponseHeaderAndStatusBuilder();
        }

        #endregion

        [Fact]
        public async Task MediateOutFlow_PichakSuccessResponseModel_SuccessResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            _responseHeaderAndStatusBuilder.BuildPichakSuccessResponseHeaderAndStatus(DispatcherMessage);
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var resultData = DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData");
            var actual = JsonConvert.DeserializeObject<PichakIssuerInquiryResult>(resultData);
            var successMessage = await RequestManager.GetResultMessageByRsCode(1);
            //var expected = ResultTest.CreateSuccess(successMessage, _responseModelBuilder.ValidModel, _responseHeaderAndStatusBuilder.RequestTraceId);
            var expected = ResultTest.CreateSuccess(_responseModelBuilder.ValidModel, _responseHeaderAndStatusBuilder.RequestTraceId);
            var ss = expected.ToJson().GetJsonStrPropValue("ResultData");
            //var result = ObjectComparer.Compare(actual, ss);            
            //Assert.True(result.Count == 0);
        }

        [Fact]
        public async Task MediateOutFlow_PichackFailedResponseModel_HasReturnedCheque()
        {
            _responseHeaderAndStatusBuilder.BuildPichakFailedResponseHeaderAndStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildPichackFailedResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<PichakIssuerInquiryResult>(DispatcherMessage.EndPointResponse);

            var rootMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.CustomerAccountHolderHasReturnedCheque.ToSafeInt());
            var expectedResultData = ResultTest.CreateFailed(rootMessage, _responseHeaderAndStatusBuilder.RequestTraceId);

            var result = ObjectComparer.Compare(actual, expectedResultData);

            //Assert.True(result.Count == 0);
        }

        [Fact]
        public async Task MediateOutFlow_PichackFailedValidationResponseModel_InvalidSubmittedData()
        {
            _responseHeaderAndStatusBuilder.BuildPichakFailedResponseHeaderAndStatus(DispatcherMessage);
            DispatcherMessage.EndPointResponse = _responseModelBuilder.BuildPichackFailedValidationResponse().ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<PichakIssuerInquiryResult>(DispatcherMessage.EndPointResponse);

            var rootMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SubmittedDataNotSetAccordingServiceDocument.ToSafeInt());
            var errorMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.WrongInputParameters.ToSafeInt());
            var expectedResultData = ResultTest.CreateFailed(rootMessage, errorMessage, _responseModelBuilder.BuildPichackFailedValidationResponse(), _responseHeaderAndStatusBuilder.RequestTraceId);

            var result = ObjectComparer.Compare(actual, expectedResultData);

            //Assert.True(result.Count == 0);
        }
    }
}
