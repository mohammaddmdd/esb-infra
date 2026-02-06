using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using Mediator.Ex.Chakad.ChequeIssue.Callback.Order.Models;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCallbackOrder.Builders.RequestModelBuilder.Properties;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCallbackOrder.CustomMockRequestManager;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCallbackOrder.Builders.RequestModelBuilder;
using Mediator.Ex.Chakad.ChequeIssue.Callback.Order.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCallbackOrder
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Chakad.ChequeIssue.Callback.Order.Mediator>
    {
        public MediateInFlow()
        {
            RequestManager = new CustomRequestManager();
        }

        [Theory]
        [MemberData(nameof(SignatureTest.InvalidModel), MemberType = typeof(SignatureTest))]
        public async Task MediateInFlow_GenerateInvalidActivationSignatureTest_ThrowsException(InputTest inputTest) => await AssertException(inputTest);


        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_GenerateValidModel_SuccessInflow(InputTest inputTest)
        {
            var input = $@"";
            if (!string.IsNullOrWhiteSpace(input))
                inputTest.RequestBody = input;

            DispatcherMessage.RequestResponse.RequestUri = new Uri($"http://10.100.8.22:12000/Chakad/ChequeIssueCallback?ChakadChequeIssue={RandomGenerator.StringMaker.Get()}");
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.IsPreMediationStep);
            var inputReq = DispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<DigitalSignatureInputRequest>();
            var actualOutput = DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.EX.CHAKAD.CHEQUEISSUE").JsonDeserialize<ChequeIssueInputRequest>();
            BaseRequestModelBuilder.ChequeIssueCachedInputRequestTest.ChequeIssueInputRequest.Sign.Cms = inputReq.Signature;
            var compareResult = ObjectComparer.Compare(actualOutput, BaseRequestModelBuilder.ChequeIssueCachedInputRequestTest.ChequeIssueInputRequest);
            Assert.Empty(compareResult);

            foreach (var item in BaseRequestModelBuilder.ChequeIssueCachedInputRequestTest.RequestHeaders)
            {
                Assert.Contains(item.Key, DispatcherMessage.RequestHeaders.Keys);
            }
        }

        #region PrivateMethods

        private async Task AssertException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = DispatcherMessage.EndPointResponse.JsonDeserialize<EsbStandardUnsuccessResponse>();
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                {
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                    Assert.Contains(actual.ErrorList, e => e.ParamName.Equals(errorPath));
                }
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        #endregion
    }
}

