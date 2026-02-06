using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Security.Cryptography;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Shares;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Models;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Builders.RequestModels;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Builders.RequestModels.Properties;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp
{
    public class MediateInFlow : MediatorInitializer<Mediator.Shaparak.Hub.RequestOtp.Mediator>
    {
        public MediateInFlow()
        {
            DispatcherMessage.ApiOptions.Add(MediatorConstTest.Username, "test");
            DispatcherMessage.ApiOptions.Add(MediatorConstTest.Password, "test");
            DispatcherMessage.ApiOptions.Add(MediatorConstTest.SecurityType, "1");
            DispatcherMessage.ApiOptions.Add(MediatorConstTest.TerminalTypes, "1,5,6,7");
            DispatcherMessage.ApiOptions.Add(MediatorConstTest.TransactionTypes, "0,1,2,3,4,5");
            DispatcherMessage.ApiOptions.Add(MediatorConstTest.PrivateKeyName, MediatorConstTest.PrivateKey);
        }
        #region INVALID SCENARIOS
        [Theory]
        [MemberData(nameof(TrackingNumberInputModels.InvalidData), MemberType = typeof(TrackingNumberInputModels))]
        public async Task MediateInFlow_GenerateInvalidTrackingNumber_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(CardIdInputModels.InvalidData), MemberType = typeof(CardIdInputModels))]
        public async Task MediateInFlow_GenerateInvalidCardId_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(SourcePANInputModels.InvalidData), MemberType = typeof(SourcePANInputModels))]
        public async Task MediateInFlow_GenerateInvalidSourcePAN_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(DestinationPANInputModels.InvalidData), MemberType = typeof(DestinationPANInputModels))]
        public async Task MediateInFlow_GenerateInvalidDestinationPAN_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(AmountInputModels.InvalidData), MemberType = typeof(AmountInputModels))]
        public async Task MediateInFlow_GenerateInvalidAmount_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(TransactionTypeInputModels.InvalidData), MemberType = typeof(TransactionTypeInputModels))]
        public async Task MediateInFlow_GenerateInvalidTransactionType_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(AcceptorCodeInputModels.InvalidData), MemberType = typeof(AcceptorCodeInputModels))]
        public async Task MediateInFlow_GenerateInvalidAcceptorCode_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(AcceptorNameInputModels.InvalidData), MemberType = typeof(AcceptorNameInputModels))]
        public async Task MediateInFlow_GenerateInvalidAcceptorName_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(TerminalNumberInputModels.InvalidData), MemberType = typeof(TerminalNumberInputModels))]
        public async Task MediateInFlow_GenerateInvalidTerminalNumber_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(TerminalTypeInputModels.InvalidData), MemberType = typeof(TerminalTypeInputModels))]
        public async Task MediateInFlow_GenerateInvalidTerminalType_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(ApprovalCodeInputModels.InvalidData), MemberType = typeof(ApprovalCodeInputModels))]
        public async Task MediateInFlow_GenerateInvalidApprovalCode_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(RefrenceNumberInputModels.InvalidData), MemberType = typeof(RefrenceNumberInputModels))]
        public async Task MediateInFlow_GenerateInvalidRefrenceNumber_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(SeqNumberInputModels.InvalidData), MemberType = typeof(SeqNumberInputModels))]
        public async Task MediateInFlow_GenerateInvalidSeqNumber_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(AccessAddressInputModels.InvalidData), MemberType = typeof(AccessAddressInputModels))]
        public async Task MediateInFlow_GenerateInvalidAccessAddress_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(IinInputModels.InvalidData), MemberType = typeof(IinInputModels))]
        public async Task MediateInFlow_GenerateInvalidIin_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);

        #endregion


        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidData_Success(InputTest inputTest)
        {
            var inputRequest = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            inputRequest.CardId = string.Empty;
            DispatcherMessage.BodyBytes = inputRequest.ToJson().ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString().ToJobject();
            GenerateSuccessInFlow(inputTest, actual);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Iin"), actual.GetJsonPropValue("iin"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RefrenceNumber"), actual.GetJsonPropValue("rrn"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ApprovalCode"), actual.GetJsonPropValue("approvalCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SeqNumber"), actual.GetJsonPropValue("stan"));

        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidDataSecurityKeyOne_Success(InputTest inputTest)
        {
            var inputRequest = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            inputRequest.CardId = string.Empty;
            DispatcherMessage.BodyBytes = inputRequest.ToJson().ConvertToBytes();
            DispatcherMessage.ApiOptions[MediatorConstTest.SecurityType] = "0";
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString().ToJobject();
            GenerateSuccessInFlow(inputTest, actual);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Iin"), actual.GetJsonPropValue("iin"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RefrenceNumber"), actual.GetJsonPropValue("rrn"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ApprovalCode"), actual.GetJsonPropValue("approvalCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SeqNumber"), actual.GetJsonPropValue("stan"));

        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidDataEmptyApprovalCode_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            inputRequest.ApprovalCode = string.Empty;
            inputRequest.CardId = string.Empty;
            DispatcherMessage.BodyBytes = inputRequest.ToJson().ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString().ToJobject();
            GenerateSuccessInFlow(inputTest, actual);
            Assert.Empty(actual.GetJsonPropValue("approvalCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Iin"), actual.GetJsonPropValue("iin"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RefrenceNumber"), actual.GetJsonPropValue("rrn"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SeqNumber"), actual.GetJsonPropValue("stan"));
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidDataEmptyRefrenceNumber_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            inputRequest.RefrenceNumber = string.Empty;
            inputRequest.CardId = string.Empty;
            DispatcherMessage.BodyBytes = inputRequest.ToJson().ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString().ToJobject();
            Assert.Empty(actual.GetJsonPropValue("rrn"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Iin"), actual.GetJsonPropValue("iin"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ApprovalCode"), actual.GetJsonPropValue("approvalCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SeqNumber"), actual.GetJsonPropValue("stan"));
            var authHeader = $"{DispatcherMessage.ApiOptions[MediatorConstTest.Username]}:{DispatcherMessage.ApiOptions[MediatorConstTest.Password]}";
            var basicAuth = $"Basic {authHeader.ConvertToBase64String()}";

            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal(basicAuth, DispatcherMessage.RequestHeaders[MediatorConstTest.Authorization].FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TrackingNumber"), actual.GetJsonPropValue("trackingNumber"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AcceptorCode"), actual.GetJsonPropValue("acceptorCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AcceptorName"), actual.GetJsonPropValue("acceptorName"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TerminalNumber"), actual.GetJsonPropValue("terminalNumber"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TerminalType"), actual.GetJsonPropValue("terminalType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccessAddress"), actual.GetJsonPropValue("accessAddress"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Amount"), actual.GetJsonPropValue("amount"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DestinationPAN"), actual.GetJsonPropValue("destinationPAN"));

            var sourcePan = !string.IsNullOrWhiteSpace(inputTest.RequestBody.GetJsonStrPropValue("SourcePAN"))
                    ? inputTest.RequestBody.GetJsonStrPropValue("SourcePAN")
                    : !string.IsNullOrWhiteSpace(inputTest.RequestBody.GetJsonStrPropValue("CardId")) ? inputTest.RequestBody.GetJsonStrPropValue("CardId") : string.Empty;
            var securityFactor = GenerateSecurityFactor(inputRequest, sourcePan);
            Assert.Equal(securityFactor, actual.GetJsonPropValue("securityFactor"));
            Assert.Equal(DispatcherMessage.ApiOptions[MediatorConstTest.SecurityType], actual.GetJsonPropValue("securityType"));
            Assert.Equal(sourcePan, actual.GetJsonPropValue("sourcePAN"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransactionType"), actual.GetJsonPropValue("transactionType"));
        }
        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessfulModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidDataEmptyIin_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            inputRequest.Iin = string.Empty;
            inputRequest.CardId = string.Empty;
            DispatcherMessage.BodyBytes = inputRequest.ToJson().ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString().ToJobject();
            GenerateSuccessInFlow(inputTest, actual);
            Assert.Empty(actual.GetJsonPropValue("iin"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SeqNumber"), actual.GetJsonPropValue("stan"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RefrenceNumber"), actual.GetJsonPropValue("rrn"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ApprovalCode"), actual.GetJsonPropValue("approvalCode"));
        }
        [Theory]
        [MemberData(nameof(SeqNumberInputModels.ValidData), MemberType = typeof(SeqNumberInputModels))]
        public async Task MediateInFlow_ValidDataNullSeqNumber_SuccessInflow(InputTest inputTest)
        {
            var inputRequest = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            DispatcherMessage.BodyBytes = inputRequest.ToJson().ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            var actual = DispatcherMessage.SecondaryBodyBytes?.ConvertToString().ToJobject();
            GenerateSuccessInFlow(inputTest, actual);
            Assert.Empty(actual.GetJsonPropValue("stan"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Iin"), actual.GetJsonPropValue("iin"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("ApprovalCode"), actual.GetJsonPropValue("approvalCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("RefrenceNumber"), actual.GetJsonPropValue("rrn"));
        }

        #region PRIVATE METHODS

        private void GenerateSuccessInFlow(InputTest inputTest, JObject actual)
        {
            var authHeader = $"{DispatcherMessage.ApiOptions[MediatorConstTest.Username]}:{DispatcherMessage.ApiOptions[MediatorConstTest.Password]}";
            var basicAuth = $"Basic {authHeader.ConvertToBase64String()}";

            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
            Assert.Equal(MediatorConstTest.JsonContentType, DispatcherMessage.ContentType);
            Assert.Equal(HttpMethodType.Post, DispatcherMessage.HttpMethod);
            Assert.Equal(basicAuth, DispatcherMessage.RequestHeaders[MediatorConstTest.Authorization].FirstOrDefault());
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TrackingNumber"), actual.GetJsonPropValue("trackingNumber"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AcceptorCode"), actual.GetJsonPropValue("acceptorCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AcceptorName"), actual.GetJsonPropValue("acceptorName"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TerminalNumber"), actual.GetJsonPropValue("terminalNumber"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TerminalType"), actual.GetJsonPropValue("terminalType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccessAddress"), actual.GetJsonPropValue("accessAddress"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Amount"), actual.GetJsonPropValue("amount"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DestinationPAN"), actual.GetJsonPropValue("destinationPAN"));

            var sourcePan = !string.IsNullOrWhiteSpace(inputTest.RequestBody.GetJsonStrPropValue("SourcePAN"))
                    ? inputTest.RequestBody.GetJsonStrPropValue("SourcePAN")
                    : !string.IsNullOrWhiteSpace(inputTest.RequestBody.GetJsonStrPropValue("CardId")) ? inputTest.RequestBody.GetJsonStrPropValue("CardId") : string.Empty;
            var inputRequest = inputTest.RequestBody.JsonDeserialize<InputRequestTest>();
            var secType = DispatcherMessage.ApiOptions[MediatorConstTest.SecurityType];
            var securityFactor = secType == "1"
                     ? GenerateSecurityFactor(inputRequest, sourcePan)
                     : string.Empty;
            Assert.Equal(securityFactor, actual.GetJsonPropValue("securityFactor"));
            Assert.Equal(DispatcherMessage.ApiOptions[MediatorConstTest.SecurityType], actual.GetJsonPropValue("securityType"));
            Assert.Equal(sourcePan, actual.GetJsonPropValue("sourcePAN"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TransactionType"), actual.GetJsonPropValue("transactionType"));

        }
        private async Task GenerateUnsuccessEndPoint(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV08.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }
        private string GenerateSecurityFactor(InputRequestTest inputRequest, string sourcePan)
        {
            var rrn = !string.IsNullOrWhiteSpace(inputRequest.RefrenceNumber) ? inputRequest.RefrenceNumber : "null";
            var stan = inputRequest.SeqNumber != null ? inputRequest.SeqNumber.ToString() : "null";

            var dataToSign = $"{inputRequest.TrackingNumber}|{sourcePan}|{inputRequest.DestinationPAN}|{inputRequest.Amount}|{inputRequest.TransactionType}|{inputRequest.AcceptorCode}|{inputRequest.TerminalNumber}|{inputRequest.TerminalType}|{inputRequest.AccessAddress}|{rrn}|{stan}|";
            string signedData = SignDate(dataToSign);
            return signedData;
        }

        private string SignDate(string dataToSign)
        {
            var dataBytes = dataToSign.ConvertToBytes();
            var privateKey = DispatcherMessage.ApiOptions[MediatorConstTest.PrivateKeyName];

            byte[] signData;
            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                rsa.FromXmlString(privateKey);
                signData = rsa.SignData(dataBytes, CryptoConfig.MapNameToOID("SHA256"));
            }
            return Convert.ToBase64String(signData);
        }
        #endregion
    }
}
