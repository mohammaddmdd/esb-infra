using Xunit;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Samtak.GetShomarehAbzarPardakht.Models;
using Test.Unit.Mediators.Cbi.Samtak.GetShomarehAbzarPardakht.Models;
using Test.Unit.Mediators.Cbi.Samtak.GetShomarehAbzarPardakht.Builders.ResponseModelBuilder;
using System;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cbi.Samtak.GetShomarehAbzarPardakht
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.Samtak.GetShomarehAbzarPardakht.Mediator>
    {        
        private readonly BaseResponseModelBuilder _baseResponseModelBuilder;  
                
        public MediateOutFlowTest()
        {
            _baseResponseModelBuilder = new BaseResponseModelBuilder();            
        }
        
        [Fact]
        public async Task MediateOutFlow_SuccessResponseModel_SuccessResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = _baseResponseModelBuilder.ValidModel.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(1);
            var expectedResultData = ResultTest.Create(successMessage, _baseResponseModelBuilder.ValidModel);

            var result = ObjectComparer.Compare(actual, expectedResultData);
            Assert.Empty(result);
        }

        [Fact]
        public async Task MediateOutFlow_FailedResponseModel_FailedResult()
        {            
            DispatcherMessage.EndPointResponse = _baseResponseModelBuilder.InValidModel.ToJson();

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);

            var message = await RequestManager.GetResultMessageByRsCode(4129);
            
            var errors = CreateErrorList(_baseResponseModelBuilder.InValidModel);
            var expected = ResultTest.Create(message, _baseResponseModelBuilder.InValidModel, errors);

            var result = ObjectComparer.Compare(actual, expected);

            Assert.True(result.Count == 0);
        }

        [Fact]
        public async Task MediateInFlow_GenerateInValidModel_NullReturnContent()
        {
            try
            {
                DispatcherMessage.EndPointResponse = _baseResponseModelBuilder.NullReturnContentModel.ToJson();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.TheRequestedInformationWasNotFound.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        private List<ErrorItem> CreateErrorList(ResponseTest response)
        {
            if (response?.ErrorList == null || !response.ErrorList.Any())
                return null;
            var errorList = response.ErrorList
                .Select(e =>
                new ErrorItem
                {
                    Desc = e.Dsc,
                    Code = e.Code.ToSafeInt()
                })?.ToList();
            return errorList;
        }
    }
}
