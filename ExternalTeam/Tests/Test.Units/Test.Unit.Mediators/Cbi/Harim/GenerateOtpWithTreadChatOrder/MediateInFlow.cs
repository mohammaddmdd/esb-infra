using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Harim.GenerateOtpWithTreadChat.Order.Shared;
using Mediator.Harim.GenerateOtpWithTreadChat.Order.Models;
using Test.Unit.Mediators.Cbi.Harim.GenerateOtpWithTreadChatOrder.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Harim.GenerateOtpWithTreadChatOrder.Builders.RequestModelBuilder.Properties;
using Action = Test.Unit.Mediators.Cbi.Harim.GenerateOtpWithTreadChatOrder.Builders.RequestModelBuilder.Properties.Action;

namespace Test.Unit.Mediators.Cbi.Harim.GenerateOtpWithTreadChatOrder
{
    public class MediateInFlow : MediatorInitializer<Mediator.Harim.GenerateOtpWithTreadChat.Order.Mediator>
    {
        [Theory]
        [MemberData(nameof(CardNumber.InvalidModel), MemberType = typeof(CardNumber))]
        public async Task MediateInFlow_GenerateInvalidCardNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                await GenerateInflowRequest(DispatcherMessage, Logger, RequestManager, CacheService, inputTest);
            }
            catch (Exception ex)
            {
                await CheckInflowResultError(ex, DispatcherMessage, RequestManager, inputTest);
            }
        }


        [Theory]
        [MemberData(nameof(MobileNumber.InvalidModel), MemberType = typeof(MobileNumber))]
        public async Task MediateInFlow_GenerateInvalidMobileNumber_ThrowsException(InputTest inputTest)
        {
            try
            {
                await GenerateInflowRequest(DispatcherMessage, Logger, RequestManager, CacheService, inputTest);
            }
            catch (Exception ex)
            {
                await CheckInflowResultError(ex, DispatcherMessage, RequestManager, inputTest);
            }
        }

        [Theory]
        [MemberData(nameof(Amount.InvalidModel), MemberType = typeof(Amount))]
        public async Task MediateInFlow_GenerateInvalidAmount_ThrowsException(InputTest inputTest)
        {
            try
            {
                await GenerateInflowRequest(DispatcherMessage, Logger, RequestManager, CacheService, inputTest);
            }
            catch (Exception ex)
            {
                await CheckInflowResultError(ex, DispatcherMessage, RequestManager, inputTest);
            }
        }

        [Theory]
        [MemberData(nameof(Action.InvalidModel), MemberType = typeof(Action))]
        public async Task MediateInFlow_GenerateInvalidAction_ThrowsException(InputTest inputTest)
        {
            try
            {
                await GenerateInflowRequest(DispatcherMessage, Logger, RequestManager, CacheService, inputTest);
            }
            catch (Exception ex)
            {
                await CheckInflowResultError(ex, DispatcherMessage, RequestManager, inputTest);
            }
        }

        [Theory]
        [MemberData(nameof(TerminalTypeCode.InvalidModel), MemberType = typeof(TerminalTypeCode))]
        public async Task MediateInFlow_GenerateInvalidTerminalTypeCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                await GenerateInflowRequest(DispatcherMessage, Logger, RequestManager, CacheService, inputTest);
            }
            catch (Exception ex)
            {
                await CheckInflowResultError(ex, DispatcherMessage, RequestManager, inputTest);
            }
        }

        [Theory]
        [MemberData(nameof(CardAcceptorName.InvalidModel), MemberType = typeof(CardAcceptorName))]
        public async Task MediateInFlow_GenerateInvalidCardAcceptorName_ThrowsException(InputTest inputTest)
        {
            try
            {
                await GenerateInflowRequest(DispatcherMessage, Logger, RequestManager, CacheService, inputTest);
            }
            catch (Exception ex)
            {
                await CheckInflowResultError(ex, DispatcherMessage, RequestManager, inputTest);
            }
        }
        [Theory]
        [MemberData(nameof(CardAcceptorUrl.InvalidModel), MemberType = typeof(CardAcceptorUrl))]
        public async Task MediateInFlow_GenerateInvalidCardAcceptorUrl_ThrowsException(InputTest inputTest)
        {
            try
            {
                await GenerateInflowRequest(DispatcherMessage, Logger, RequestManager, CacheService, inputTest);
            }
            catch (Exception ex)
            {
                await CheckInflowResultError(ex, DispatcherMessage, RequestManager, inputTest);
            }
        }

        [Theory]
        [MemberData(nameof(CardAcceptorEmail.InvalidModel), MemberType = typeof(CardAcceptorEmail))]
        public async Task MediateInFlow_GenerateInvalidCardAcceptorEmail_ThrowsException(InputTest inputTest)
        {
            try
            {
                await GenerateInflowRequest(DispatcherMessage, Logger, RequestManager, CacheService, inputTest);
            }
            catch (Exception ex)
            {
                await CheckInflowResultError(ex, DispatcherMessage, RequestManager, inputTest);
            }
        }

        [Theory]
        [MemberData(nameof(CardAcceptorTel.InvalidModel), MemberType = typeof(CardAcceptorTel))]
        public async Task MediateInFlow_GenerateInvalidCardAcceptorTel_ThrowsException(InputTest inputTest)
        {
            try
            {
                await GenerateInflowRequest(DispatcherMessage, Logger, RequestManager, CacheService, inputTest);
            }
            catch (Exception ex)
            {
                await CheckInflowResultError(ex, DispatcherMessage, RequestManager, inputTest);
            }
        }

        [Theory]
        [MemberData(nameof(GetOtpType.InvalidModel), MemberType = typeof(GetOtpType))]
        public async Task MediateInFlow_GenerateInvalidGetOtpType_ThrowsException(InputTest inputTest)
        {
            try
            {
                await GenerateInflowRequest(DispatcherMessage, Logger, RequestManager, CacheService, inputTest);
            }
            catch (Exception ex)
            {
                await CheckInflowResultError(ex, DispatcherMessage, RequestManager, inputTest);
            }
        }
        [Theory]
        [MemberData(nameof(OtpRequesterId.InvalidModel), MemberType = typeof(OtpRequesterId))]
        public async Task MediateInFlow_GenerateInvalidOtpRequesterId_ThrowsException(InputTest inputTest)
        {
            try
            {
                await GenerateInflowRequest(DispatcherMessage, Logger, RequestManager, CacheService, inputTest);
            }
            catch (Exception ex)
            {
                await CheckInflowResultError(ex, DispatcherMessage, RequestManager, inputTest);
            }
        }
        [Theory]
        [MemberData(nameof(AcceptorTerminalId.InvalidModel), MemberType = typeof(AcceptorTerminalId))]
        public async Task MediateInFlow_GenerateInvalidAcceptorTerminalId_ThrowsException(InputTest inputTest)
        {
            try
            {
                await GenerateInflowRequest(DispatcherMessage, Logger, RequestManager, CacheService, inputTest);
            }
            catch (Exception ex)
            {
                await CheckInflowResultError(ex, DispatcherMessage, RequestManager, inputTest);
            }
        }

        [Theory]
        [MemberData(nameof(PayeeCard.InvalidModel), MemberType = typeof(PayeeCard))]
        public async Task MediateInFlow_GenerateInvalidPayeeCard_ThrowsException(InputTest inputTest)
        {
            try
            {
                await GenerateInflowRequest(DispatcherMessage, Logger, RequestManager, CacheService, inputTest);
            }
            catch (Exception ex)
            {
                await CheckInflowResultError(ex, DispatcherMessage, RequestManager, inputTest);
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            var input = @"";
            input = string.IsNullOrWhiteSpace(input) ? inputTest.RequestBody : input;
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotNull(DispatcherMessage.GetExtraValue<string>($"{TreadChatConsts.Request}-{TreadChatConsts.GenerateOtpMediatorNameExtra}"));
        }
        #region Private methods
        private async Task GenerateInflowRequest(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService, InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(dispatcherMessage, logger, requestManager, cacheService);
        }
        private async Task CheckInflowResultError(Exception ex, DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputTest inputTest)
        {
            var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, dispatcherMessage, requestManager);
            Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
        }
        #endregion
    }
}
