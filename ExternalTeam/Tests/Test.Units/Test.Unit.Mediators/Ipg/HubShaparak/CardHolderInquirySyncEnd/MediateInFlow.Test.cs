using Xunit;
using System;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Shaparak.CardHolderInquirySyncEnd.Models;
using Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncEnd.Shared;
using Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncEnd.Models;
using Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncEnd.Builders.ResponseModelBuilder;

namespace Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncEnd
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Shaparak.CardHolderInquirySyncEnd.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionData();
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_HubShaparakSuccessResponseModel_SuccessResult(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;
            DispatcherMessage.EndPointResponse = inputResponse;
            DispatcherMessage.SetExtraValue(HubConst.IssuerAmount, inputResponse.GetJsonStrPropValue("Amount").ToSafeLong());
            DispatcherMessage.SetExtraValue(HubConst.IssuerTransactionId, inputResponse.GetJsonStrPropValue("TrackingNumber"));
            DispatcherMessage.SetExtraValue(HubConst.CardInformationResponse, inputResponse);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = JsonConvert.DeserializeObject<Result>(DispatcherMessage.EndPointResponse);
            var successMessage = await RequestManager.GetResultMessageByRsCode(1);
            var expectedResult = ResultTest.CreateSuccess(successMessage, BaseResponseModelBuilder.ValidModel, DispatcherMessage.RequestResponse.RequestDateTime);

            var result = ObjectComparer.Compare(actual, expectedResult);

            Assert.Empty(result);
        }        

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.UnsuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_FailedResponseModel_InvalidData(InputTest inputTest)
        {
            var inputResponse = @"";
            if (string.IsNullOrEmpty(inputResponse))
                inputResponse = inputTest.RequestBody;
            DispatcherMessage.EndPointResponse = inputResponse;

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal(HubConst.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal((int)RsCodeType.InvalidServerResponse, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
        }

        [Fact]
        public async Task MediateOutFlow_InvalidResponse_ThrowException()
        {
            try
            {
                var response = $@"{RandomGenerator.StringMaker.Get()}";
                DispatcherMessage.EndPointResponse = response;
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Equal(HubConst.JsonContentType, DispatcherMessage.ContentType);
            }
        }

        [Fact]
        public async Task MediateOutFlow_ServiceBadRequest_ThrowException()
        {
            try
            {
                var strResponse = @"";
                if (string.IsNullOrEmpty(strResponse))
                    DispatcherMessage.EndPointResponse = BaseResponseModelBuilder.ValidModel.ToJson();
                else
                    DispatcherMessage.EndPointResponse = strResponse;

                DispatcherMessage.IsSuccessStatusCode = false;
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.InvalidServerResponse.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Equal(HubConst.JsonContentType, DispatcherMessage.ContentType);
            }
        }       

        public void FillOptionData()
        {
            //var cardInformationResponse = "{\"IsSuccess\":true,\"RsCode\":1,\"Message\":\"TLLZWQDCPEMFO\",\"ResultData\":\"VZKPUVETONFDDYZYWATKGJVV\",\"RefNumber\":\"XVKJWZYUABOXAQGEZWYTTMEDRHMM\",\"SeqNumber\":\"15415\",\"TransDate\":\"2021-07-05 12:36:05.4411306\",\"Amount\":\"12345\",\"TrackingNumber\":\"12345678\"}";
            //DispatcherMessage.SetExtraValue(HubConst.CardInformationResponse, cardInformationResponse);
        }
    }
}
