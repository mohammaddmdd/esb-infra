using Xunit;
using System;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Chakad.InquiryBranchFile.Shared;
using Mediator.Ex.Chakad.InquiryBranchFile.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.Chakad.InquiryBranchFile.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Chakad.InquiryBranchFile.Builders.RequestModelBuilder.Properties;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryBranchFile
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.Chakad.InquiryBranchFile.Mediator>
    {
        [Theory]
        [MemberData(nameof(SayadId.InvalidModel), MemberType = typeof(SayadId))]
        public async Task MediateInFlow_GenerateInvalidSayadId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(ShahabId.InvalidModel), MemberType = typeof(ShahabId))]
        public async Task MediateInFlow_GenerateInvalidShahabId_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }



        [Theory]
        [MemberData(nameof(IdCode.InvalidModel), MemberType = typeof(IdCode))]
        public async Task MediateInFlow_GenerateInvalidIdCode_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(IdType.InvalidModel), MemberType = typeof(IdType))]
        public async Task MediateInFlow_GenerateInvalidIdType_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }



        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidInputRequest_SuccessResultInflow(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.SetExtraValue(InquiryBranchFileConsts.SignHeaderPayload, "HeaderCalculatorResult");
            AddApiOptions(DispatcherMessage);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            JsonConvert.DeserializeObject<InputRequest>(inputTest.RequestBody);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Contains(InquiryBranchFileConsts.Authorization, DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains(InquiryBranchFileConsts.JwsSignature, DispatcherMessage.RequestHeaders.Keys);
        }


        #region private


        private void AddApiOptions(DispatcherMessage dispatcherMessage)
        {
            dispatcherMessage.ApiOptions[InquiryBranchFileConsts.Certificate] = SystemSettings.RequestManagerOptions.MediatorOptions[InquiryBranchFileConsts.Certificate];
            dispatcherMessage.ApiOptions[InquiryBranchFileConsts.Username] = SystemSettings.RequestManagerOptions.MediatorOptions[InquiryBranchFileConsts.Username];
            dispatcherMessage.ApiOptions[InquiryBranchFileConsts.Password] = SystemSettings.RequestManagerOptions.MediatorOptions[InquiryBranchFileConsts.Password];
        }
        #endregion

    }
}
