using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Order.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Order.Models;
using Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Order.Builders.RequestModelBuilder.Properties;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.SendSms.SendSmsByNid.Order.Models;

namespace Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Order
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.SendSms.SendSmsByNid.Order.Mediator>
    {
        [Theory, MemberData(nameof(NationalId.InvalidTheories), MemberType = typeof(NationalId))]
        public async Task MediateInFlow_GenerateInvalidNationalId_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(NationalIdItem.InvalidTheories), MemberType = typeof(NationalIdItem))]
        public async Task MediateInFlow_GenerateInvalidNationalIdItem_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(SmsType.InvalidTheories), MemberType = typeof(SmsType))]
        public async Task MediateInFlow_GenerateInvalidMessageType_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(Message.InvalidTheories), MemberType = typeof(Message))]
        public async Task MediateInFlow_GenerateInvalidMessage_ThrowsException(InputTest inputTest) => await Execute(inputTest);

        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessfullyTheory), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulInputRequest_Successfull(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var model = inputTest.RequestBody?.JsonDeserialize<InputRequestTest>();
            var actual = DispatcherMessage.BodyBytes?.ConvertToString().JsonDeserialize<List<OutputRequestTest>>();
            var inputRequest = inputTest.RequestBody?.JsonDeserialize<InputRequest>();
            var expected = inputRequest.NationalId.Select(n => OutputRequest.Set(n)).ToList();

            var messageType = DispatcherMessage.GetExtraValue<string>("SendSmsByNid-SmsType");
            var message = DispatcherMessage.GetExtraValue<string>("SendSmsByNid-Message");

            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal(messageType, model.SmsType);
            Assert.Equal(message, model.Message);

            for (int i = 0; i < expected.Count; i++)
            {
                Assert.Equal(expected[i].NationalCode,actual[i].NationalCode);
            }
        }

        #region PrivateMethods
        private async Task Execute(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                var actualJson = inputTest.RequestBody.ToJobject();
                var expected = inputTest.RequestBody.ToJobject();

                Assert.Equal("application/json", DispatcherMessage.ContentType);
                Assert.False(actual.IsSuccess);
                foreach (var code in inputTest.RsCode)
                {
                    Assert.Contains(code, actual.ErrorList.Select(e => e.Code));
                }
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);

                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                Assert.Contains(errorPath, actual.ErrorList.Select(e => e.ParamPath.Split("[")[0]));
            }
        }
        #endregion
    }
}
