using System;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Builders.RequestModels;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Builders.RequestModels.Properties;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Models;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Builders.RequestModels.Properties.Holder;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Builders.RequestModels.Properties.Receivers;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Builders.RequestModels.Properties.Signer;
using Mediator.Pichak.TransferCheque.Models;
using Test.Unit.Shared.Helpers;

namespace Test.Unit.Mediators.Cbi.Pichak.TransferCheque
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Pichak.TransferCheque.Mediator>
    {
        [Theory, MemberData(nameof(HolderProperty.InvalidTheories), MemberType = typeof(HolderProperty))]
        public async Task MediateInFlow_GenerateInvalidHolder_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(HolderShahabIdProperty.InvalidTheories), MemberType = typeof(HolderShahabIdProperty))]
        public async Task MediateInFlow_GenerateInvalidHolderShahabId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(HolderIdCodeProperty.InvalidTheories), MemberType = typeof(HolderIdCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidHolderIdCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(HolderIdTypeProperty.InvalidTheories), MemberType = typeof(HolderIdTypeProperty))]
        public async Task MediateInFlow_GenerateInvalidHolderIdType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(ReceiversProperty.ValidTheories), MemberType = typeof(ReceiversProperty))]
        public async Task MediateInFlow_GenerateValidReceivers_Successfull(InputTest inputTest) => await GenerateValidTest(inputTest);

        [Theory, MemberData(nameof(ReceiversNameProperty.InvalidTheories), MemberType = typeof(ReceiversNameProperty))]
        public async Task MediateInFlow_GenerateInvalidReceiversName_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(ReceiversShahabIdProperty.InvalidTheories), MemberType = typeof(ReceiversShahabIdProperty))]
        public async Task MediateInFlow_GenerateInvalidReceiversShahabId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(ReceiversIdCodeProperty.InvalidTheories), MemberType = typeof(ReceiversIdCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidReceiversIdCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(ReceiversIdTypeProperty.InvalidTheories), MemberType = typeof(ReceiversIdTypeProperty))]
        public async Task MediateInFlow_GenerateInvalidReceiversIdType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(SignersProperty.InValidTheories), MemberType = typeof(SignersProperty))]
        public async Task MediateInFlow_GenerateInvalidSigners_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(SignerProperty.InValidTheories), MemberType = typeof(SignerProperty))]
        public async Task MediateInFlow_GenerateInvalidSigner_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(SignerNameProperty.InvalidTheories), MemberType = typeof(SignerNameProperty))]
        public async Task MediateInFlow_GenerateInvalidSignerName_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(SignerShahabIdProperty.InvalidTheories), MemberType = typeof(SignerShahabIdProperty))]
        public async Task MediateInFlow_GenerateInvalidSignerShahabId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(SignerIdCodeProperty.InvalidTheories), MemberType = typeof(SignerIdCodeProperty))]
        public async Task MediateInFlow_GenerateInvalidSignerIdCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(SignerIdTypeProperty.InvalidTheories), MemberType = typeof(SignerIdTypeProperty))]
        public async Task MediateInFlow_GenerateInvalidSignerIdType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(SayadIdProperty.InvalidTheories), MemberType = typeof(SayadIdProperty))]
        public async Task MediateInFlow_GenerateInvalidSayadId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(AcceptTransferProperty.InvalidTheories), MemberType = typeof(AcceptTransferProperty))]
        public async Task MediateInFlow_GenerateInvalidAcceptTransfer_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(GiveBackProperty.ValidTheories), MemberType = typeof(GiveBackProperty))]
        public async Task MediateInFlow_GenerateValidGiveBack_Successfull(InputTest inputTest) => await GenerateValidTest(inputTest);

        [Theory, MemberData(nameof(DescriptionProperty.InvalidTheories), MemberType = typeof(DescriptionProperty))]
        public async Task MediateInFlow_GenerateInvalidDescription_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(ToIbanProperty.InvalidTheories), MemberType = typeof(ToIbanProperty))]
        public async Task MediateInFlow_GenerateInvalidToIban_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory, MemberData(nameof(ReasonProperty.InvalidTheories), MemberType = typeof(ReasonProperty))]
        public async Task MediateInFlow_GenerateInvalidReason_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);


        [Theory, MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successfull(InputTest inputTest) => await GenerateValidTest(inputTest);

        #region PrivateMethods

        public async Task GenerateValidTest(InputTest inputTest)
        {
            var inputRequest = $@"";
            if (string.IsNullOrWhiteSpace(inputRequest))
            {
                inputRequest = inputTest.RequestBody;
            }

            DispatcherMessage.SetExtraValue("PichakSignHeaderPayload", RandomGenerator.StringMaker.Get(10));
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("x-jws-signature"));

            var actual = DispatcherMessage.SecondaryBodyBytes.ConvertToString().JsonDeserialize<OutputRequest>();
            var expected = OutputRequestTest.Create(inputTest.RequestBody.JsonDeserialize<InputRequestTest>());
            var response = ObjectComparer.Compare(actual, expected);
            Assert.True(response.Count == 0);
        }

        public async Task GenerateInvalidTest(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputTest.RequestBody);
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                var actual = await MockExceptionHandlerV07.SetEsbStandard(ex, DispatcherMessage, RequestManager);

                Assert.Equal("application/json", DispatcherMessage.ContentType);
                Assert.False(actual.IsSuccess);
                foreach (var code in inputTest.RsCode)
                {
                    Assert.Contains(code, actual.ErrorList.Select(e => e.Code));
                }
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                Assert.Contains(errorPath, actual.ErrorList.Select(e => e.ParamPath));
            }
        }

        #endregion
    }
}
