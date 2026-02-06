using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Xunit;
using Test.Unit.Mediators.Pod.InquiryPodAccount.Builders.RequestModelBuilder;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Test.Unit.Shared.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.Pod.InquiryPodAccount.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Shared.Resources;
using Mediator.Ex.PodIpg.InquiryPodAccount.Models.ResultModels;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.InquiryPodAccount
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Pod.InquiryPodAccount.Mediator>
    {

        [Theory]
        [MemberData(nameof(AllPropertyEmpty.InvalidModel), MemberType = typeof(AllPropertyEmpty))]
        public async Task MediateInFlow_Error_AllPropsIsEmpty(InputTest inputTest)
        {
            try
            {
                AddApiOptions(DispatcherMessage);

                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.OnePrarameterIsMandatory.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }

        }
        [Theory]
        [MemberData(nameof(AllPropertyFull.InvalidModel), MemberType = typeof(AllPropertyFull))]
        public async Task MediateInFlow_Error_AllPropsFull(InputTest inputTest)
        {
            try
            {
                AddApiOptions(DispatcherMessage);
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.NumberOfParametersExeeded.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessReq_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.ApiOptions["PodToken"] = SystemSettings.RequestManagerOptions.MediatorOptions["PodToken"];
            DispatcherMessage.StaticValues["PodTokenIssuer"] = "1";

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);

            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotNull(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.Equal("text/plain", DispatcherMessage.ContentType);
            Assert.Equal(DispatcherMessage.EndPointModel.QueryStrings, OutputRequest.Create(BaseRequestModelBuilder.ValidModel));
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.NumberOfParametersExeededModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_UnSuccessReq_UnSuccessNumberOfParametersExeededModel(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var unSuccessMessage = await RequestManager.GetResultMessageByRsCode(RsCodeResource.NumberOfParametersExeeded.ToSafeInt());

            Assert.Equal(actual.RsCode, unSuccessMessage.RsCode);
            Assert.Equal(actual.Message, unSuccessMessage.FaMessage);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Null(DispatcherMessage.SecondaryBodyBytes);
            Assert.Empty(DispatcherMessage.EndPointModel.QueryStrings);
            Assert.Equal(ValidTestData.ContentType_Json.ToLower(), DispatcherMessage.ContentType);
        }

        #region Private Method

        private void AddApiOptions(DispatcherMessage dispatcherMessage)
        {

            dispatcherMessage.ApiOptions.Add("PodTokenIssuer", SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgToken"]);
            dispatcherMessage.StaticValues.Add("PodToken", SystemSettings.RequestManagerOptions.MediatorOptions["PodIpgToken"]);
        }

        #endregion
    }
}
