using Xunit;
using System;
using FluentAssertions;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.PodChat.SendMessage.Harim.Order.Shared;
using Mediator.Ex.PodChat.SendMessage.Harim.Order.Models;
using Test.Unit.Mediators.Pod.Chat.Harim.SendMessageHarimOrder.Models;
using Test.Unit.Mediators.Pod.Chat.Harim.SendMessageHarimOrder.Builders;

namespace Test.Unit.Mediators.Pod.Chat.Harim.SendMessageHarimOrder
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.PodChat.SendMessage.Harim.Order.Mediator>
    {
        [Fact]
        public async Task MediateInFlow_GenerateInvalidPublicKeyIssuer_ThrowsException()
        {
            try
            {
                DispatcherMessage.SetExtraValue($"{HarimOrderConsts.Response}-{HarimOrderConsts.GenerateOtpMediatorName}", string.Empty);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.UnknownError.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);

            }
        }
        [Fact]
        public async Task MediateInFlow_GenerateUnsuccessGenerateOtp_UnsuccessResult()
        {
            var invalidOtpModel = BaseRequestModelBuilder.InvalidOtpModel();
            DispatcherMessage.SetExtraValue(HarimOrderConsts.HasNotification, true);
            DispatcherMessage.SetExtraValue($"{HarimOrderConsts.Response}-{HarimOrderConsts.GenerateOtpMediatorName}", invalidOtpModel.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<Result>();
            var expected = UnsuccessExpectedResult.Create();
            Assert.False(DispatcherMessage.FlowState);
            Assert.NotNull(DispatcherMessage.EndPointResponse);
            Assert.False(actual.IsSuccess);
            Assert.Equal(actual.RsCode, RsCodeResource.NotApproval.ToSafeInt());
            Assert.Equal(HarimOrderConsts.JsonContentType, DispatcherMessage.ContentType);
            actual.Should().BeEquivalentTo(expected);

        }
        [Fact]
        public async Task MediateInFlow_GenerateSuccessGenerateOtp_SuccessGenerateOtpResult()
        {
            var validOtpModel = BaseRequestModelBuilder.ValidOtpModel();
            DispatcherMessage.SetExtraValue(HarimOrderConsts.HasNotification, false);
            DispatcherMessage.SetExtraValue($"{HarimOrderConsts.Response}-{HarimOrderConsts.GenerateOtpMediatorName}", validOtpModel.ToJson());

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardSuccessResponse<SuccessResult>>();
            var expected = SuccessExpectedResult.Create(validOtpModel);
            Assert.False(DispatcherMessage.FlowState);
            Assert.NotNull(DispatcherMessage.EndPointResponse);
            Assert.True(actual.IsSuccess);
            Assert.Equal(actual.RsCode, RsCodeResource.SuccessResult.ToSafeInt());
            Assert.Equal(HarimOrderConsts.JsonContentType, DispatcherMessage.ContentType);
            actual.Should().BeEquivalentTo(expected);

        }
        [Fact]
        public async Task MediateInFlow_GenerateSuccess_SuccessResult()
        {

            var validOtpModel = BaseRequestModelBuilder.ValidOtpModel();
            var internalPodPublicKey = BaseRequestModelBuilder.ValidInternalPodPublicKeyModel();
            var otpDescription = "your otp is : {0}";
            var podChatBotType = "Otp";
            var identityType = (int)IdentityTypes.CELLPHONE_NUMBER;
            DispatcherMessage.SetExtraValue(HarimOrderConsts.HasNotification, true);
            DispatcherMessage.SetExtraValue($"{HarimOrderConsts.Response}-{HarimOrderConsts.GenerateOtpMediatorName}", validOtpModel.ToJson());
            DispatcherMessage.SetExtraValue($"{HarimOrderConsts.Response}-{HarimOrderConsts.InternalPodPublicKeyMediatorName}", internalPodPublicKey.ToJson());
            DispatcherMessage.StaticValues.Add($"{HarimOrderConsts.ChatIdentityType}", $"{identityType}");
            DispatcherMessage.StaticValues.Add($"{HarimOrderConsts.PodChatBotOtp}", podChatBotType);
            DispatcherMessage.StaticValues.Add($"{HarimOrderConsts.OtpDescription}", otpDescription);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.NotEmpty(DispatcherMessage.GetExtraValue<string>($"{HarimOrderConsts.Request}-{HarimOrderConsts.CreateThreadSendMessageEncMediatorName}"));
            var resultModel = DispatcherMessage.GetExtraValue<string>($"{HarimOrderConsts.Request}-{HarimOrderConsts.CreateThreadSendMessageEncMediatorName}");
            var actual = resultModel.JsonDeserialize<CreateThreadSendMessageEncInputRequest>();
            var expectedResultData = ThreadSendMessageEncInputRequest.Create(validOtpModel, internalPodPublicKey, podChatBotType, identityType, otpDescription);
            actual.Should().BeEquivalentTo(expectedResultData);
            Assert.True(DispatcherMessage.IsPreMediationStep);
        }
    }
}
