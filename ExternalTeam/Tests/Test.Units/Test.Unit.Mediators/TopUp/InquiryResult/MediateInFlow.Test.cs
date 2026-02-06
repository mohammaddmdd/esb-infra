//using Xunit;
//using System;
//using System.Text;
//using System.Linq;
//using System.Threading.Tasks;
//using Test.Unit.Shared.Models;
//using Test.Unit.Infrastructure;
//using Test.Unit.Shared.Resources;
//using Test.Unit.Shared.Generators;
//using Test.Unit.Mediators.TopUp.InquiryResult.Models;
//using Mediator.Ex.TopUpGeneral.Inquiry.Result.Models;
//using Test.Unit.Mediators.TopUp.InquiryResult.Builders.RequestModelBuilder;
//using Test.Unit.Mediators.TopUp.InquiryResult.Models.SubModels;
//using Test.Unit.Shared.Helpers;

//namespace Test.Unit.Mediators.TopUp.InquiryResult
//{
//    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.TopUpGeneral.Inquiry.Result.Mediator>
//    {

//        [Fact]
//        public async Task MediateInFlow_EbtekarGenerateInvalidQueueData_ThrowsException()

//        {
//            try
//            {
//                var input = new InputRequestTest() { Company = 2 };
//                DispatcherMessage.BodyBytes = input.ToJson().ConvertToBytes();
//                DispatcherMessage.SetExtraValue($"RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", string.Empty);
//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            }
//            catch (Exception ex)
//            {
//                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
//                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
//                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
//                Assert.False(actual.IsSuccess);
//            }
//        }

//        [Theory]
//        [MemberData(nameof(BaseRequestModelBuilder.EmptyQueueBodyModel), MemberType = typeof(BaseRequestModelBuilder))]
//        public async Task MediateInFlow_EbtekarGenerateEmptyBody_ThrowException(InputTest inputTest)
//        {
//            try
//            {
//                var input = $@"";
//                if (!string.IsNullOrWhiteSpace(input))
//                    inputTest.RequestBody = input;

//                var inputData = new InputRequestTest() { Company = 2 };
//                DispatcherMessage.BodyBytes = inputData.ToJson().ConvertToBytes();

//                DispatcherMessage.SetExtraValue($"RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", inputTest.RequestBody);

//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            }
//            catch (Exception ex)
//            {
//                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
//                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
//                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
//                Assert.False(actual.IsSuccess);
//            }
//        }

//        [Theory]
//        [MemberData(nameof(BaseRequestModelBuilder.UnsuccessQueueBodyModel), MemberType = typeof(BaseRequestModelBuilder))]
//        public async Task MediateInFlow_EbtekarGenerateUnsuccessBody_ThrowException(InputTest inputTest)
//        {
//            var input = $@"";
//            if (!string.IsNullOrWhiteSpace(input))
//                inputTest.RequestBody = input;
//            var inputReq = inputTest.RequestBody.JsonDeserialize<QueueInputRequestTest>();
//            try
//            {
//                var inputData = new InputRequestTest() { Company = 2 };
//                DispatcherMessage.BodyBytes = inputData.ToJson().ConvertToBytes();

//                DispatcherMessage.SetExtraValue($"RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", inputTest.RequestBody);
//                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
//            }
//            catch (Exception ex)
//            {
//                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
//                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
//                Assert.Equal(inputReq.Body.JsonDeserialize<QueueBodyTest>().RsCode, actual.RsCode);
//                Assert.False(actual.IsSuccess);
//            }
//        }
//        [Theory]
//        [MemberData(nameof(BaseRequestModelBuilder.SuccessQueueBodyModel), MemberType = typeof(BaseRequestModelBuilder))]
//        public async Task MediateInFlow_EbtekarGenerateValidModel_SuccessInflow(InputTest inputTest)
//        {

//            var inputReqQueue = $@"";
//            if (!string.IsNullOrWhiteSpace(inputReqQueue))
//                inputTest.RequestBody = inputReqQueue;
//            var queueData = inputTest.RequestBody.JsonDeserialize<QueueInputRequestTest>();
//            DispatcherMessage.ApiOptions.Add("Ex-TopUpGeneral-ValidCompany", "1,2,3");
//            var inputData = new InputRequestTest() { Company = 2 };
//            DispatcherMessage.BodyBytes = inputData.ToJson().ConvertToBytes();

//            DispatcherMessage.SetExtraValue($"RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", inputTest.RequestBody);
//            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

//            var message = await RequestManager.GetResultMessageByRsCode(1);
//            var queueDataRes = queueData.Body.JsonDeserialize<QueueBodyTest>();
//            var expected = ResultTest.Create(message, inputData, queueDataRes.ResultData);
//            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();

//            var compareResult = ObjectComparer.Compare(actual, expected);
//            Assert.Empty(compareResult);
//            Assert.Equal("application/json", DispatcherMessage.ContentType);
//        }



//    }
//}
