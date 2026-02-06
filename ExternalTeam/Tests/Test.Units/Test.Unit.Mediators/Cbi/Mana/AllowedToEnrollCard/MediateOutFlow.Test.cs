using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Helpers;
using Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Shared;
using Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Models;
using Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Builders.ResponseModelBuilder;
using Mediator.Ex.Mana.AllowedToEnrollCard.Models;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Models;
using Test.Unit.Shared.Helpers;

namespace Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Mana.AllowedToEnrollCard.Mediator>
    {
        private readonly ResponseModelBuilder responseModelBuilder;
        public MediateOutFlow()
        {
            responseModelBuilder = new ResponseModelBuilder();
        }

        [Fact]
        public async Task MediateOutFlow_SuccessResponseModel_SuccessResult()
        {
            var strResponse = @"";

            var expectedResponse = responseModelBuilder.SuccessModel;

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = expectedResponse.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actualResult = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var message = await GetMessageWithRsCode((int)AllowedToEnrollCardTestRsCodes.SUCCESSED);
            var expectedResult = ResultTest.Set(message, expectedResponse);
            var compareResult = ObjectComparer.Compare(actualResult, expectedResult);
            Assert.Empty(compareResult);
        }

        [Fact]
        public async Task MediateOutFlow_DuplicateTraceFailedResponseModel_FailedResult()
        {
            var strResponse = @"";
            StaticValuesProvider();
            var expectedResponse = responseModelBuilder.DuplicateTraceFailedModel;

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = expectedResponse.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var errorItems = (await Task.WhenAll(responseModelBuilder.DuplicateTraceFailedModel.FailedResult.Select(e => responseModelBuilder.ConvertToErrorItem(RequestManager, DispatcherMessage, ExtractInputProperties(), e)))).ToList();
            var actualResult = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var message = await GetMessageWithRsCode((int)AllowedToEnrollCardTestRsCodes.FAILED);
            var expectedResult = ResultTest.Set(message, errorItems: errorItems);
            var compareResult = ObjectComparer.Compare(actualResult, expectedResult);
            Assert.Empty(compareResult);
        }

        [Fact]
        public async Task MediateOutFlow_InvalidPersonFailedResponseModel_FailedResult()
        {
            var strResponse = @"";
            StaticValuesProvider();
            var expectedResponse = responseModelBuilder.InvalidPersonFailedModel;

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = expectedResponse.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var errorItems = (await Task.WhenAll(responseModelBuilder.InvalidPersonFailedModel.FailedResult.Select(e => responseModelBuilder.ConvertToErrorItem(RequestManager, DispatcherMessage, ExtractInputProperties(), e)))).ToList();
            var actualResult = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var message = await GetMessageWithRsCode((int)AllowedToEnrollCardTestRsCodes.FAILED);
            var expectedResult = ResultTest.Set(message, errorItems: errorItems);
            var compareResult = ObjectComparer.Compare(actualResult, expectedResult);
            Assert.Empty(compareResult);
        }

        [Fact]
        public async Task MediateOutFlow_UnAuthorizedFailedResponseModel_FailedResult()
        {
            var strResponse = @"";
            StaticValuesProvider();
            var expectedResponse = responseModelBuilder.UnAuthorizedFailedModel;

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = expectedResponse.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var errorItems = (await Task.WhenAll(responseModelBuilder.UnAuthorizedFailedModel.FailedResult.Select(e => responseModelBuilder.ConvertToErrorItem(RequestManager, DispatcherMessage, ExtractInputProperties(), e)))).ToList();
            var actualResult = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var message = await GetMessageWithRsCode((int)AllowedToEnrollCardTestRsCodes.UNAUTHORIZED);
            var expectedResult = ResultTest.Set(message, errorItems: errorItems);
            var compareResult = ObjectComparer.Compare(actualResult, expectedResult);
            Assert.Empty(compareResult);
        }

        #region PrivateMethods
        private void StaticValuesProvider()
        {
            StaticValuesHelper.AddToStaticValues(DispatcherMessage, new Dictionary<string, string>
            {
                { AllowedToEnrollCardTestConst.KeyOf_NahabInvalidCodes, AllowedToEnrollCardTestConst.ValueOf_NahabInvalidCodes },
            });
        }
        private async Task<Message> GetMessageWithRsCode(int code)
        {
            var message = await RequestManager.GetResultMessageByRsCode(code);
            return message;
        }
        private Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "trace" , "Trace" },
                        { "personType" , "PersonType" },
                        { "code" , "Code" },
                     };
        }
        #endregion
    }
}
