using Xunit;
using System;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Public.Siagh.SiaghInitOrder.Builders.RequestModels;
using Test.Unit.Shared.Resources.ThirdParty;
using System.IO;
using System.Xml.Linq;

namespace Test.Unit.Mediators.Public.Siagh.SiaghInitOrder
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Siagh.InitOrder.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(RequestModelBuilderInquiryRest.InFlowInvalidData), MemberType = typeof(RequestModelBuilderInquiryRest))]
        public async Task MediateInFlow_GenerateInvalidAccountNumberForInquiryRest_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV11.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var esbRsCode = Ahkam.ResourceManager.GetString(inputTest.ExtraData == null ? inputTest.RsCode.FirstOrDefault().ToString() : inputTest.ExtraData.FirstOrDefault().ToString());
                var message = MockRequestManager.ReadResourceCommentByValue(esbRsCode);
                var actual = JsonConvert.DeserializeObject<AhkamError>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.FirstOrDefault(), actual.ErrorCode);
                Assert.Equal(message, actual.ErrorMessage);
            }
        }

        [Theory]
        [MemberData(nameof(RequestModelBuilderInquirySoap.InFlowInvalidData), MemberType = typeof(RequestModelBuilderInquirySoap))]
        public async Task MediateInFlow_GenerateInvalidAccountNumberForInquirySoap_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV10.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var esbRsCode = Ahkam.ResourceManager.GetString(inputTest.ExtraData == null ? inputTest.RsCode.FirstOrDefault().ToString() : inputTest.ExtraData.FirstOrDefault().ToString());
                var message = MockRequestManager.ReadResourceCommentByValue(esbRsCode);
                using var stream = new MemoryStream(Encoding.UTF8.GetBytes(DispatcherMessage.EndPointResponse));
                var inputElements = XElement.Load(stream);
                var actual = JsonConvert.DeserializeObject<AhkamError>(inputElements.Value);
                Assert.Equal(inputTest.RsCode.FirstOrDefault(), actual.ErrorCode);
                Assert.Equal(message, actual.ErrorMessage);
            }
        }

        [Theory]
        [MemberData(nameof(RequestModelBuilderBlockRest.InFlowInvalidData), MemberType = typeof(RequestModelBuilderBlockRest))]
        public async Task MediateInFlow_GenerateInvalidAccountNumberForBlockRest_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV11.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var esbRsCode = Ahkam.ResourceManager.GetString(inputTest.ExtraData == null ? inputTest.RsCode.FirstOrDefault().ToString() : inputTest.ExtraData.FirstOrDefault().ToString());
                var message = MockRequestManager.ReadResourceCommentByValue(esbRsCode);
                var actual = JsonConvert.DeserializeObject<AhkamError>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.FirstOrDefault(), actual.ErrorCode);
                Assert.Equal(message, actual.ErrorMessage);
            }
        }

        [Theory]
        [MemberData(nameof(RequestModelBuilderBlockSoap.InFlowInvalidData), MemberType = typeof(RequestModelBuilderBlockSoap))]
        public async Task MediateInFlow_GenerateInvalidAccountNumberForBlockSoap_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV10.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var esbRsCode = Ahkam.ResourceManager.GetString(inputTest.ExtraData == null ? inputTest.RsCode.FirstOrDefault().ToString() : inputTest.ExtraData.FirstOrDefault().ToString());
                var message = MockRequestManager.ReadResourceCommentByValue(esbRsCode);
                using var stream = new MemoryStream(Encoding.UTF8.GetBytes(DispatcherMessage.EndPointResponse));
                var inputElements = XElement.Load(stream);
                var actual = JsonConvert.DeserializeObject<AhkamError>(inputElements.Value);
                Assert.Equal(inputTest.RsCode.FirstOrDefault(), actual.ErrorCode);
                Assert.Equal(message, actual.ErrorMessage);
            }
        }

        [Theory]
        [MemberData(nameof(RequestModelBuilderUnBlockRest.InFlowInvalidData), MemberType = typeof(RequestModelBuilderUnBlockRest))]
        public async Task MediateInFlow_GenerateInvalidAccountNumberForUnBlockRest_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV11.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var esbRsCode = Ahkam.ResourceManager.GetString(inputTest.ExtraData == null ? inputTest.RsCode.FirstOrDefault().ToString() : inputTest.ExtraData.FirstOrDefault().ToString());
                var message = MockRequestManager.ReadResourceCommentByValue(esbRsCode);
                var actual = JsonConvert.DeserializeObject<AhkamError>(DispatcherMessage.EndPointResponse);
                Assert.Equal(inputTest.RsCode.FirstOrDefault(), actual.ErrorCode);
                Assert.Equal(message, actual.ErrorMessage);
            }
        }

        [Theory]
        [MemberData(nameof(RequestModelBuilderUnBlockSoap.InFlowInvalidData), MemberType = typeof(RequestModelBuilderUnBlockSoap))]
        public async Task MediateInFlow_GenerateInvalidAccountNumberForUnBlockSoap_ThrowsException(InputTest inputTest)
        {
            try
            {
                DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV10.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                var esbRsCode = Ahkam.ResourceManager.GetString(inputTest.ExtraData == null ? inputTest.RsCode.FirstOrDefault().ToString() : inputTest.ExtraData.FirstOrDefault().ToString());
                var message = MockRequestManager.ReadResourceCommentByValue(esbRsCode);
                using var stream = new MemoryStream(Encoding.UTF8.GetBytes(DispatcherMessage.EndPointResponse));
                var inputElements = XElement.Load(stream);
                var actual = JsonConvert.DeserializeObject<AhkamError>(inputElements.Value);
                Assert.Equal(inputTest.RsCode.FirstOrDefault(), actual.ErrorCode);
                Assert.Equal(message, actual.ErrorMessage);
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessInquiryModelRest), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidDataInquiryRest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestResponse.RequestUrl = "Inquiry";
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.BodyBytes);
            Assert.False(DispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"));
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.SIAGH.INITORDER"));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("ApiName"));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("EsbApiKey"));

            var actual = DispatcherMessage.BodyBytes.ConvertToString();

            Assert.Equal(DispatcherMessage.RequestResponse.IncomingHttpRequestBody, actual);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("LetterNumber"), actual.GetJsonStrPropValue("LetterNumber"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Organization"), actual.GetJsonStrPropValue("Organization"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccountNumber"), actual.GetJsonStrPropValue("AccountNumber"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PersonType"), actual.GetJsonStrPropValue("PersonType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PersonCode"), actual.GetJsonStrPropValue("PersonCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("IsReal"), actual.GetJsonStrPropValue("IsReal"));
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessInquiryModelSoap), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidDataInquirySoap_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders.Add("SOAPAction", new string[] { "inquiry" });
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.BodyBytes);
            Assert.False(DispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"));
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.SIAGH.INITORDER"));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("ApiName"));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("EsbApiKey"));

            var actual = DispatcherMessage.BodyBytes.ConvertToString();

            Assert.Equal(DispatcherMessage.RequestResponse.IncomingHttpRequestBody, actual);

            var jsonInput = inputTest.RequestBody.LoadXml().Value;

            Assert.Equal(jsonInput.GetJsonStrPropValue("LetterNumber"), actual.GetJsonStrPropValue("LetterNumber"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("Organization"), actual.GetJsonStrPropValue("Organization"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("AccountNumber"), actual.GetJsonStrPropValue("AccountNumber"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("PersonType"), actual.GetJsonStrPropValue("PersonType"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("PersonCode"), actual.GetJsonStrPropValue("PersonCode"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("IsReal"), actual.GetJsonStrPropValue("IsReal"));
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessBlockModelRest), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidDataBlockRest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestResponse.RequestUrl = "block";
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.BodyBytes);
            Assert.False(DispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"));
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.SIAGH.INITORDER"));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("ApiName"));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("EsbApiKey"));

            var actual = DispatcherMessage.BodyBytes.ConvertToString();

            Assert.Equal(DispatcherMessage.RequestResponse.IncomingHttpRequestBody, actual);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("LetterNumber"), actual.GetJsonStrPropValue("LetterNumber"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Organization"), actual.GetJsonStrPropValue("Organization"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccountNumber"), actual.GetJsonStrPropValue("AccountNumber"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PersonType"), actual.GetJsonStrPropValue("PersonType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PersonCode"), actual.GetJsonStrPropValue("PersonCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("IsReal"), actual.GetJsonStrPropValue("IsReal"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockAmount"), actual.GetJsonStrPropValue("BlockAmount"));
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessBlockModelSoap), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidDataBlockSoap_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders.Add("SOAPAction", new string[] { "bLock" });
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.BodyBytes);
            Assert.False(DispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"));
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.SIAGH.INITORDER"));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("ApiName"));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("EsbApiKey"));

            var actual = DispatcherMessage.BodyBytes.ConvertToString();

            Assert.Equal(DispatcherMessage.RequestResponse.IncomingHttpRequestBody, actual);

            var jsonInput = inputTest.RequestBody.LoadXml().Value;

            Assert.Equal(jsonInput.GetJsonStrPropValue("LetterNumber"), actual.GetJsonStrPropValue("LetterNumber"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("Organization"), actual.GetJsonStrPropValue("Organization"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("AccountNumber"), actual.GetJsonStrPropValue("AccountNumber"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("PersonType"), actual.GetJsonStrPropValue("PersonType"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("PersonCode"), actual.GetJsonStrPropValue("PersonCode"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("IsReal"), actual.GetJsonStrPropValue("IsReal"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("BlockAmount"), actual.GetJsonStrPropValue("BlockAmount"));
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessUnBlockModelRest), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidDataUnBlockRest_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestResponse.RequestUrl = "unblOck";
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.BodyBytes);
            Assert.False(DispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"));
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.SIAGH.INITORDER"));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("ApiName"));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("EsbApiKey"));

            var actual = DispatcherMessage.BodyBytes.ConvertToString();

            Assert.Equal(DispatcherMessage.RequestResponse.IncomingHttpRequestBody, actual);
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("LetterNumber"), actual.GetJsonStrPropValue("LetterNumber"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BlockLetterNumber"), actual.GetJsonStrPropValue("BlockLetterNumber"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("Organization"), actual.GetJsonStrPropValue("Organization"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("AccountNumber"), actual.GetJsonStrPropValue("AccountNumber"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PersonType"), actual.GetJsonStrPropValue("PersonType"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("PersonCode"), actual.GetJsonStrPropValue("PersonCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("IsReal"), actual.GetJsonStrPropValue("IsReal"));
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessUnBlockModelSoap), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_ValidDataUnBlockSoap_Success(InputTest inputTest)
        {
            DispatcherMessage.RequestHeaders.Add("SOAPAction", new string[] { "unblock".ToUpper() });
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.BodyBytes);
            Assert.False(DispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"));
            Assert.True(DispatcherMessage.IsPreMediationStep);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("REQUEST-MEDIATOR.SIAGH.INITORDER"));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("ApiName"));
            Assert.NotNull(DispatcherMessage.GetExtraValue<string>("EsbApiKey"));

            var actual = DispatcherMessage.BodyBytes.ConvertToString();

            Assert.Equal(DispatcherMessage.RequestResponse.IncomingHttpRequestBody, actual);

            var jsonInput = inputTest.RequestBody.LoadXml().Value;

            Assert.Equal(jsonInput.GetJsonStrPropValue("LetterNumber"), actual.GetJsonStrPropValue("LetterNumber"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("BlockLetterNumber"), actual.GetJsonStrPropValue("BlockLetterNumber"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("Organization"), actual.GetJsonStrPropValue("Organization"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("AccountNumber"), actual.GetJsonStrPropValue("AccountNumber"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("PersonType"), actual.GetJsonStrPropValue("PersonType"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("PersonCode"), actual.GetJsonStrPropValue("PersonCode"));
            Assert.Equal(jsonInput.GetJsonStrPropValue("IsReal"), actual.GetJsonStrPropValue("IsReal"));
        }

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions["Ex-InitOrder-SiaghUseEncryption"] = "false";
            DispatcherMessage.ApiOptions["Ex-InitOrder-SiaghAESKey"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["PodIbanPattern"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.MediatorNamespaces[0] = "MEDIATOR.SIAGH.INITORDER";
        }

        #endregion
    }
}
