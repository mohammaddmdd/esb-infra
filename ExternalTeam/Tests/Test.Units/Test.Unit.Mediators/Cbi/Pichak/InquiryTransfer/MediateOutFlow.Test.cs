using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Xunit;
using Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Builders.ReponseModelBuilder;
using System.Threading.Tasks;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Shared;
using Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Models;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Test.Unit.Shared.Helpers;
using Newtonsoft.Json.Linq;
using Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Helpers;

namespace Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Pichak.InquiryTransfer.Mediator>
    {
        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedTheory), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponseModel_InvalidSubmittedData(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;

            DispatcherMessage.EndPointResponse = inputResponse;
            DispatcherMessage.IsSuccessStatusCode = false;
            var requestTraceId = CreateRequestTraceId();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var expected = inputTest.RequestBody.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Empty(actual.GetJsonPropValue(PropertyPathHelper.GetFullPath<TestSuccessResult>(x => x.ErrorList)));
            Assert.NotEmpty(actual.GetJsonPropValue(PropertyPathHelper.GetFullPath<TestSuccessResult>(x => x.ResultData)));
            Assert.False(actual.GetJsonPropValue(PropertyPathHelper.GetFullPath<TestSuccessResult>(x => x.IsSuccess)).ToSafeBool());
            Assert.Equal(requestTraceId, actual.GetJsonPropValue(PropertyPathHelper.GetFullPath<TestSuccessResult>(x => x.ResultData.RequestTraceId)));
            var esbErrorMessage = await RequestManager.GetThirdPartyResultMessages(InquiryTransferConsts.ResourceName, expected.GetJsonPropValue(PropertyPathHelper.GetFullPath<TestFailedResponse>(x => x.ErrorCode)));
            Assert.Equal(esbErrorMessage.RsCode.ToString(), actual.GetJsonPropValue(PropertyPathHelper.GetFullPath<TestSuccessResult>(x => x.RsCode)));
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.FailedValidationTheory), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponseModel_IBANDoesNotMatchTheIBANRegisteredInTheSystem(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;

            DispatcherMessage.EndPointResponse = inputResponse;

            var requestTraceId = CreateRequestTraceId();
            DispatcherMessage.IsSuccessStatusCode = false;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.NotEmpty(actual.GetJsonPropValue(PropertyPathHelper.GetFullPath<TestSuccessResult>(x => x.ErrorList)));
            Assert.NotEmpty(actual.GetJsonPropValue(PropertyPathHelper.GetFullPath<TestSuccessResult>(x => x.ResultData)));
            Assert.False(actual.GetJsonPropValue(PropertyPathHelper.GetFullPath<TestSuccessResult>(x => x.IsSuccess)).ToSafeBool());
            Assert.Equal(requestTraceId, actual.GetJsonPropValue(PropertyPathHelper.GetFullPath<TestSuccessResult>(x => x.ResultData.RequestTraceId)));
            Assert.Equal(RsCodeResource.IBANDoesNotMatchTheIBANRegisteredInTheSystem.ToString(), actual.GetJsonPropValue(PropertyPathHelper.GetFullPath<TestSuccessResult>(x => x.RsCode)));

            var actualErros = actual.GetJsonPropValue("ErrorList").JsonDeserialize<List<ErrorItem>>();
            var expectedErros = BaseResponseModelBuilder.FailedValidationResponse.ErrorMessage;

            for (int i = 0; i < actualErros.Count; i++)
                Assert.Equal(expectedErros.ElementAt(i).Key, actualErros.ElementAt(i).ParamPath);
        }
       
        [Fact]
        public async Task MediateOutFlow_InvalidData_Failed()
        {
            try
            {
                var response = @"";
                if (string.IsNullOrWhiteSpace(response))
                {
                    response = RandomGenerator.StringMaker.Get();
                }
                DispatcherMessage.EndPointResponse = response;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.ToJobject();
                Assert.NotEmpty(DispatcherMessage.EndPointResponse);
                Assert.Equal(InquiryTransferConsts.applicationJson, DispatcherMessage.ContentType);
                Assert.Equal(RsCodeResource.UnknownError.ToString(), actual.GetJsonPropValue(PropertyPathHelper.GetFullPath<TestGeneralResult>(x => x.RsCode)));
                Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue(PropertyPathHelper.GetFullPath<TestGeneralResult>(x => x.IsSuccess)).ToBool());
            }
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessTheory), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponseModel_SuccessResult(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;

            var requestTraceId = CreateRequestTraceId();

            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            DispatcherMessage.EndPointResponse = inputResponse;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            var expected = inputTest.RequestBody.ToJobject();

            Assert.Equal(InquiryTransferConsts.applicationJson, DispatcherMessage.ContentType);
            Assert.Equal(RsCodeResource.SuccessResult.ToString(), actual.GetJsonPropValue(PropertyPathHelper.GetFullPath<TestSuccessResult>(x => x.RsCode)));
            Assert.True(actual.GetJsonPropValue(PropertyPathHelper.GetFullPath<TestSuccessResult>(x => x.IsSuccess)).ToSafeBool());
            Assert.Empty(actual.GetJsonPropValue(PropertyPathHelper.GetFullPath<TestSuccessResult>(x => x.ErrorList)));
            Assert.Equal(requestTraceId, actual.GetJsonPropValue(PropertyPathHelper.GetFullPath<TestSuccessResult>(x => x.ResultData.RequestTraceId)));

            var actualResultData = DispatcherMessage.EndPointResponse.GetJsonStrPropValue(InquiryTransferConsts.ResultDataKey).ToJobject();
            CompareResultProperties(expected,actualResultData);
        }

        #region PrivateMethods
        private string CreateRequestTraceId()
        {
            var requestTraceId = RandomGenerator.StringMaker.GetNumeric(10);
            DispatcherMessage.ResponseHeaders = new Dictionary<string, string[]> { { InquiryTransferConsts.requestTraceIdKey, new[] { requestTraceId } } };
            return requestTraceId;
        }

        private void CompareResultProperties(JObject expected,JObject actual)
        {
            Dictionary<string, string> resultProperties = new Dictionary<string, string>()
            {
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.sayadId),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.SayadId) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.bankCode),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.BankCode) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.branchCode),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.BranchCode) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.amount),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.Amount) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.dueDate),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.DueDate) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.description),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.Description) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.serialNo),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.SerialNo) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.seriesNo),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.SeriesNo) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.giveBack),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.GiveBack) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.reason),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.Reason) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.currency),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.Currency) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.chequeMedia),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.ChequeMedia) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.chequeStatus),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.ChequeStatus) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.blockStatus),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.BlockStatus) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.guaranteeStatus),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.GuaranteeStatus) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.locked),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.Locked) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.curTransferDescription),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.CurTransferDescription) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.curTransferReason),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.CurTransferReason) },
            };
            Dictionary<string, string> resultHoldersProperties = new Dictionary<string, string>()
            {
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.holders[0].name),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.Holders[0].Name) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.holders[0].idCode),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.Holders[0].IdCode) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.holders[0].idType),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.Holders[0].IdType) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.holders[0].acceptTransfer),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.Holders[0].AcceptTransfer) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.holders[0].lastActionDate),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.Holders[0].LastActionDate) },
            };
            Dictionary<string, string> resultReciverProperties = new Dictionary<string, string>()
            {
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.receivers[0].name),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.Receivers[0].Name) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.receivers[0].idCode),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.Receivers[0].IdCode) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.receivers[0].idType),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.Receivers[0].IdType) },
                { PropertyPathHelper.GetFullPath<TestSuccessResponse>(x => x.receivers[0].shahabId),PropertyPathHelper.GetFullPath<TestSuccessResultData>(x => x.Receivers[0].ShahabId) },
            };

            using (PropertyCompareHelper propertyCompareHelper =
               new PropertyCompareHelper(resultProperties, expected.GetJsonPropValue, actual.GetJsonPropValue))
            {
                propertyCompareHelper.Compare();
            }

            using (PropertyCompareHelper propertyCompareHelper =
              new PropertyCompareHelper(resultHoldersProperties, expected.GetJsonPropValue, actual.GetJsonPropValue))
            {
                propertyCompareHelper.Compare();
            }

            using (PropertyCompareHelper propertyCompareHelper =
              new PropertyCompareHelper(resultReciverProperties, expected.GetJsonPropValue, actual.GetJsonPropValue))
            {
                propertyCompareHelper.Compare();
            }
        }
        #endregion
    }
}
