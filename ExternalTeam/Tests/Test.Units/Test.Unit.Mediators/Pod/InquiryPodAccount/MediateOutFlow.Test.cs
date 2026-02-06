using Mediator.Ex.Pod.InquiryPodAccount.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Pod.InquiryPodAccount.Builders.ResponseModelBuilder;
using Test.Unit.Shared.Models;
using Xunit;
using Mediator.Ex.Pod.InquiryPodAccount.Models.ResultModels;
using Mediator.Ex.PodIpg.InquiryPodAccount.Models.ResultModels;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Helpers;
using FluentAssertions;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.InquiryPodAccount
{
    public class MediateOutFlow : MediatorInitializer<Mediator.Ex.Pod.InquiryPodAccount.Mediator>
    {
        [Theory]
        [MemberData(nameof(ResponseModelBuilder.UnsuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_UnSuccessResponse_UnSuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotEmpty(actual.ResultData.Ott);
            
        }


        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult(InputTest inputTest)
        {
            DispatcherMessage.EndPointResponse = inputTest.RequestBody;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<EsbStandardSuccessResponse<ResultData>>(DispatcherMessage.EndPointResponse);

            Assert.Contains(actual.RsCode, inputTest.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.NotEmpty(actual.ResultData.ReferenceNumber);
            Assert.NotEmpty(actual.ResultData.Ott);
            Assert.NotNull(actual.ResultData.Count);
        }

        [Fact]
        public async Task MediateOutFlow_SuccessfulResponseWithAllProperty_SuccessfulResult()
        {
            var strResponse = @"";

            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.EndPointResponse = ResponseModelBuilder.ValidModelWithAllProperty.ToJson();
            else
                DispatcherMessage.EndPointResponse = strResponse;
            SetStaticValues();
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var successMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.SuccessResult.ToSafeInt());
            var expectedResult = Result.Create(successMessage, ResponseModelBuilder.ValidModelWithAllProperty);
            var compareResult = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(compareResult);
            actual.Should().BeEquivalentTo(expectedResult);
            Assert.Equal(RsCodeResource.SuccessResult.ToSafeInt(), actual.RsCode);
            Assert.True(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.NotNull(actual.ResultData);
            Assert.Equal(actual.Message, expectedResult.Message);
        }

        #region Private Methods

        private void SetStaticValues()
        {
            DispatcherMessage.StaticValues["InquiryPodAccountDuplicateCodes"] = RandomGenerator.StringMaker.GetNumeric(3);
        }

        #endregion
    }
}
