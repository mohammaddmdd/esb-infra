using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Shares;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Models.SubModels;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Builders.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Models;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Shaparak.Hub.RequestOtp.Mediator>
    {
        [Fact]
        public async Task MediateOutFlow_ServiceBadRequest_ThrowException()
        {
            try
            {
                DispatcherMessage.StatusCode = System.Net.HttpStatusCode.BadRequest;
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
        [Fact]
        public async Task MediateOutFlow_ServiceUnauthorized_ThrowException()
        {
            try
            {
                DispatcherMessage.StatusCode = System.Net.HttpStatusCode.Unauthorized;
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
        [Fact]
        public async Task MediateOutFlow_ServiceInternalServerError_ThrowException()
        {
            try
            {
                DispatcherMessage.StatusCode = System.Net.HttpStatusCode.InternalServerError;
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
        [Fact]
        public async Task MediateOutFlow_InvalidResponse_ThrowException()
        {
            try
            {
                var response = $@"{RandomGenerator.StringMaker.Get()}"; ;
                DispatcherMessage.EndPointResponse = response;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
            }
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.SuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_SuccessResponse_SuccessResult(InputTest inputTest)
        {
            var response = $@"";
            if (string.IsNullOrWhiteSpace(response))
                response = inputTest.RequestBody;
            DispatcherMessage.EndPointResponse = response;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Equal(response.GetJsonStrPropValue("trackingNumber"), actual.GetJsonPropValue("ResultData.TrackingNumber"));
            Assert.Equal(response.GetJsonStrPropValue("requestId"), actual.GetJsonPropValue("ResultData.RequestId"));
            var registrationDate = new PersianDateTimeHelper(ConvertToDateTime(long.Parse(response.GetJsonStrPropValue("registrationDate")))).ToString("yyyy/MM/dd HH:mm:ss.fff");
            Assert.Equal(registrationDate, actual.GetJsonPropValue("ResultData.RegistrationDate"));
            var actualDelivary = actual.GetJsonPropValue("ResultData.DeliveryChannels");
            Assert.NotNull(actualDelivary);
            Assert.Equal(response.GetJsonStrPropValue("deliveryChannels[0].channelAdditionalData"), actual.GetJsonPropValue("ResultData.DeliveryChannels[0].ChannelAdditionalData"));
            Assert.Equal(response.GetJsonStrPropValue("deliveryChannels[0].channelType"), actual.GetJsonPropValue("ResultData.DeliveryChannels[0].ChannelType"));
        }


        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.UnsuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_UnsuccessResponse_UnSuccessResult(InputTest inputTest)
        {
            var response = $@"";
            if (string.IsNullOrWhiteSpace(response))
                response = inputTest.RequestBody;
            DispatcherMessage.EndPointResponse = response;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            var error = actual.GetJsonPropValue("ErrorList").JsonDeserialize<List<ErrorItemWithValueTest>>().First().ToJson().ToJobject();

            var esbErrorMessage = await RequestManager.GetThirdPartyResultMessages("HarimShaparak", response.GetJsonStrPropValue("errors[0].errorCode"));
            Assert.Equal(esbErrorMessage.RsCode.ToString(), error.GetJsonPropValue("Code"));
            Assert.Equal(response.GetJsonStrPropValue("errors[0].originalValue"), error.GetJsonPropValue("Values[0]"));
            Assert.Equal(esbErrorMessage.FaMessage, error.GetJsonPropValue("Desc"));

            var properties = ExtractInputProperties();
            var referenceName = response.GetJsonStrPropValue("errors[0].referenceName");
            var param = !string.IsNullOrWhiteSpace(referenceName) ? (properties.FirstOrDefault(p => p.Key.IndexOf(referenceName, StringComparison.OrdinalIgnoreCase) >= 0).Value) : null;
            Assert.Equal(param, error.GetJsonPropValue("ParamName"));
            Assert.Equal(param, error.GetJsonPropValue("ParamPath"));
        }

        [Theory]
        [MemberData(nameof(BaseResponseModelBuilder.UnsuccessModel), MemberType = typeof(BaseResponseModelBuilder))]
        public async Task MediateOutFlow_UnsuccessResponseSecurityFactor_UnSuccessResult(InputTest inputTest)
        {
            var response = $@"";
            if (string.IsNullOrWhiteSpace(response))
            {
                var res = inputTest.RequestBody.JsonDeserialize<ResponseTest>();
                res.Errors.First().ReferenceName = "securityFactor";
                response = res.ToJson();
            }
            DispatcherMessage.EndPointResponse = response;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            var actual = DispatcherMessage.EndPointResponse.ToJobject();
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.False(actual.GetJsonPropValue("IsSuccess").ToBool());
            var error = actual.GetJsonPropValue("ErrorList").JsonDeserialize<List<ErrorItemWithValueTest>>().First().ToJson().ToJobject();

            var esbErrorMessage = await RequestManager.GetThirdPartyResultMessages("HarimShaparak", response.GetJsonStrPropValue("errors[0].errorCode"));
            Assert.Equal(esbErrorMessage.RsCode.ToString(), error.GetJsonPropValue("Code"));
            Assert.Empty(error.GetJsonPropValue("Values"));
            Assert.Equal(esbErrorMessage.FaMessage, error.GetJsonPropValue("Desc"));

            Assert.Empty(error.GetJsonPropValue("ParamName"));
            Assert.Empty(error.GetJsonPropValue("ParamPath"));
        }


        private static DateTime ConvertToDateTime(long unixTimeStamp)
        {
            var dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddMilliseconds(unixTimeStamp).ToLocalTime();
            return dateTime;
        }

        private Dictionary<string, string> ExtractInputProperties()
        {
            var hasSourcePan = true;
            return new Dictionary<string, string>
                     {
                        { "acceptorCode" , nameof(InputRequestTest.AcceptorCode) },
                        { "acceptorName" , nameof(InputRequestTest.AcceptorName) },
                        { "terminalNumber" , nameof(InputRequestTest.TerminalNumber) },
                        { "terminalType" , nameof(InputRequestTest.TerminalType) },
                        { "accessAddress" , nameof(InputRequestTest.AccessAddress) },
                        { "amount" , nameof(InputRequestTest.Amount) },
                        { "approvalCode" , nameof(InputRequestTest.ApprovalCode) },
                        { "destinationPAN" , nameof(InputRequestTest.DestinationPAN) },
                        { "iin" , nameof(InputRequestTest.Iin) },
                        { "rrn" , nameof(InputRequestTest.RefrenceNumber) },
                        { "trackingNumber" , nameof(InputRequestTest.TrackingNumber) },
                        { "transactionType" , nameof(InputRequestTest.TransactionType) },
                        { "stan" , nameof(InputRequestTest.SeqNumber) },
                        { "sourcePAN" , hasSourcePan?nameof(InputRequestTest.SourcePAN):nameof(InputRequestTest.CardId) },
                     };
        }
    }
}
