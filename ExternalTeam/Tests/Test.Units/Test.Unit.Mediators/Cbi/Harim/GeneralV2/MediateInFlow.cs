using Xunit;
using System;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Globalization;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Security.Cryptography;
using Mediator.Harim.General.v2.Shares;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Options;
using Test.Unit.Mediators.Cbi.Harim.GeneralV2.Builders.RequestModel;
using Test.Unit.Mediators.Cbi.Harim.GeneralV2.Builders.RequestModel.Properties;
using Test.Unit.Mediators.Cbi.Harim.GeneralV2.Shares;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Test.Unit.Mediators.Cbi.Harim.GeneralV2
{
    public class MediateInFlow : MediatorInitializer<Mediator.Harim.General.v2.Mediator>
    {
        #region InvalidData
        [Theory]
        [MemberData(nameof(OtpRequesterId.InFlowInvalidData), MemberType = typeof(OtpRequesterId))]
        public async Task MediateInFlow_GenerateInvalidOtpRequesterId_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(AcceptorTerminalId.InFlowInvalidData), MemberType = typeof(AcceptorTerminalId))]
        public async Task MediateInFlow_GenerateInvalidAcceptorTerminalId_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(Amount.InFlowInvalidData), MemberType = typeof(Amount))]
        public async Task MediateInFlow_GenerateInvalidAmount_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(PayeeCard.InFlowInvalidData), MemberType = typeof(PayeeCard))]
        public async Task MediateInFlow_GenerateInvalidPayeeCard_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(CardNumber.InvalidData), MemberType = typeof(CardNumber))]
        public async Task MediateInFlow_GenerateInvalidCardNumber_ThrowsException(InputTest inputTest) => await GenerateUnsuccessEndPoint(inputTest);
        [Theory]
        [MemberData(nameof(SendSMS.InFlowInvalidData), MemberType = typeof(SendSMS))]
        public async Task MediateInFlow_GenerateInvalidSendSMS_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Equal("application/json", DispatcherMessage.ContentType);
            }
        }
        [Theory]
        [MemberData(nameof(Builders.RequestModel.Properties.GetOtpType.InFlowInvalidData), MemberType = typeof(Builders.RequestModel.Properties.GetOtpType))]
        public async Task MediateInFlow_GenerateInvalidGetOtpType_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                Assert.Equal("application/json", DispatcherMessage.ContentType);
            }
        }

        #endregion
        [Theory]
        [MemberData(nameof(CardNumber.TavonTosanValidData), MemberType = typeof(CardNumber))]
        public async Task MediateInFlow_ValidDataTavonTosan_Success(InputTest inputTest)
        {
            var qExecutorZone = new QueueExecutorZone
            {
                QueueName = "Mz"
            };
            DispatcherMessage.RequestZones.Add(qExecutorZone);
            DispatcherMessage.ApiKey = "11111111-1111-1111-1111-111111111111";
            SystemSettings.RequestManagerOptions.MediatorOptions["FirstBin"] = "50290819";
            var mediatorOptions = await RequestManager.GetMediatorServiceOptions();
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            var tavonData = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            Assert.Equal(GenerateOtpConst.RequestOtpV1MethodName, DispatcherMessage.EndPointModel.MethodName);
            Assert.Equal(MethodType.Tosan, DispatcherMessage.GetExtraValue<MethodType>(GenerateOtpConst.MethodType));
            Assert.Equal("Dmz", (DispatcherMessage.RequestZones[DispatcherMessage.MediatorIndex]).ToString());
            Assert.NotEmpty(DispatcherMessage.RequestHeaders["Signature"]);
            Assert.NotEmpty(DispatcherMessage.RequestHeaders["SignedHeaders"]);
            Assert.NotEmpty(DispatcherMessage.RequestHeaders["host"]);
            Assert.Equal(mediatorOptions[GenerateOtpConst.TosanHostName], DispatcherMessage.RequestHeaders["host"].First());
            Assert.NotEmpty(DispatcherMessage.RequestHeaders["Authorization"].First());
            var authorization = GetBasicAuth(mediatorOptions[GenerateOtpConst.TosanSharedSecret], mediatorOptions[GenerateOtpConst.TosanHarimUserName]);
            Assert.Equal(authorization, DispatcherMessage.RequestHeaders["Authorization"].First());
            Assert.Equal("application/json", DispatcherMessage.RequestHeaders["Accept"].First());
            Assert.Equal(mediatorOptions[GenerateOtpConst.TosanHarimUrl], DispatcherMessage.EndPointModel.EndPointUri);
            Assert.NotEmpty(tavonData.GetJsonStrPropValue("correlationId"));
            Assert.NotEmpty(tavonData.GetJsonStrPropValue("trace"));
            Assert.Empty(tavonData.GetJsonStrPropValue("encOtpRequestData.encryptedKey"));
            Assert.Empty(tavonData.GetJsonStrPropValue("encOtpRequestData.encryptedData"));
            Assert.Empty(tavonData.GetJsonStrPropValue("encOtpRequestData.iv"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Amount"), tavonData.GetJsonStrPropValue("amount"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Acquire"), tavonData.GetJsonStrPropValue("acquire"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TerminalTypeCode"), tavonData.GetJsonStrPropValue("terminalTypeCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Action"), tavonData.GetJsonStrPropValue("prCode"));
            Assert.Equal(mediatorOptions[GenerateOtpConst.HarimMcc], tavonData.GetJsonStrPropValue("mcc"));
            Assert.Equal(DispatcherMessage.ClientId.ToSafeString(), tavonData.GetJsonStrPropValue("cardAcceptorId"));
            Assert.Empty(tavonData.GetJsonStrPropValue("cardAcceptorName"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CardAcceptorUrl"), tavonData.GetJsonStrPropValue("cardAcceptorUrl"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CardAcceptorEmail"), tavonData.GetJsonStrPropValue("cardAcceptorEmail"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CardAcceptorTel"), tavonData.GetJsonStrPropValue("cardAcceptorTel"));
        }
        [Theory]
        [MemberData(nameof(CardNumber.TavonTosanValidData), MemberType = typeof(CardNumber))]
        public async Task MediateInFlow_ValidDataAcquiry_Success(InputTest inputTest)
        {
            var qExecutorZone = new QueueExecutorZone
            {
                QueueName = "Mz"
            };
            DispatcherMessage.RequestZones.Add(qExecutorZone);
            DispatcherMessage.ApiKey = "11111111-1111-1111-1111-111111111111";
            var mediatorOptions = await RequestManager.GetMediatorServiceOptions();
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            var secondary = DispatcherMessage.SecondaryBodyBytes.ConvertToString();
            Assert.Empty(DispatcherMessage.EndPointModel.MethodName);
            Assert.Equal(MethodType.Acquiry, DispatcherMessage.GetExtraValue<MethodType>(GenerateOtpConst.MethodType));
            Assert.Equal("Dmz", DispatcherMessage.RequestZones[DispatcherMessage.MediatorIndex].ToString());
            Assert.NotEmpty(DispatcherMessage.RequestHeaders["Signature"]);
            Assert.NotEmpty(DispatcherMessage.RequestHeaders["SignedHeaders"]);
            Assert.NotEmpty(DispatcherMessage.RequestHeaders["host"]);
            Assert.Equal(mediatorOptions[GenerateOtpConst.HostName], DispatcherMessage.RequestHeaders["host"].First());
            Assert.NotEmpty(DispatcherMessage.RequestHeaders["Authorization"].First());
            // in the authorization use dateTime.Now and for this reason we can not compare this authorization with our header in mediator
            Assert.Equal("application/json", DispatcherMessage.RequestHeaders["Accept"].First());
            Assert.Equal(mediatorOptions[GenerateOtpConst.HarimUrlV2], DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Empty(secondary.GetJsonStrPropValue("correlationId"));
            Assert.NotEmpty(secondary.GetJsonStrPropValue("trace"));
            Assert.Empty(secondary.GetJsonStrPropValue("encOtpRequestData.encryptedKey"));
            Assert.Empty(secondary.GetJsonStrPropValue("encOtpRequestData.encryptedData"));
            Assert.Empty(secondary.GetJsonStrPropValue("encOtpRequestData.iv"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Amount"), secondary.GetJsonStrPropValue("amount"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Acquire"), secondary.GetJsonStrPropValue("acquire"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("TerminalTypeCode"), secondary.GetJsonStrPropValue("terminalTypeCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Action"), secondary.GetJsonStrPropValue("prCode"));
            Assert.Equal(mediatorOptions[GenerateOtpConst.HarimMcc], secondary.GetJsonStrPropValue("mcc"));
            Assert.Equal(DispatcherMessage.ClientId.ToSafeString(), secondary.GetJsonStrPropValue("cardAcceptorId"));
            Assert.Empty(secondary.GetJsonStrPropValue("cardAcceptorName"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CardAcceptorUrl"), secondary.GetJsonStrPropValue("cardAcceptorUrl"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CardAcceptorEmail"), secondary.GetJsonStrPropValue("cardAcceptorEmail"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("CardAcceptorTel"), secondary.GetJsonStrPropValue("cardAcceptorTel"));
        }
        [Fact]
        public async Task MediateInFlow_ValidDataSendSMSTrueIssuary_Success()
        {
            var inputTest = BaseRequestModelBuilder.BuildValidModel(HarimConst.PasargadCardNumber).ToJson();
            DispatcherMessage.ApiKey = "11111111-1111-1111-1111-111111111111";
            DispatcherMessage.BodyBytes = inputTest.ConvertToBytes();
            DispatcherMessage.ApiOptions.Add(GenerateOtpConst.HarimOutputValidApiKeys, "11111111-1111-1111-1111-111111111111");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var endPointUris = DispatcherMessage.EndPointModel.EndPointUri.Split('&');
            var mediatorOptions = await RequestManager.GetMediatorServiceOptions();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Empty(DispatcherMessage.SecondaryBodyBytes);
            Assert.NotEmpty(DispatcherMessage.EndPointModel.EndPointUri);
            Assert.Empty(DispatcherMessage.EndPointModel.MethodName);
            Assert.Equal(MethodType.Issuary, DispatcherMessage.GetExtraValue<MethodType>(GenerateOtpConst.MethodType));
            Assert.Equal(mediatorOptions[GenerateOtpConst.CmsUrl], endPointUris[0].Split('?')[0]);
            Assert.Equal("serviceName", endPointUris[0].Split('?')[1].Split('=')[0]);
            Assert.Equal("generateOTP", endPointUris[0].Split('?')[1].Split('=')[1]);
            Assert.Equal("userName", endPointUris[1].Split('=')[0]);
            Assert.Equal(mediatorOptions[GenerateOtpConst.CMSHttpUsername], endPointUris[1].Split('=')[1]);
            Assert.Equal("password", endPointUris[2].Split('=')[0]);
            Assert.Equal(mediatorOptions[GenerateOtpConst.CMSHttpPassword], endPointUris[2].Split('=')[1]);
            Assert.Equal("cardPAN", endPointUris[3].Split('=')[0]);
            Assert.Equal(inputTest.GetJsonStrPropValue("CardNumber"), endPointUris[3].Split('=')[1]);
            Assert.Equal("trace", endPointUris[4].Split('=')[0]);
            Assert.Equal("amount", endPointUris[5].Split('=')[0]);
            Assert.Equal(inputTest.GetJsonStrPropValue("Amount"), endPointUris[5].Split('=')[1]);
            Assert.Equal("prCode", endPointUris[6].Split('=')[0]);
            Assert.Equal(inputTest.GetJsonStrPropValue("Action"), endPointUris[6].Split('=')[1]);
            Assert.Equal("prCode", endPointUris[7].Split('=')[0]);
            Assert.Equal(inputTest.GetJsonStrPropValue("Action"), endPointUris[7].Split('=')[1]);
            Assert.Equal("cardAcceptorName", endPointUris[8].Split('=')[0]);
            Assert.Empty(endPointUris[8].Split('=')[1]);
            Assert.Equal(inputTest.GetJsonStrPropValue("CardAcceptorName"), endPointUris[8].Split('=')[1]);
            Assert.Equal("acceptorTerminalId", endPointUris[9].Split('=')[0]);
            Assert.Equal(inputTest.GetJsonStrPropValue("AcceptorTerminalId"), endPointUris[9].Split('=')[1]);
            Assert.Equal("acquire", endPointUris[10].Split('=')[0]);
            Assert.Equal(inputTest.GetJsonStrPropValue("Acquire"), endPointUris[10].Split('=')[1]);
            Assert.Equal("cardAcceptorEmail", endPointUris[11].Split('=')[0]);
            Assert.Equal(inputTest.GetJsonStrPropValue("CardAcceptorEmail"), endPointUris[11].Split('=')[1]);
            Assert.Equal("cardAcceptorId", endPointUris[12].Split('=')[0]);
            Assert.Equal(DispatcherMessage.ClientId.ToString(), endPointUris[12].Split('=')[1]);
            Assert.Equal("cardAcceptorTel", endPointUris[13].Split('=')[0]);
            Assert.Equal(inputTest.GetJsonStrPropValue("CardAcceptorTel"), endPointUris[13].Split('=')[1]);
            Assert.Equal("cardAcceptorUrl", endPointUris[14].Split('=')[0]);
            Assert.Equal(inputTest.GetJsonStrPropValue("CardAcceptorUrl"), endPointUris[14].Split('=')[1]);
            Assert.Equal("correlationId", endPointUris[15].Split('=')[0]);
            Assert.NotEmpty(endPointUris[15].Split('=')[1]);
            Assert.Equal("mcc", endPointUris[16].Split('=')[0]);
            Assert.Equal(mediatorOptions[GenerateOtpConst.HarimMcc], endPointUris[16].Split('=')[1]);
            Assert.Equal("otpRequesterId", endPointUris[17].Split('=')[0]);
            Assert.Equal(inputTest.GetJsonStrPropValue("OtpRequesterId"), endPointUris[17].Split('=')[1]);
            Assert.Equal("terminalTypeCode", endPointUris[18].Split('=')[0]);
            Assert.Equal(inputTest.GetJsonStrPropValue("TerminalTypeCode"), endPointUris[18].Split('=')[1]);
            Assert.Equal("payeeCard", endPointUris[19].Split('=')[0]);
            Assert.Equal(inputTest.GetJsonStrPropValue("PayeeCard"), endPointUris[19].Split('=')[1]);
            Assert.Equal("getOtpType", endPointUris[20].Split('=')[0]);
            Assert.Equal(inputTest.GetJsonStrPropValue("SendSMS") == "True" ? "1" : "2", endPointUris[20].Split('=')[1]);
            Assert.Equal("expireDate", endPointUris[21].Split('=')[0]);
            Assert.Empty(endPointUris[21].Split('=')[1]);
            Assert.Equal("cvv2", endPointUris[22].Split('=')[0]);
            Assert.Empty(endPointUris[22].Split('=')[1]);
            Assert.Equal("secondPin", endPointUris[23].Split('=')[0]);
            Assert.Empty(endPointUris[23].Split('=')[1]);
        }
        [Fact]
        public async Task MediateInFlow_ValidDataSendSMSTrueIssuaryInValidApiKey_UnSuccess()
        {
            var inputTest = BaseRequestModelBuilder.BuildValidModel(HarimConst.PasargadCardNumber);
            inputTest.GetOtpType = 2;
            DispatcherMessage.ApiKey = "11111111-1111-1111-1111-111111111111";
            DispatcherMessage.BodyBytes = inputTest.ToJson().ConvertToBytes();
            DispatcherMessage.ApiOptions.Add(GenerateOtpConst.HarimOutputValidApiKeys, "121");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Empty(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal("3575", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
        }

        [Fact]
        public async Task MediateInFlow_ValidDataSendSMSTrueIssuaryHasNotif_UnSuccess()
        {
            var inputTest = BaseRequestModelBuilder.BuildValidModel(HarimConst.PasargadCardNumber);
            inputTest.GetOtpType = 2;
            DispatcherMessage.ApiKey = "11111111-1111-1111-1111-111111111111";
            DispatcherMessage.BodyBytes = inputTest.ToJson().ConvertToBytes();
            DispatcherMessage.SetExtraValue(GenerateOtpConst.HasNotification, false);
            DispatcherMessage.ApiOptions.Add(GenerateOtpConst.HarimOutputValidApiKeys, "11118");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Empty(DispatcherMessage.SecondaryBodyBytes);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal("3575", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode"));
            Assert.Equal("False", DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess"));
        }
        #region PRIVATE METHODS

        private static string GetBasicAuth(string sharedSecret, string userName)
        {
            var unixTimestamp = ((int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds).ToString(CultureInfo.InvariantCulture);
            var password = "v1," + unixTimestamp + "," + HMAC_SHA256(unixTimestamp, sharedSecret);
            var authorization = $"{GenerateOtpConst.Basic} {Convert.ToBase64String(Encoding.UTF8.GetBytes(userName + ":" + password))}";
            return authorization;
        }
        private static string HMAC_SHA256(string message, string secret)
        {
            var encoding = new UTF8Encoding();
            var key = encoding.GetBytes(secret);
            var myhmacsha256 = new HMACSHA256(key);
            var byteArray = encoding.GetBytes(message);
            var stream = new MemoryStream(byteArray);
            var result = myhmacsha256.ComputeHash(stream)
                .Aggregate("", (s, e) => s + $"{e:x2}", s => s.ToUpper());

            return result;
        }
        private async Task GenerateUnsuccessEndPoint(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            var actual = JsonConvert.DeserializeObject<EsbStandardUnsuccessResponse>(DispatcherMessage.EndPointResponse);
            Assert.Equal(inputTest.RsCode.First(), actual.RsCode);
            Assert.False(actual.IsSuccess);
            Assert.Null(actual.ErrorList);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
        }

        #endregion
    }

}
