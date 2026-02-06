using Xunit;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Models;
using Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Shared;
using Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Builders.RequestModelBuilder;
using Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Builders.RequestModelBuilder.Properties;
using Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Builders.RequestModelBuilder.Properties.HolderProperties;
using Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Builders.RequestModelBuilder.Properties.ReceiverProperties;
using Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Builders.RequestModelBuilder.Properties.TransferProperties;
using Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Builders.RequestModelBuilder.Properties.RealSignerProperties;
using Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Builders.RequestModelBuilder.Properties.ChequeSignerProperties;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer
{
    public class MediateInFlow : MediatorInitializer<Mediator.Ex.Chakad.ChequeTransfer.Mediator>
    {
        #region CHEQUE SIGNER
        [Theory]
        [MemberData(nameof(LegalStampChequeSigner.InvalidModel), MemberType = typeof(LegalStampChequeSigner))]
        public async Task MediateInFlow_GenerateInvalidLegalStampChequeSigner_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(Signer.InvalidModel), MemberType = typeof(Signer))]
        public async Task MediateInFlow_GenerateInvalidSigner_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        #endregion

        #region REAL SIGNER
        [Theory]
        [MemberData(nameof(IdTypeSigner.InvalidModel), MemberType = typeof(IdTypeSigner))]
        public async Task MediateInFlow_GenerateInvalidIdTypeSigner_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(IdCodeSigner.InvalidModel), MemberType = typeof(IdCodeSigner))]
        public async Task MediateInFlow_GenerateInvalidIdCodeSigner_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(ShahabIdSigner.InvalidModel), MemberType = typeof(ShahabIdSigner))]
        public async Task MediateInFlow_GenerateInvalidShahabIdSigner_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        #endregion
        
        #region RECEIVERS
        [Theory]
        [MemberData(nameof(Name.InvalidModel), MemberType = typeof(Name))]
        public async Task MediateInFlow_GenerateInvalidName_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(IdTypeReceiver.InvalidModel), MemberType = typeof(IdTypeReceiver))]
        public async Task MediateInFlow_GenerateInvalidIdTypeReceiver_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(IdCodeReceiver.InvalidModel), MemberType = typeof(IdCodeReceiver))]
        public async Task MediateInFlow_GenerateInvalidIdCodeReceiver_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(ShahabIdReceiver.InvalidModel), MemberType = typeof(ShahabIdReceiver))]
        public async Task MediateInFlow_GenerateInvalidShahabIdReceiver_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        #endregion

        #region TRANSFER
        [Theory]
        [MemberData(nameof(Transfer.InvalidModel), MemberType = typeof(Transfer))]
        public async Task MediateInFlow_GenerateInvalidTransfer_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(SayadId.InvalidModel), MemberType = typeof(SayadId))]
        public async Task MediateInFlow_GenerateInvalidSayadId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(Holder.InvalidModel), MemberType = typeof(Holder))]
        public async Task MediateInFlow_GenerateInvalidHolder_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);


        [Theory]
        [MemberData(nameof(ChequeSigners.InvalidModel), MemberType = typeof(ChequeSigners))]
        public async Task MediateInFlow_GenerateInvalidChequeSigners_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(AcceptTransfer.InvalidModel), MemberType = typeof(AcceptTransfer))]
        public async Task MediateInFlow_GenerateInvalidAcceptTransfer_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(Description.InvalidModel), MemberType = typeof(Description))]
        public async Task MediateInFlow_GenerateInvalidDescription_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(GiveBack.InvalidModel), MemberType = typeof(GiveBack))]
        public async Task MediateInFlow_GenerateInvalidGiveBack_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(Reason.InvalidModel), MemberType = typeof(Reason))]
        public async Task MediateInFlow_GenerateInvalidReason_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(ToIban.InvalidModel), MemberType = typeof(ToIban))]
        public async Task MediateInFlow_GenerateInvalidToIban_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        #endregion

        #region HOLDER

        [Theory]
        [MemberData(nameof(ShahabId.InvalidModel), MemberType = typeof(ShahabId))]
        public async Task MediateInFlow_GenerateInvalidShahabId_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);

        [Theory]
        [MemberData(nameof(IdCode.InvalidModel), MemberType = typeof(IdCode))]
        public async Task MediateInFlow_GenerateInvalidIdCode_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        [Theory]
        [MemberData(nameof(IdType.InvalidModel), MemberType = typeof(IdType))]
        public async Task MediateInFlow_GenerateInvalidIdType_ThrowsException(InputTest inputTest) => await GenerateInvalidTest(inputTest);
        #endregion
        
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_SuccessfulRequest_Successful(InputTest inputTest)
        {
            var inputRequest = $"";
            if (string.IsNullOrWhiteSpace(inputRequest))
                inputRequest = inputTest.RequestBody;

            DispatcherMessage.SetExtraValue(ChakadChequeTransferConsts.Payload, ChakadChequeTransferConsts.HeaderCalculator);
            DispatcherMessage.ApiOptions.Add(ChakadChequeTransferConsts.ChakadCertificate, SystemSettings.RequestManagerOptions.MediatorOptions[ChakadChequeTransferConsts.ChakadCertificate]);
            DispatcherMessage.ApiOptions.Add(ChakadChequeTransferConsts.ChakadUserName, SystemSettings.RequestManagerOptions.MediatorOptions[ChakadChequeTransferConsts.ChakadUserName]);
            DispatcherMessage.ApiOptions.Add(ChakadChequeTransferConsts.ChakadPassword, SystemSettings.RequestManagerOptions.MediatorOptions[ChakadChequeTransferConsts.ChakadPassword]);
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputRequest);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var expected = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            Assert.NotNull(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Equal(ChakadChequeTransferConsts.JsonContentType, DispatcherMessage.ContentType);
            Assert.Contains(ChakadChequeTransferConsts.Authorization, DispatcherMessage.RequestHeaders.Keys);
            Assert.Contains(ChakadChequeTransferConsts.JwsSignature, DispatcherMessage.RequestHeaders.Keys);

            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString();
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("transfer"), actual.GetJsonStrPropValue("transfer"));           
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("transfer.sayadId"), actual.GetJsonStrPropValue("transfer.sayadId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("transfer.holder"), actual.GetJsonStrPropValue("transfer.holder"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("transfer.receivers"), actual.GetJsonStrPropValue("transfer.receivers"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("transfer.signers"), actual.GetJsonStrPropValue("transfer.signers"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("transfer.acceptTransfer"), actual.GetJsonStrPropValue("transfer.acceptTransfer"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("transfer.description"), actual.GetJsonStrPropValue("transfer.description"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("transfer.giveBack"), actual.GetJsonStrPropValue("transfer.giveBack"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("transfer.reason"), actual.GetJsonStrPropValue("transfer.reason"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("transfer.toIban"), actual.GetJsonStrPropValue("transfer.toIban"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("transfer.holder.shahabId"), actual.GetJsonStrPropValue("transfer.holder.shahabId"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("transfer.holder.idCode"), actual.GetJsonStrPropValue("transfer.holder.idCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("transfer.holder.idType"), actual.GetJsonStrPropValue("transfer.holder.idType"));

            var receiversCount = expected.Transfer.Receivers.Count();
            for (int i = 0; i < receiversCount; i++)
            {
                var firstExpectedReceiver = inputTest.RequestBody.GetJsonStrPropValue($"transfer.receivers[{i}]");
                var firstActualReceiver = inputTest.RequestBody.GetJsonStrPropValue($"transfer.receivers[{i}]");

                Assert.Equal(firstExpectedReceiver.GetJsonStrPropValue("name"), firstActualReceiver.GetJsonStrPropValue("name"));
                Assert.Equal(firstExpectedReceiver.GetJsonStrPropValue("shahabId"), firstActualReceiver.GetJsonStrPropValue("shahabId"));
                Assert.Equal(firstExpectedReceiver.GetJsonStrPropValue("idCode"), firstActualReceiver.GetJsonStrPropValue("idCode"));
                Assert.Equal(firstExpectedReceiver.GetJsonStrPropValue("idType"), firstActualReceiver.GetJsonStrPropValue("idType"));
            }

            var signerCount = expected.Transfer.Signers.Count();
            for (int i = 0; i < signerCount; i++)
            {
                var firstExpectedSigner = inputTest.RequestBody.GetJsonStrPropValue($"transfer.signers[{i}]");
                var firstActualSigner = inputTest.RequestBody.GetJsonStrPropValue($"transfer.signers[{i}]");
                Assert.Equal(firstExpectedSigner.GetJsonStrPropValue("signer"), firstActualSigner.GetJsonStrPropValue("signer"));
                Assert.Equal(firstExpectedSigner.GetJsonStrPropValue("legalStamp"), firstActualSigner.GetJsonStrPropValue("legalStamp"));

                var expectedRealSigner = inputTest.RequestBody.GetJsonStrPropValue($"transfer.signers[{i}].signer");
                var actualRealSigner = inputTest.RequestBody.GetJsonStrPropValue($"transfer.signers[{i}].signer");

                Assert.Equal(expectedRealSigner.GetJsonStrPropValue("shahabId"), actualRealSigner.GetJsonStrPropValue("shahabId"));
                Assert.Equal(expectedRealSigner.GetJsonStrPropValue("idCode"), actualRealSigner.GetJsonStrPropValue("idCode"));
                Assert.Equal(expectedRealSigner.GetJsonStrPropValue("idType"), actualRealSigner.GetJsonStrPropValue("idType"));
            }

        }

        #region PRIVATE METHODS

        private async Task GenerateInvalidTest(InputTest inputTest)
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
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(errorPath, actual.ErrorList.Select(x => x.ParamPath));
            }
        }

        #endregion
    }
}
