using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Xunit;
using Newtonsoft.Json;
using Test.Unit.Shared.Helpers;
using Test.Unit.Mediators.Cbi.Mana.CardInquiry.Builders.ResponseModelBuilder;
using Mediator.Ex.Mana.CardInquiry.Models;
using Test.Unit.Mediators.Cbi.Mana.CardInquiry.Models;
using System.Linq;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Mana.CardInquiry
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.Mana.CardInquiry.Mediator>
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
        public async Task MediateOutFlow_ManaSuccessResponseModel_SuccessResult()
        {
            var strResponse = @"";
            FillOptionsData();
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.SuccessModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(1);
            var expectedResultData = ResultTest.Set(successMessage, _responseModelBuilder.SuccessModel);

            var result = ObjectComparer.Compare(actual, expectedResultData);

            Assert.Empty(result);
        }

        [Fact]
        public async Task MediateOutFlow_ManaInvalidPanResponseModel_FailedResult()
        {
            var strResponse = @"";
            FillOptionsData();
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.FailedInvalidPanModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var inputProps = new Dictionary<string, string>
                     {
                        { "trace" , "Trace" },
                        { "encCardInfo.pan" , "Pan" }
                     };
            var errorMessage = await RequestManager.GetResultMessageByRsCode(0);

            var errorItems = (await Task.WhenAll(_responseModelBuilder.FailedInvalidPanModel.FailedResult.Select(e => ErrorItemBuilder.ConvertToErrorItem(RequestManager, DispatcherMessage, inputProps, e)))).ToList();
            var expectedResultData = ResultTest.Set(errorMessage, errorItems: errorItems);

            var result = ObjectComparer.Compare(actual, expectedResultData);

            Assert.Empty(result);
        }

        [Fact]
        public async Task MediateOutFlow_ManaInvalidPersonResponseModel_FailedResult()
        {
            var strResponse = @"";
            FillOptionsData();
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.FailedInvalidPersonModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var inputProps = new Dictionary<string, string>
                     {
                        { "trace" , "Trace" },
                        { "encCardInfo.pan" , "Pan" }
                     };
            var errorMessage = await RequestManager.GetResultMessageByRsCode(0);

            var errorItems = (await Task.WhenAll(_responseModelBuilder.FailedInvalidPersonModel.FailedResult.Select(e => ErrorItemBuilder.ConvertToErrorItem(RequestManager, DispatcherMessage, inputProps, e)))).ToList();
            var expectedResultData = ResultTest.Set(errorMessage, errorItems: errorItems);

            var result = ObjectComparer.Compare(actual, expectedResultData);

            Assert.Empty(result);
        }

        [Fact]
        public async Task MediateOutFlow_ManaInvalidSignatureResponseModel_FailedResult()
        {
            var strResponse = @"";
            FillOptionsData();
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.FailedInvalidSignatureModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var inputProps = new Dictionary<string, string>
                     {
                        { "trace" , "Trace" },
                        { "encCardInfo.pan" , "Pan" }
                     };
            var errorMessage = await RequestManager.GetResultMessageByRsCode(815);

            var errorItems = (await Task.WhenAll(_responseModelBuilder.FailedInvalidSignatureModel.FailedResult.Select(e => ErrorItemBuilder.ConvertToErrorItem(RequestManager, DispatcherMessage, inputProps, e)))).ToList();
            var expectedResultData = ResultTest.Set(errorMessage, errorItems: errorItems);

            var result = ObjectComparer.Compare(actual, expectedResultData);

            Assert.Empty(result);
        }

        [Fact]
        public async Task MediateOutFlow_ManaInvalidTraceAndPanResponseModel_FailedResult()
        {
            var strResponse = @"";
            FillOptionsData();
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.FailedInvalidTraceAndPanModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var inputProps = new Dictionary<string, string>
                     {
                        { "trace" , "Trace" },
                        { "encCardInfo.pan" , "Pan" }
                     };
            var errorMessage = await RequestManager.GetResultMessageByRsCode(0);

            var errorItems = (await Task.WhenAll(_responseModelBuilder.FailedInvalidTraceAndPanModel.FailedResult.Select(e => ErrorItemBuilder.ConvertToErrorItem(RequestManager, DispatcherMessage, inputProps, e)))).ToList();
            var expectedResultData = ResultTest.Set(errorMessage, errorItems: errorItems);

            var result = ObjectComparer.Compare(actual, expectedResultData);

            Assert.Empty(result);
        }

        [Fact]
        public async Task MediateOutFlow_ManaInvalidTraceResponseModel_FailedResult()
        {
            var strResponse = @"";
            FillOptionsData();
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _responseModelBuilder.FailedInvalidTraceModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var inputProps = new Dictionary<string, string>
                     {
                        { "trace" , "Trace" },
                        { "encCardInfo.pan" , "Pan" }
                     };
            var errorMessage = await RequestManager.GetResultMessageByRsCode(0);

            var errorItems = (await Task.WhenAll(_responseModelBuilder.FailedInvalidTraceModel.FailedResult.Select(e => ErrorItemBuilder.ConvertToErrorItem(RequestManager, DispatcherMessage, inputProps, e)))).ToList();
            var expectedResultData = ResultTest.Set(errorMessage, errorItems: errorItems);

            var result = ObjectComparer.Compare(actual, expectedResultData);

            Assert.Empty(result);
        }
        

        #region PrivateMethods       

        private void FillOptionsData()
        {           
            DispatcherMessage.StaticValues["Ex-CardInquiry-NahabInvalidCodes"] = "INVALID_PERSON";
        }

        #endregion
    }
}
