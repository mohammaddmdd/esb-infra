using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySync.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySync.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySync.Builders.RequestModelBuilder;
using System.Collections.Generic;
using Test.Unit.Shared.Helpers;
using Mediator.Shaparak.TransactionInquirySync.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySync.CustomMocks;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransactionInquirySync
{
    public class MediateInFlow : MediatorInitializer<Mediator.Shaparak.TransactionInquirySync.Mediator>
    {
        public MediateInFlow()
        {
            RequestManager = new CustomMockRequestManager();
        }

        #region InvalidScenarios

        [Theory]
        [MemberData(nameof(TransactionIdInput.InvalidData), MemberType = typeof(TransactionIdInput))]
        public async Task MediateInFlow_GenerateInvalidTransactionIdInput_ThrowsException(InputTest inputTest) => await GenerateException(inputTest);

        #endregion

        #region ValidScenarios

        [Fact]
        public async Task MediateInFlow_SuccessfulRequest_Successfull()
        {
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.BodyBytes = BaseRequestModelBuilder.ValidSuccessModel.ToJson().ConvertToBytes();
            else
                DispatcherMessage.BodyBytes = strResponse.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<SuccessResult>(DispatcherMessage.EndPointResponse);
            var validationResult = await RequestManager.CheckTransactionIdExistanse(BaseRequestModelBuilder.ValidSuccessModel.TransactionId, DispatcherMessage.Client, DispatcherMessage.RequestId);
            var resBody = validationResult.Response.Body;
            var payResModel = resBody.JsonDeserialize<PayOrderResultTest>();
            var expectedResult = SuccessResultTest.Set(await RequestManager.GetResultMessageByRsCode(1), payResModel?.ResultData, BaseRequestModelBuilder.ValidSuccessModel.TransactionId, validationResult.Response.State);

            var result = ObjectComparer.Compare(actual, expectedResult);
            Assert.Empty(result);
        }

        [Fact]
        public async Task MediateInFlow_ValidFailedModel_Successfull()
        {
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.BodyBytes = BaseRequestModelBuilder.ValidFailedModel.ToJson().ConvertToBytes();
            else
                DispatcherMessage.BodyBytes = strResponse.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<SuccessResult>(DispatcherMessage.EndPointResponse);
            var validationResult = await RequestManager.CheckTransactionIdExistanse(BaseRequestModelBuilder.ValidFailedModel.TransactionId, DispatcherMessage.Client, DispatcherMessage.RequestId);
            var reqBody = validationResult.Response.ReqBody;
            var payReqModel = reqBody.JsonDeserialize<PayOrderRequestTest>();

            var expectedResult = SuccessResultTest.Set(await RequestManager.GetResultMessageByRsCode(1), BaseRequestModelBuilder.ValidFailedModel.TransactionId, payReqModel?.Amount, validationResult.Response.RequestDateTime, validationResult.Response.State);

            var result = ObjectComparer.Compare(actual, expectedResult);
            Assert.Empty(result);
        }

        [Fact]
        public async Task MediateInFlow_NotExistModelModel_Failed()
        {
            var strResponse = @"";
            if (string.IsNullOrEmpty(strResponse))
                DispatcherMessage.BodyBytes = BaseRequestModelBuilder.NotExistModel.ToJson().ConvertToBytes();
            else
                DispatcherMessage.BodyBytes = strResponse.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<FailedResult>(DispatcherMessage.EndPointResponse);
            var expectedResult = FailedResultTest.Set(await RequestManager.GetResultMessageByRsCode(1055));

            var result = ObjectComparer.Compare(actual, expectedResult);
            Assert.Empty(result);
        }

        #endregion

        #region PrivateMethods

        private async Task GenerateException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponseWithValue>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        #endregion
    }
}
