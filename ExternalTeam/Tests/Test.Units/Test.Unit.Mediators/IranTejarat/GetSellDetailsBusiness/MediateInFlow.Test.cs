using Xunit;
using System;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.IranTejarat.GetSellDetailsBusiness.Builders.RequestModels;

namespace Test.Unit.Mediators.IranTejarat.GetSellDetailsBusiness
{
    public class MediateInFlowTest : MediatorInitializer<Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Mediator>
    {
        public MediateInFlowTest()
        {
            FillOptionsData();
        }

        [Theory]
        [MemberData(nameof(RequestModelBuilderBuyerNationalCode.InFlowInvalidData), MemberType = typeof(RequestModelBuilderBuyerNationalCode))]
        public async Task MediateInFlow_GenerateInvalidDataBuyerNationalCode_ThrowsException(InputTest inputTest)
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
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(RequestModelBuilderDocumentDate.InFlowInvalidData), MemberType = typeof(RequestModelBuilderDocumentDate))]
        public async Task MediateInFlow_GenerateInvalidDataDocumentDate_ThrowsException(InputTest inputTest)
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
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(RequestModelBuilderSellerNationalCode.InFlowInvalidData), MemberType = typeof(RequestModelBuilderSellerNationalCode))]
        public async Task MediateInFlow_GenerateInvalidDataSellerNationalCode_ThrowsException(InputTest inputTest)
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
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(RequestModelBuilderSellTRDId.InFlowInvalidData), MemberType = typeof(RequestModelBuilderSellTRDId))]
        public async Task MediateInFlow_GenerateInvalidDataSellTRDId_ThrowsException(InputTest inputTest)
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
                Assert.Equal(RsCodeResource.WrongInputParameters.ToSafeInt(), actual.RsCode);
                Assert.False(actual.IsSuccess);
                var errorPath = inputTest.ExtraData?.FirstOrDefault()?.ToSafeString();
                if (!string.IsNullOrEmpty(errorPath))
                    Assert.Contains(actual.ErrorList, e => e.ParamPath.Equals(errorPath));
                Assert.NotEmpty(actual.ErrorList.Select(e => e.Code).Intersect(inputTest.RsCode));
            }
        }

        [Theory]
        [MemberData(nameof(BaseRequestModelBuilder.SuccessModel), MemberType = typeof(BaseRequestModelBuilder))]
        public async Task MediateInFlow_validData_Success(InputTest inputTest)
        {
            DispatcherMessage.BodyBytes = inputTest.RequestBody.ConvertToBytes();

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.SecondaryBodyBytes);
            Assert.True(DispatcherMessage.RequestHeaders.ContainsKey("Authorization"));
            
            var actual = DispatcherMessage.SecondaryBodyBytes?.LoadXml();
            var authHeader = $"{DispatcherMessage.ApiOptions["IranTejaratHeaderUserName"]}:{DispatcherMessage.ApiOptions["IranTejaratHeaderPassword"]}";
            var basicAuth = $"Basic {authHeader.ConvertToBase64String()}";

            Assert.Equal("text/xml;charset=utf-8", DispatcherMessage.ContentType);          
            Assert.Equal(basicAuth, DispatcherMessage.RequestHeaders["Authorization"].FirstOrDefault());          
            Assert.Equal(DispatcherMessage.ApiOptions["IranTejaratXmlUserName"], actual.GetXmlPropValue("username"));          
            Assert.Equal(DispatcherMessage.ApiOptions["IranTejaratXmlPassword"], actual.GetXmlPropValue("srvPass"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DocNumber"), actual.GetXmlPropValue("DocNumber"));        
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SellTRDId"), actual.GetXmlPropValue("sellTRDId"));        
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("DocumentDate"), actual.GetXmlPropValue("documentDate"));        
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("SellerNationalCode"), actual.GetXmlPropValue("SellerNationalCode"));
            Assert.Equal(inputTest.RequestBody.GetJsonStrPropValue("BuyerNationalCode"), actual.GetXmlPropValue("BuyerNationalCode"));
        }

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.ApiOptions["IranTejaratHeaderUserName"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["IranTejaratHeaderPassword"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["IranTejaratXmlUserName"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.ApiOptions["IranTejaratXmlPassword"] = RandomGenerator.StringMaker.Get();
            DispatcherMessage.StaticValues["SoapAction"] = RandomGenerator.StringMaker.Get();
        }

        #endregion
    }
}
