using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Builders.RequestHeaderBuilder;
using Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Shared;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Builders.RequestModelBuilder.InputRequestModelBuilder.Properties;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Helpers;
using Test.Unit.Shared.Helpers;
using Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer.Models;
namespace Test.Unit.Mediators.Cbi.Pichak.InquiryTransfer
{
    public class MediateInFlow : MediatorInitializer<Mediator.Pichak.InquiryTransfer.Mediator>
    {

        #region InvalidTheories

        [Theory, MemberData(nameof(SayadIdInputModels.InvalidTheories), MemberType = typeof(SayadIdInputModels))]
        public async Task MediateInFlow_GenerateInvalidSayadId_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheories(inputTest);

        [Theory, MemberData(nameof(ShahabIdInputModels.InvalidTheories), MemberType = typeof(ShahabIdInputModels))]
        public async Task MediateInFlow_GenerateInvalidShahabId_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheories(inputTest);

        [Theory, MemberData(nameof(IdCodeInputModels.InvalidTheories), MemberType = typeof(IdCodeInputModels))]
        public async Task MediateInFlow_GenerateInvalidIdCode_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheories(inputTest);

        [Theory, MemberData(nameof(IdTypeInputModels.InvalidTheories), MemberType = typeof(IdTypeInputModels))]
        public async Task MediateInFlow_GenerateInvalidIdType_ThrowsException(InputTest inputTest) => await ExecuteInvalidTheories(inputTest);

        #endregion

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfullyTheory), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successful(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.SetExtraValue(InquiryTransferConsts.PichakSignHeaderPayloadKey, InquiryTransferConsts.PichakSignHeaderPayloadValue);

            AddApiOptions();

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal(InquiryTransferConsts.applicationJson, DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);

            CompareHeader();
            CompareOutputModels(inputTest.RequestBody);
        }

        #region PrivateMethods
        private async Task ExecuteInvalidTheories(InputTest inputTest)
        {
            try
            {
                CalculateHeaders();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        private void AddApiOptions()
        {
            DispatcherMessage.ApiOptions[InquiryTransferConsts.PichakCertificateKey] = SystemSettings.RequestManagerOptions.MediatorOptions[InquiryTransferConsts.PichakCertificateKey];
            DispatcherMessage.ApiOptions[InquiryTransferConsts.PichakUserNameKey] = SystemSettings.RequestManagerOptions.MediatorOptions[InquiryTransferConsts.PichakUserNameKey];
            DispatcherMessage.ApiOptions[InquiryTransferConsts.PichakPasswordKey] = SystemSettings.RequestManagerOptions.MediatorOptions[InquiryTransferConsts.PichakPasswordKey];
        }
        private void CompareHeader()
        {
            Assert.Contains(InquiryTransferConsts.AuthorizationKey, DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains(InquiryTransferConsts.XJwsSignatureKey, DispatcherMessage.RequestHeaders.Keys);

            var expectedAuth = CreateAuthHeader();
            var actualAuth = DispatcherMessage.RequestHeaders.FirstOrDefault(h => h.Key.Equals(InquiryTransferConsts.AuthorizationKey));
            Assert.Equal(expectedAuth, actualAuth.Value.First());
        }
        private void CompareOutputModels(string body)
        {
            Dictionary<string, string> requestProperties = new Dictionary<string, string>()
            {
                { PropertyPathHelper.GetFullPath<TestInputRequest>(x => x.SayadId),PropertyPathHelper.GetFullPath<TestOutputRequest>(x => x.sayadId) },
                { PropertyPathHelper.GetFullPath<TestInputRequest>(x => x.ShahabId),PropertyPathHelper.GetFullPath<TestOutputRequest>(x => x.shahabId) },
                { PropertyPathHelper.GetFullPath<TestInputRequest>(x => x.IdCode),PropertyPathHelper.GetFullPath<TestOutputRequest>(x => x.idCode) },
                { PropertyPathHelper.GetFullPath<TestInputRequest>(x => x.IdType),PropertyPathHelper.GetFullPath<TestOutputRequest>(x => x.idType) },
            };

            var expectedOutput = body.ToJobject();
            var actualOutput = DispatcherMessage.SecondaryBodyBytes.ConvertToString().ToJobject();

            using (PropertyCompareHelper propertyCompareHelper =
                new PropertyCompareHelper(requestProperties, expectedOutput.GetJsonPropValue, actualOutput.GetJsonPropValue))
            {
                propertyCompareHelper.Compare();
            }
        }
        private void CalculateHeaders()
        {
            var headers = new Dictionary<string, string[]>
            {
                { InquiryTransferConsts.CallerTerminalNameKey, new string[] { InquiryTransferConsts.CallerTerminalName } },
                { InquiryTransferConsts.CallerBranchCodeKey, new string[] { InquiryTransferConsts.CallerBranchCode } },
                { InquiryTransferConsts.CallerBranchUserNameKey, new string[] { InquiryTransferConsts.CallerBranchUserName } },
                { InquiryTransferConsts.CustomerAuthStatusKey, new string[] { InquiryTransferConsts.CustomerAuthStatus } },
                { InquiryTransferConsts.ApiVersionKey, new string[] { InquiryTransferConsts.ApiVersion } }
            };
            RequestHeaderHelper.AddHeaders(DispatcherMessage, headers);
        }
        private string CreateAuthHeader()
        {
            var auth = $"{InquiryTransferConsts.PichakUserNameValue}:{InquiryTransferConsts.PichakPasswordValue}";
            return $"{InquiryTransferConsts.AuthorizationType} {Convert.ToBase64String(auth.ConvertToBytes())}";
        }
        #endregion
    }
}
