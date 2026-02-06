using System;
using System.Linq;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Result.Builders.ResponseModelBuilder;
using Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Result.Models;
using Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Result.Builders.OutputRequestModelBuilder;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.SendSms.SendSmsByNid.Result.Models;

namespace Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Result
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.SendSms.SendSmsByNid.Result.Mediator>
    {

        [Fact]
        public async Task MediateInFlow_GenerateFailedEmptyModel_ThrowsException()
        {
            try
            {
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", null);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            }
        }

        [Theory, MemberData(nameof(ResponseModelBuilder.FailedStatusTheory), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateInFlow_GenerateFailedStatusModel_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            }
        }

        [Theory, MemberData(nameof(ResponseModelBuilder.FailedItemStatusTheory), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateInFlow_GenerateFailedItemStatusModel_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
            }
        }

        [Theory, MemberData(nameof(ResponseModelBuilder.SuccessfullyTheory), MemberType = typeof(ResponseModelBuilder))]
        public async Task MediateInFlow_GenerateSuccessModel_Success(InputTest inputTest)
        {
            var inputRequest = inputTest.RequestBody.JsonDeserialize<QueueResponseTest>();
            var inputRequestNumbers = inputRequest.Body.JsonDeserialize<SearchCustomerSuccessResponseBodyTest>();
            var outputRequest = OutputRequestModelBuilder.BuildValidModel(inputRequestNumbers.ResultData.Select(n=>n.ResultData.CellPhoneNumber).ToList());

            DispatcherMessage.SetExtraValue("SendSmsByNid-SmsType", outputRequest.SmsType);
            DispatcherMessage.SetExtraValue("SendSmsByNid-Message", outputRequest.MessageBody);
            DispatcherMessage.SetExtraValue("RESPONSE-MEDIATOR.PROXY.QUEUECALLESB", inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<SendSmsByQueueRequest>();

            Assert.Equal(outputRequest.SmsType, actual.SmsType);
            Assert.Equal(outputRequest.MessageBody, actual.MessageBody);

            for (int i = 0; i < actual.MobileNumbers.Count; i++)
            {
                Assert.Equal(outputRequest.MobileNumbers[i], actual.MobileNumbers[i]);
            }
        }


    }
}
