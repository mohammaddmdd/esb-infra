using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Mediators.IranTejarat.GetSellDetailsBusiness.Builders.ResponseModels;
using System;

namespace Test.Unit.Mediators.IranTejarat.GetSellDetailsBusiness
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Mediator>
    {
        private readonly string _responseDateTimeOldFormat = "s";
        private readonly string _responseDateTimeNewFormat = "yyyy/MM/dd hh:mm:ss";
        private readonly ResponseModelBuilderSuccess _responseModelBuilderSuccess;
        private readonly ResponseModelBuilderFaultError _responseModelBuilderFaultError;

        public MediateOutFlowTest()
        {
            _responseModelBuilderSuccess = new ResponseModelBuilderSuccess();
            _responseModelBuilderFaultError = new ResponseModelBuilderFaultError();

            FillOptionsData();
        }

        [Fact]
        public async Task MediateOutFlow_ValidListData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderSuccess.OutFlowValidListData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidListData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var expectedtoJson = inputTest.RequestBody.XmlStringToJsonString();
            var expectedJobject = expectedtoJson.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));

            Assert.Equal(expected.GetXmlPropValue("AcceptOrRejectDateTime_Miladi").ToDateTimeWithFormat(_responseDateTimeOldFormat, _responseDateTimeNewFormat), actual.GetJsonPropValue("ResultData.AcceptOrRejectDateTimeMiladi"));
            Assert.Equal(expected.GetXmlPropValue("AcceptOrRejectDateTime_Shamsi"), actual.GetJsonPropValue("ResultData.AcceptOrRejectDateTimeShamsi"));
            Assert.Equal(expected.GetXmlPropValue("BLNumber"), actual.GetJsonPropValue("ResultData.BarnamehInformation.BLNumber"));
            Assert.Equal(expected.GetXmlPropValue("wayBillDate"), actual.GetJsonPropValue("ResultData.BarnamehInformation.WayBillDate"));
            Assert.Equal(expected.GetXmlPropValue("wayBillNumber"), actual.GetJsonPropValue("ResultData.BarnamehInformation.WayBillNumber"));
            Assert.Equal(expected.GetXmlPropValue("wayBillSerial"), actual.GetJsonPropValue("ResultData.BarnamehInformation.WayBillSerial"));
            Assert.Equal(expected.GetXmlPropValue("BuyerIdentity"), actual.GetJsonPropValue("ResultData.BuyerIdentity"));
            Assert.Equal(expected.GetXmlPropValue("BuyerName"), actual.GetJsonPropValue("ResultData.BuyerName"));
            Assert.Equal(expected.GetXmlPropValue("BuyerIdentity"), actual.GetJsonPropValue("ResultData.BuyerIdentity"));
            Assert.Equal(expected.GetXmlPropValue("CreateDateTime_Miladi").ToDateTimeWithFormat(_responseDateTimeOldFormat, _responseDateTimeNewFormat), actual.GetJsonPropValue("ResultData.CreateDateTimeMiladi"));
            Assert.Equal(expected.GetXmlPropValue("CreateDateTime_Shamsi"), actual.GetJsonPropValue("ResultData.CreateDateTimeShamsi"));
            Assert.Equal(expected.GetXmlPropValue("Description"), actual.GetJsonPropValue("ResultData.Description"));
            Assert.Equal(expected.GetXmlPropValue("DestPostalCode"), actual.GetJsonPropValue("ResultData.DestPostalCode"));
            Assert.Equal(expected.GetXmlPropValue("DestWarehouseId"), actual.GetJsonPropValue("ResultData.DestWarehouseId"));
            Assert.Equal(expected.GetXmlPropValue("Id"), actual.GetJsonPropValue("ResultData.Id"));
            Assert.Equal(expected.GetXmlPropValue("SellStatusId"), actual.GetJsonPropValue("ResultData.SellStatusId"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue("Body.GetSellDetails_Business_SIResponse.GetSellDetails_Business_SIResult.ObjList.GetSellDetails_BusinessResponse.SellTRDId"), actual.GetJsonPropValue("ResultData.SellTRDId"));
            Assert.Equal(expected.GetXmlPropValue("SellType"), actual.GetJsonPropValue("ResultData.SellType"));

            Assert.Equal(expected.GetXmlPropValue("SellerBankID"), actual.GetJsonPropValue("ResultData.SellerBankID"));
            Assert.Equal(expected.GetXmlPropValue("SellerBankName"), actual.GetJsonPropValue("ResultData.SellerBankName"));
            Assert.Equal(expected.GetXmlPropValue("SellerIBANNumber"), actual.GetJsonPropValue("ResultData.SellerIbanNumber"));

            Assert.Equal(expected.GetXmlPropValue("SellerIdentity"), actual.GetJsonPropValue("ResultData.SellerIdentity"));
            Assert.Equal(expected.GetXmlPropValue("SellerName"), actual.GetJsonPropValue("ResultData.SellerName"));
            Assert.Equal(expected.GetXmlPropValue("SourcePostalCode"), actual.GetJsonPropValue("ResultData.SourcePostalCode"));
            Assert.Equal(expected.GetXmlPropValue("SourceWarehouseId"), actual.GetJsonPropValue("ResultData.SourceWarehouseId"));
            Assert.Equal(expected.GetXmlPropValue("UserSellDateTime_Miladi").ToDateTimeWithFormat(_responseDateTimeOldFormat, _responseDateTimeNewFormat), actual.GetJsonPropValue("ResultData.UserSellDateTimeMiladi"));
            Assert.Equal(expected.GetXmlPropValue("UserSellDateTime_Shamsi"), actual.GetJsonPropValue("ResultData.UserSellDateTimeShamsi"));

            var pathList = "Body.GetSellDetails_Business_SIResponse.GetSellDetails_Business_SIResult.ObjList.GetSellDetails_BusinessResponse.sell_Stuff_BusinessDetailsmodel.Sell_Stuff_BusinessDetailsmodel";
            var count = expectedJobject.SelectToken(pathList).Children().Count();
            for (int i = 0; i < count; i++)
            {
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].Discount"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].Discount"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].DocNumber"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].DocNumber"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].HSCode"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].HSCode"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].MeasurementUnit_ID"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].MeasurementUnitID"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].MeasurementUnit_Title"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].MeasurementUnitTitle"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].Price"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].Price"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].Production_Type"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].ProductionType"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].SellDetail_ID"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].SellDetailID"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].SellTRDId"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].SellTRDId"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].StuffClass_ID"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].StuffClassID"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].StuffClass_Title"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].StuffClassTitle"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].StuffGroup_ID"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].StuffGroupID"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].StuffGroup_Title"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].StuffGroupTitle"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].Stuff_Code"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].StuffCode"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].Stuff_Count"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].StuffCount"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].Stuff_Title"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].StuffTitle"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].Stuff_TotalWeight"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].StuffTotalWeight"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].Stuff_UnitWeight"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].StuffUnitWeight"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].VAT"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].VAT"));
                Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}[{i}].Stuff_ISIC"), actual.GetJsonPropValue($@"ResultData.SellStuffBusinessDetails[{i}].StuffIsic"));   
            }
        }

        [Fact]
        public async Task MediateOutFlow_ValidSingleData_Success()
        {
            var strResponse = @"";
            var inputTest = _responseModelBuilderSuccess.OutFlowValidSingleData;

            if (string.IsNullOrEmpty(strResponse))
                inputTest.RequestBody = _responseModelBuilderSuccess.OutFlowValidSingleData.RequestBody;
            else
                inputTest.RequestBody = strResponse;

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.LoadXml();
            var expectedtoJson = inputTest.RequestBody.XmlStringToJsonString();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));

            Assert.Equal(expected.GetXmlPropValue("AcceptOrRejectDateTime_Miladi").ToDateTimeWithFormat(_responseDateTimeOldFormat, _responseDateTimeNewFormat), actual.GetJsonPropValue("ResultData.AcceptOrRejectDateTimeMiladi"));
            Assert.Equal(expected.GetXmlPropValue("AcceptOrRejectDateTime_Shamsi"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.AcceptOrRejectDateTimeShamsi"));
            Assert.Equal(expected.GetXmlPropValue("BLNumber"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.BarnamehInformation.BLNumber"));
            Assert.Equal(expected.GetXmlPropValue("wayBillDate"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.BarnamehInformation.WayBillDate"));
            Assert.Equal(expected.GetXmlPropValue("wayBillNumber"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.BarnamehInformation.WayBillNumber"));
            Assert.Equal(expected.GetXmlPropValue("wayBillSerial"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.BarnamehInformation.WayBillSerial"));
            Assert.Equal(expected.GetXmlPropValue("BuyerIdentity"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.BuyerIdentity"));
            Assert.Equal(expected.GetXmlPropValue("BuyerName"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.BuyerName"));
            Assert.Equal(expected.GetXmlPropValue("BuyerIdentity"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.BuyerIdentity"));
            Assert.Equal(expected.GetXmlPropValue("CreateDateTime_Miladi").ToDateTimeWithFormat(_responseDateTimeOldFormat, _responseDateTimeNewFormat), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.CreateDateTimeMiladi"));
            Assert.Equal(expected.GetXmlPropValue("CreateDateTime_Shamsi"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.CreateDateTimeShamsi"));
            Assert.Equal(expected.GetXmlPropValue("Description"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.Description"));
            Assert.Equal(expected.GetXmlPropValue("DestPostalCode"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.DestPostalCode"));
            Assert.Equal(expected.GetXmlPropValue("DestWarehouseId"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.DestWarehouseId"));
            Assert.Equal(expected.GetXmlPropValue("Id"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.Id"));
            Assert.Equal(expected.GetXmlPropValue("SellStatusId"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStatusId"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue("Body.GetSellDetails_Business_SIResponse.GetSellDetails_Business_SIResult.ObjList.GetSellDetails_BusinessResponse.SellTRDId"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellTRDId"));
            Assert.Equal(expected.GetXmlPropValue("SellType"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellType"));

            Assert.Equal(expected.GetXmlPropValue("SellerBankID"), actual.GetJsonPropValue("ResultData.SellerBankID"));
            Assert.Equal(expected.GetXmlPropValue("SellerBankName"), actual.GetJsonPropValue("ResultData.SellerBankName"));
            Assert.Equal(expected.GetXmlPropValue("SellerIBANNumber"), actual.GetJsonPropValue("ResultData.SellerIbanNumber"));

            Assert.Equal(expected.GetXmlPropValue("SellerIdentity"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellerIdentity"));
            Assert.Equal(expected.GetXmlPropValue("SellerName"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellerName"));
            Assert.Equal(expected.GetXmlPropValue("SourcePostalCode"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SourcePostalCode"));
            Assert.Equal(expected.GetXmlPropValue("SourceWarehouseId"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SourceWarehouseId"));
            Assert.Equal(expected.GetXmlPropValue("UserSellDateTime_Miladi").ToDateTimeWithFormat(_responseDateTimeOldFormat, _responseDateTimeNewFormat), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.UserSellDateTimeMiladi"));
            Assert.Equal(expected.GetXmlPropValue("UserSellDateTime_Shamsi"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.UserSellDateTimeShamsi"));

            var pathList = "Body.GetSellDetails_Business_SIResponse.GetSellDetails_Business_SIResult.ObjList.GetSellDetails_BusinessResponse.sell_Stuff_BusinessDetailsmodel.Sell_Stuff_BusinessDetailsmodel";

            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.Discount"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue($"ResultData.SellStuffBusinessDetails[0].Discount"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.DocNumber"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].DocNumber"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.HSCode"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].HSCode"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.MeasurementUnit_ID"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].MeasurementUnitID"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.MeasurementUnit_Title"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].MeasurementUnitTitle"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.Price"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].Price"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.Production_Type"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].ProductionType"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.SellDetail_ID"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].SellDetailID"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.SellTRDId"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].SellTRDId"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.StuffClass_ID"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].StuffClassID"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.StuffClass_Title"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].StuffClassTitle"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.StuffGroup_ID"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].StuffGroupID"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.StuffGroup_Title"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].StuffGroupTitle"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.Stuff_Code"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].StuffCode"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.Stuff_Count"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].StuffCount"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.Stuff_Title"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].StuffTitle"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.Stuff_TotalWeight"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].StuffTotalWeight"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.Stuff_UnitWeight"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].StuffUnitWeight"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.VAT"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].VAT"));
            Assert.Equal(expectedtoJson.GetJsonStrPropValue($@"{pathList}.Stuff_ISIC"), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ResultData.SellStuffBusinessDetails[0].StuffIsic"));
        }

        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInValidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InValidData_UnSuccess(InputTest inputTest)
        {
            var strResponse = @"";
            string requestBody;

            if (string.IsNullOrEmpty(strResponse))
                requestBody = inputTest.RequestBody;
            else
                requestBody = strResponse;

            DispatcherMessage.EndPointResponse = requestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            Assert.Empty(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("ErrorList"));
        }

        [Fact]
        public async Task MediateOutFlow_FualtData_UnSuccess()
        {
            try
            {
                var strResponse = @"";
                string requestBody;

                if (string.IsNullOrEmpty(strResponse))
                    requestBody = _responseModelBuilderFaultError.OutFlowFaultError.RequestBody;
                else
                    requestBody = strResponse;

                DispatcherMessage.EndPointResponse = requestBody;

                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            }
            catch (Exception ex)
            {
                await MockExceptionHandlerV07.HandleExceptionAsync(ex, DispatcherMessage, RequestManager);
                Assert.NotEmpty(DispatcherMessage.EndPointResponse);
                Assert.Equal("application/json", DispatcherMessage.ContentType);
                Assert.Equal(_responseModelBuilderFaultError.OutFlowFaultError.RsCode.Single(), DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
                Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());
            }
        }

        #region PrivateMethods

        private void FillOptionsData()
        {
            DispatcherMessage.StaticValues["ResponseDateTimeOldFormat"] = _responseDateTimeOldFormat;
            DispatcherMessage.StaticValues["ResponseDateTimeNewFormat"] = _responseDateTimeNewFormat;
        }

        #endregion
    }
}
