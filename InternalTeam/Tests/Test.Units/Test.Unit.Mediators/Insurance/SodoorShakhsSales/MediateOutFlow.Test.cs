using Xunit;
using System.Threading.Tasks;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using System.Linq;
using Test.Unit.Mediators.Insurance.SodoorShakhsSales.Builders.ResponseModelBuilder;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using System;
using System.Globalization;

namespace Test.Unit.Mediators.Insurance.SodoorShakhsSales
{
    public class MediateOutFlowTest : MediatorInitializer<Mediator.In.Insurance.SodoorShakhsSales.Mediator>
    {
        private readonly ResponseModelBuilderSuccess _responseModelBuilder;

        public MediateOutFlowTest()
        {
            _responseModelBuilder = new ResponseModelBuilderSuccess();
            InitializeData();
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_Success()
        {

            var strResponse = @"";
            var inputTest = _responseModelBuilder.OutFlowValidData;

            if (string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = _responseModelBuilder.OutFlowValidData.RequestBody;
            }
            else
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(expected.GetJsonPropValue("parameter.taahodJaani"), actual.GetJsonPropValue("ResultData.LifeCommitmentAmount"));
            Assert.Equal(expected.GetJsonPropValue("parameter.moredEstefadehID"), actual.GetJsonPropValue("ResultData.UsedType"));
            Assert.Equal(expected.GetJsonPropValue("parameter.sherkatBimehEnteghaliID"), actual.GetJsonPropValue("ResultData.InsuranceTransferCompanyId"));
            Assert.Equal(expected.GetJsonPropValue("parameter.shomarehBimehnamehEnteghali"), actual.GetJsonPropValue("ResultData.InsuranceTransferNumber"));
            Assert.Equal(expected.GetJsonPropValue("darsadTakhfifSales"), actual.GetJsonPropValue("ResultData.DiscountPercent"));
            Assert.Equal(expected.GetJsonPropValue("darsadTakhfifHavades"), actual.GetJsonPropValue("ResultData.DriverDiscountPercent"));
            Assert.Equal(expected.GetJsonPropValue("tedaadSaalAdamKhesaratHavades"), actual.GetJsonPropValue("ResultData.DriverDiscountYears"));
            Assert.Equal(expected.GetJsonPropValue("tedaadSaalAdamKhesaratSales"), actual.GetJsonPropValue("ResultData.DiscountYears"));
            Assert.Equal(expected.GetJsonPropValue("parameter.tedaadSaalHavadesBG"), actual.GetJsonPropValue("ResultData.LastInsuranceDriverDiscountYears"));
            Assert.Equal(expected.GetJsonPropValue("parameter.darsadTakhfifHavadesBG"), actual.GetJsonPropValue("ResultData.LastInsuranceDriverDiscountPercent"));
            Assert.Equal(expected.GetJsonPropValue("parameter.tedaadSaalSalesBG"), actual.GetJsonPropValue("ResultData.LastInsuranceDiscountYears"));
            Assert.Equal(expected.GetJsonPropValue("parameter.darsadTakhfifSalesBG"), actual.GetJsonPropValue("ResultData.LastInsuranceDiscountPercent"));
            Assert.Equal(expected.GetJsonPropValue("parameter.vaziatKhesaratHavadesBGID"), actual.GetJsonPropValue("ResultData.LastInsuranceDriverDamageStatus"));
            Assert.Equal(expected.GetJsonPropValue("parameter.mashmoolTakhfif"), actual.GetJsonPropValue("ResultData.DiscountQualify"));
            Assert.Equal(expected.GetJsonPropValue("parameter.vaziatKhesaratSalesBGID"), actual.GetJsonPropValue("ResultData.LastInsuranceDamageStatus"));
            Assert.Equal(expected.GetJsonPropValue("parameter.taahodMaali"), actual.GetJsonPropValue("ResultData.CommitmentAmount"));
            Assert.Equal(expected.GetJsonPropValue("parameter.taahodSarneshin"), actual.GetJsonPropValue("ResultData.DriverCommitmentAmount"));
            Assert.Equal(expected.GetJsonPropValue("parameter.noeMarketing"), actual.GetJsonPropValue("ResultData.MarketingType"));
            Assert.Equal(expected.GetJsonPropValue("parameter.noeSystem"), actual.GetJsonPropValue("ResultData.SystemType"));
            Assert.Equal(expected.GetJsonPropValue("parameter.vahedSodoorID"), actual.GetJsonPropValue("ResultData.IssuenceCenter"));
            Assert.Equal(expected.GetJsonPropValue("parameter.marketerID"), actual.GetJsonPropValue("ResultData.MarketerID"));
            Assert.Equal(expected.GetJsonPropValue("parameter.shomarehPishnevis"), actual.GetJsonPropValue("ResultData.DraftNumber"));
            Assert.Equal(expected.GetJsonPropValue("parameter.sequencePishnevis"), actual.GetJsonPropValue("ResultData.DraftSequence"));
            Assert.Equal(expected.GetJsonPropValue("parameter.shomarehUniqueGB"), actual.GetJsonPropValue("ResultData.LastInsuranceNumber"));
            Assert.Equal(UnixTimeStampToDateTime(expected.GetJsonPropValue("parameter.tarikhShoroo")), actual.GetJsonPropValue("ResultData.StartDate"));
            Assert.Equal(UnixTimeStampToDateTime(expected.GetJsonPropValue("parameter.tarikhPayan")), actual.GetJsonPropValue("ResultData.EndDate"));
            Assert.Equal(expected.GetJsonPropValue("parameter.movafeghatNamehID"), actual.GetJsonPropValue("ResultData.AggreementCode"));
            Assert.Equal(expected.GetJsonPropValue("parameter.tarhSodoorIDList"), actual.GetJsonPropValue("ResultData.IssuancePlanList"));
            Assert.Equal(expected.GetJsonPropValue("parameter.shenasehPardakht"), actual.GetJsonPropValue("ResultData.PaymentId"));
            Assert.Equal(expected.GetJsonPropValue("shomarehBimehnameh"), actual.GetJsonPropValue("ResultData.InsuranceNumber"));
            Assert.Equal(expected.GetJsonPropValue("shomarehBimehnamehMarkazi"), actual.GetJsonPropValue("ResultData.CenteralInsuranceNumber"));
            Assert.Equal(expected.GetJsonPropValue("id"), actual.GetJsonPropValue("ResultData.InsuranceId"));
            Assert.Equal(expected.GetJsonPropValue("haghbimehKhales"), actual.GetJsonPropValue("ResultData.NetInsuranceCost"));
            Assert.Equal(expected.GetJsonPropValue("maaliat"), actual.GetJsonPropValue("ResultData.Tax"));
            Assert.Equal(expected.GetJsonPropValue("avarez"), actual.GetJsonPropValue("ResultData.Toll"));
            Assert.Equal(expected.GetJsonPropValue("haghbimeh"), actual.GetJsonPropValue("ResultData.InsuranceCost"));
            Assert.Equal(expected.GetJsonPropValue("vahedPooli"), actual.GetJsonPropValue("ResultData.Currency"));
            Assert.Equal(expected.GetJsonPropValue("parameter.codeShenaseh"), actual.GetJsonPropValue("ResultData.IdCode"));
           
        }

        [Fact]
        public async Task MediateOutFlow_ValidData_SuccessBefore()
        {

            var strResponse = @"";
            var inputTest = _responseModelBuilder.OutFlowValidDataSuccessBefore;

            if (string.IsNullOrEmpty(strResponse))
            {
                inputTest.RequestBody = _responseModelBuilder.OutFlowValidDataSuccessBefore.RequestBody;
            }
            else
            {
                inputTest.RequestBody = strResponse;
            }

            DispatcherMessage.EndPointResponse = inputTest.RequestBody;

            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);

            var expected = inputTest.RequestBody.ToJobject();
            var actual = DispatcherMessage.EndPointResponse.ToJobject();

            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(inputTest.RsCode.Single(), actual.GetJsonPropValue("RsCode").ToInt());
            Assert.True(actual.GetJsonPropValue("IsSuccess").ToBool());
            Assert.Empty(actual.GetJsonPropValue("ErrorList"));
            Assert.Equal(expected.GetJsonPropValue("parameter.taahodJaani"), actual.GetJsonPropValue("ResultData.LifeCommitmentAmount"));
            Assert.Equal(expected.GetJsonPropValue("parameter.moredEstefadehID"), actual.GetJsonPropValue("ResultData.UsedType"));
            Assert.Equal(expected.GetJsonPropValue("parameter.sherkatBimehEnteghaliID"), actual.GetJsonPropValue("ResultData.InsuranceTransferCompanyId"));
            Assert.Equal(expected.GetJsonPropValue("parameter.shomarehBimehnamehEnteghali"), actual.GetJsonPropValue("ResultData.InsuranceTransferNumber"));
            Assert.Equal(expected.GetJsonPropValue("darsadTakhfifSales"), actual.GetJsonPropValue("ResultData.DiscountPercent"));
            Assert.Equal(expected.GetJsonPropValue("darsadTakhfifHavades"), actual.GetJsonPropValue("ResultData.DriverDiscountPercent"));
            Assert.Equal(expected.GetJsonPropValue("tedaadSaalAdamKhesaratHavades"), actual.GetJsonPropValue("ResultData.DriverDiscountYears"));
            Assert.Equal(expected.GetJsonPropValue("tedaadSaalAdamKhesaratSales"), actual.GetJsonPropValue("ResultData.DiscountYears"));
            Assert.Equal(expected.GetJsonPropValue("parameter.tedaadSaalHavadesBG"), actual.GetJsonPropValue("ResultData.LastInsuranceDriverDiscountYears"));
            Assert.Equal(expected.GetJsonPropValue("parameter.darsadTakhfifHavadesBG"), actual.GetJsonPropValue("ResultData.LastInsuranceDriverDiscountPercent"));
            Assert.Equal(expected.GetJsonPropValue("parameter.tedaadSaalSalesBG"), actual.GetJsonPropValue("ResultData.LastInsuranceDiscountYears"));
            Assert.Equal(expected.GetJsonPropValue("parameter.darsadTakhfifSalesBG"), actual.GetJsonPropValue("ResultData.LastInsuranceDiscountPercent"));
            Assert.Equal(expected.GetJsonPropValue("parameter.vaziatKhesaratHavadesBGID"), actual.GetJsonPropValue("ResultData.LastInsuranceDriverDamageStatus"));
            Assert.Equal(expected.GetJsonPropValue("parameter.mashmoolTakhfif"), actual.GetJsonPropValue("ResultData.DiscountQualify"));
            Assert.Equal(expected.GetJsonPropValue("parameter.vaziatKhesaratSalesBGID"), actual.GetJsonPropValue("ResultData.LastInsuranceDamageStatus"));
            Assert.Equal(expected.GetJsonPropValue("parameter.taahodMaali"), actual.GetJsonPropValue("ResultData.CommitmentAmount"));
            Assert.Equal(expected.GetJsonPropValue("parameter.taahodSarneshin"), actual.GetJsonPropValue("ResultData.DriverCommitmentAmount"));
            Assert.Equal(expected.GetJsonPropValue("parameter.noeMarketing"), actual.GetJsonPropValue("ResultData.MarketingType"));
            Assert.Equal(expected.GetJsonPropValue("parameter.noeSystem"), actual.GetJsonPropValue("ResultData.SystemType"));
            Assert.Equal(expected.GetJsonPropValue("parameter.vahedSodoorID"), actual.GetJsonPropValue("ResultData.IssuenceCenter"));
            Assert.Equal(expected.GetJsonPropValue("parameter.marketerID"), actual.GetJsonPropValue("ResultData.MarketerID"));
            Assert.Equal(expected.GetJsonPropValue("parameter.shomarehPishnevis"), actual.GetJsonPropValue("ResultData.DraftNumber"));
            Assert.Equal(expected.GetJsonPropValue("parameter.sequencePishnevis"), actual.GetJsonPropValue("ResultData.DraftSequence"));
            Assert.Equal(expected.GetJsonPropValue("parameter.shomarehUniqueGB"), actual.GetJsonPropValue("ResultData.LastInsuranceNumber"));
            Assert.Equal(expected.GetJsonPropValue("parameter.tarikhShoroo"), actual.GetJsonPropValue("ResultData.StartDate"));
            Assert.Equal(expected.GetJsonPropValue("parameter.tarikhPayan"), actual.GetJsonPropValue("ResultData.EndDate"));
            Assert.Equal(expected.GetJsonPropValue("parameter.movafeghatNamehID"), actual.GetJsonPropValue("ResultData.AggreementCode"));
            Assert.Equal(expected.GetJsonPropValue("parameter.tarhSodoorIDList"), actual.GetJsonPropValue("ResultData.IssuancePlanList"));
            Assert.Equal(expected.GetJsonPropValue("parameter.shenasehPardakht"), actual.GetJsonPropValue("ResultData.PaymentId"));
            Assert.Equal(expected.GetJsonPropValue("shomarehBimehnameh"), actual.GetJsonPropValue("ResultData.InsuranceNumber"));
            Assert.Equal(expected.GetJsonPropValue("shomarehBimehnamehMarkazi"), actual.GetJsonPropValue("ResultData.CenteralInsuranceNumber"));
            Assert.Equal(expected.GetJsonPropValue("id"), actual.GetJsonPropValue("ResultData.InsuranceId"));
            Assert.Equal(expected.GetJsonPropValue("haghbimehKhales"), actual.GetJsonPropValue("ResultData.NetInsuranceCost"));
            Assert.Equal(expected.GetJsonPropValue("maaliat"), actual.GetJsonPropValue("ResultData.Tax"));
            Assert.Equal(expected.GetJsonPropValue("avarez"), actual.GetJsonPropValue("ResultData.Toll"));
            Assert.Equal(expected.GetJsonPropValue("haghbimeh"), actual.GetJsonPropValue("ResultData.InsuranceCost"));
            Assert.Equal(expected.GetJsonPropValue("vahedPooli"), actual.GetJsonPropValue("ResultData.Currency"));
            Assert.Equal(expected.GetJsonPropValue("parameter.codeShenaseh"), actual.GetJsonPropValue("ResultData.IdCode"));

        }
        [Theory]
        [MemberData(nameof(ResponseModelBuilderFailed.OutFlowInvalidData), MemberType = typeof(ResponseModelBuilderFailed))]
        public async Task MediateOutFlow_InvalidData_UnSuccess(InputTest inputTest)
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
            var expected = inputTest.RequestBody.ToJobject();
            Assert.True(expected.GetJsonPropValue("hasError").ToSafeBool());
            Assert.False(expected.GetJsonPropValue("success").ToSafeBool());
            
        }

