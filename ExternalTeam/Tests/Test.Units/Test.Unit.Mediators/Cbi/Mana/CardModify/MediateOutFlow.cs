using System;
using Xunit;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Mana.CardModify.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Models;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Shares;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Models.SubModels;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Builders.ResponseModel;

namespace Test.Unit.Mediators.Cbi.Mana.CardModify
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Mana.CardModify.Mediator>
    {
        public MediateOutFlow()
        {
            DispatcherMessage.StaticValues[MediatorConstTest.NahabInvalidCodes] = MediatorConstTest.InvalidPerson;
        }
        #region unsuccess

        [Fact]
        public async Task MediateOutFlow_InvalidFormatResponse400_UnsuccessResult()
        {
            var unsuccessTest = new BaseResponseModelBuilder().UnsuccessTestInvalidFormat;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = unsuccessTest.ToJson();
            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var inputPropertiesTest = ExtractInputPropertiesTest();
            var errorMessage = await RequestManager.GetResultMessageByRsCode((int)RsCodeTypeTest.UnknownError);
            var errorMessageByRsCode = (await Task.WhenAll(unsuccessTest.Result.Select(unsuccessRes => GenerateErrorItem(RequestManager, inputPropertiesTest, unsuccessRes)))).ToList();
            var expected = ResultTest.CreateUnsuccess(errorMessage, errorMessageByRsCode);
            var result = ObjectComparer.Compare(actual, expected);
            Assert.Empty(result);
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
        }
        [Fact]
        public async Task MediateOutFlow_NahabErrorCode_UnsuccessResult()
        {
            var unsuccessTest = new BaseResponseModelBuilder().UnsuccessTestNahab;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = unsuccessTest.ToJson();
            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var inputPropertiesTest = ExtractInputPropertiesTest();
            var errorMessage = await RequestManager.GetResultMessageByRsCode((int)RsCodeTypeTest.UnknownError);
            var errorMessageByRsCode = (await Task.WhenAll(unsuccessTest.Result.Select(unsuccessRes => GenerateErrorItem(RequestManager, inputPropertiesTest, unsuccessRes)))).ToList();
            var expected = ResultTest.CreateUnsuccess(errorMessage, errorMessageByRsCode);
            var result = ObjectComparer.Compare(actual, expected);
            Assert.Empty(result);
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
        }
        [Fact]
        public async Task MediateOut_FlowInexistHost401_UnsuccessResult()
        {
            var unsuccessTest = new BaseResponseModelBuilder().UnsuccessTestInexistHost;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = unsuccessTest.ToJson();
            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var errorMessageByRsCode = await RequestManager.GetResultMessageByRsCode(815);
            var expected = ResultTest.CreateUnsuccess(errorMessageByRsCode, null);
            var result = ObjectComparer.Compare(actual, expected);
            Assert.Empty(result);
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
        }
        [Fact]
        public async Task MediateOutFlow_SyatematicError500_UnsuccessResult()
        {
            var unsuccessTest = new BaseResponseModelBuilder().UnsuccessTestSyatematicError;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = unsuccessTest.ToJson();
            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var errorMessageByRsCode = await RequestManager.GetResultMessageByRsCode(1734);
            var expectedData = ResultTest.CreateUnsuccess(errorMessageByRsCode, null);
            var result = ObjectComparer.Compare(actual, expectedData);
            Assert.Empty(result);
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
        }
        [Fact]
        public async Task MediateOutFlow_TimeOutError408_UnsuccessResult()
        {
            var unsuccessTest = new BaseResponseModelBuilder().UnsuccessTestTimeOut;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = unsuccessTest.ToJson();
            DispatcherMessage.EndPointResponse = strResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var errorMessageByRsCode = await RequestManager.GetResultMessageByRsCode(804);
            var expected = ResultTest.CreateUnsuccess(errorMessageByRsCode, null);
            var result = ObjectComparer.Compare(actual, expected);
            Assert.Empty(result);
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
        }

        [Fact]
        public async Task MediateOutFlow_InvaildResponse_ThrowException()
        {
            try
            {
                var strResponse = @"";
                DispatcherMessage.EndPointResponse = strResponse;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
            }
        }
        #endregion

        [Fact]
        public async Task MediateOutFlow_SuccessResponse_ESsbSuccessResult()
        {
            var successTest = new BaseResponseModelBuilder().SuccessTestModel;
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                strResponse = successTest.ToJson();

            DispatcherMessage.EndPointResponse = strResponse;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode((int)RsCodeTypeTest.SuccessResult);
            var expected = ResultTest.CreateSuccess(successMessage, successTest);
            var result = ObjectComparer.Compare(actual, expected);
            Assert.Empty(result);
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
        }
        #region PRIVATE METHODS

        private async Task<ErrorItemWithValue> GenerateErrorItem(IRequestManager requestManager, Dictionary<string, string> props, UnsuccessResultResponseTest error)
        {
            var errorMessage = new Message();
            bool isNahab = false;
            var nahabInvalidCodes = DispatcherMessage.StaticValues[MediatorConstTest.NahabInvalidCodes].Split(",").ToList();
            if (nahabInvalidCodes != null && nahabInvalidCodes.Any() && nahabInvalidCodes.Any(x => string.Equals(x, error.Code, StringComparison.OrdinalIgnoreCase)))
            {
                isNahab = true;
                errorMessage = await requestManager.GetThirdPartyResultMessages(MediatorConstTest.Nahab, error.Values.FirstOrDefault().ToString());
            }
            else
                errorMessage = await requestManager.GetThirdPartyResultMessages(MediatorConstTest.SourceName, error.Code);
            var parameter = !string.IsNullOrWhiteSpace(error.Param) ? (props.FirstOrDefault(p => p.Key.IndexOf(error.Param, StringComparison.OrdinalIgnoreCase) >= 0).Value ?? error.Param) : null;
            return new ErrorItemWithValue()
            {
                Code = errorMessage.RsCode,
                Desc = errorMessage.FaMessage,
                ParamName = parameter,
                ParamPath = parameter,
                Values = error.Values != null && error.Values.Any() && !isNahab ? error.Values : null
            };
        }
        private Dictionary<string, string> ExtractInputPropertiesTest()
        {
            return new Dictionary<string, string>
                     {
                        { "accounts" , nameof(InputRequestTest.Accounts) },
                        { "code" , nameof(InputRequestTest.Code) },
                        { "encCardInfo.pan" , nameof(InputRequestTest.Pan) },
                        { "firstName" , nameof(InputRequestTest.FirstName) },
                        { "iban" , nameof(InputRequestTest.Iban) },
                        { "lastName" , nameof(InputRequestTest.LastName) },
                        { "mobileNumber" , nameof(InputRequestTest.MobileNumber) },
                        { "personType" , nameof(InputRequestTest.PersonType) },
                        { "state" , nameof(InputRequestTest.State) },
                        { "trace" , nameof(InputRequestTest.Trace) },
                     };
        }
        #endregion
    }
}