        [Fact]
        public async Task MediateOutFlow_Unauthorized_UnSuccess()
        {
            DispatcherMessage.StatusCode= System.Net.HttpStatusCode.Unauthorized;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(4127, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());

        }

        [Fact]
        public async Task MediateOutFlow_TimeOut_UnSuccess()
        {
            DispatcherMessage.StatusCode = System.Net.HttpStatusCode.RequestTimeout;
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.NotEmpty(DispatcherMessage.EndPointResponse);
            Assert.Equal("application/json", DispatcherMessage.ContentType);
            Assert.Equal(4127, DispatcherMessage.EndPointResponse.GetJsonStrPropValue("RsCode").ToInt());
            Assert.False(DispatcherMessage.EndPointResponse.GetJsonStrPropValue("IsSuccess").ToBool());

        }

        #region Private methods
        private void InitializeData()
        {
                DispatcherMessage.ApiOptions = new Dictionary<string, string>
            {
                { "InsuranceSessionIdExpireDate",RandomGenerator.DoubleMaker.Get().ToSafeString()} 
             };
        }

        public static string GetShamsiDateString(DateTime datetime)
        {
            PersianCalendar pc = new PersianCalendar();
            return $"{pc.GetYear(datetime)}{pc.GetMonth(datetime).ToString().PadLeft(2, '0')}{pc.GetDayOfMonth(datetime).ToString().PadLeft(2, '0')}";
        }
        public static string UnixTimeStampToDateTime(string unixTimeStamp)
        {
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddMilliseconds(long.Parse(unixTimeStamp)).ToLocalTime();
            return  AddSlashToDateString(GetShamsiDateString(dateTime.Date)) + " " + dateTime.ToString("hh:mm:ss.fff");
        }
        public static string AddSlashToDateString(string dateString)
        {
            if (dateString.Length < 7)
                return dateString;
            return dateString.Substring(0, 4) + "/" + dateString.Substring(4, 2) + "/" + dateString.Substring(6);
        }

        #endregion
    }
}
