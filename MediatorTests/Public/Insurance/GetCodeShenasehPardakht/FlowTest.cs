using Mediator.In.Insurance.GetCodeShenasehPardakht.Models;
using Newtonsoft.Json;
using System.Net;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Insurance.GetCodeShenasehPardakht
{
    public class FlowTest
    {
        public class OutflowTest : MediatorInitializer<Mediator.In.Insurance.GetCodeShenasehPardakht.Mediator>
        {
            public OutflowTest()
            {
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
            }
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }

            [Fact]
            public async Task Mediator_WhenSuccessIsFalseInResponse_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                DispatcherMessage.StatusCode = HttpStatusCode.OK;

                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(1651, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenHttpStatusCodeIsBadRequest_ReturnUnsuccess()
            {
                DispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);

                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(804, result.RsCode);
            }
            #region
            private string GenerateSuccessResponse()
            {
                return @"{""success"":true,""hasError"":false,""validations"":[],""result"":{""success"":true,""hasError"":false,""validations"":[],""parameter"":{""success"":true,""hasError"":false,""validations"":[],""tarafGharardadList"":[{""haghighiHoghooghi"":0,""codeMelli"":""2063470782"",""naam"":""سيدحسين"",""naamKhanevadegi"":""مرتضوي اميري"",""naamPedar"":null,""jensiat"":0,""tarikhTavalod"":-369081000000,""melliatID"":29,""madrakTahsili"":null,""vaziatTaahol"":null,""mahalSodoor"":null,""mahalTavalod"":null,""shomarehSazman"":null,""noeSegmentSazman"":null,""noeTarafGharardad"":9,""isTarafAsli"":false,""isBimehgozar"":true,""isPardakhtKonandeh"":false,""shenasehMelliHoghooghi"":null,""darsadSahmZinafAmval"":null,""isZinafAmval"":null}],""karshenasi"":{""success"":true,""hasError"":false,""validations"":[],""shomarehDarkhast"":null,""shomarehBazdid"":null,""noeBimehID"":null,""mahaleEzam"":null,""tarikhEzam"":null,""sharh"":null,""address"":null,""ellatBazdidID"":null,""karshenasID"":null},""address"":{""mobile"":""09354606986"",""tel"":null,""neshani"":""ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17"",""email"":null,""codePosti"":""3193647975"",""shahrID"":701},""noeSystem"":1,""shomarehPishnevis"":""1401/1010/3210/6087/130"",""shomarehUniqueGB"":""10060871000130"",""sequencePishnevis"":130,""noeMarketing"":null,""tarikhShoroo"":1638757800000,""tarikhPayan"":1670293800000,""noeBimehID"":43,""vahedSodoorID"":4849,""marketerID"":null,""movafeghatNamehID"":null,""tarhSodoorIDList"":null,""mohlatBazdid"":null,""codeShenaseh"":null,""shenasehPardakht"":null,""shomarehBimehnameh"":null,""sherkatBimehGhabl"":{""success"":true,""hasError"":false,""validations"":[],""tarikhEnghezaBimehnameh"":1654587000000,""shomarehBimehnameh"":""1399/1010/410/5293/64"",""sherkatBimehID"":213593166,""shomarehElhaghieh"":null},""vasilehNaghlieh"":{""success"":true,""hasError"":false,""validations"":[],""tipID"":158,""otaghBarID"":null,""saleSakht"":1393,""sefrKiloometr"":1,""noePelakID"":1,""serialPelakID"":1,""rangID"":21,""taghvimSaleSakht"":0,""shomarehEntezami1"":""398"",""shomarehEntezami2"":""ن"",""shomarehEntezami3"":""99"",""shomarehShasi"":""NAACJ1JC2EF166268"",""shomarehMotor"":""147H0076144"",""vin"":""IRFC931V1TC166268"",""keshvarSazandehID"":1},""ranandehList"":[{""haghighiHoghooghi"":0,""codeMelli"":""2063470782"",""naam"":""سيدحسين"",""naamKhanevadegi"":""مرتضوي اميري"",""naamPedar"":null,""jensiat"":0,""tarikhTavalod"":-369081000000,""melliatID"":29,""madrakTahsili"":null,""vaziatTaahol"":null,""mahalSodoor"":null,""mahalTavalod"":null,""shomarehSazman"":null,""noeSegmentSazman"":null,""noeTarafGharardad"":5,""isTarafAsli"":true,""isBimehgozar"":true,""isPardakhtKonandeh"":true,""shenasehMelliHoghooghi"":null,""darsadSahmZinafAmval"":null,""isZinafAmval"":null,""shomarehGovahinameh"":""9856312547"",""tarikhSodoor"":1640068200000,""tarikhSodoorAvalieh"":1640068200000,""noeGovahinameh"":2,""sharayetRanandegi"":3,""moddatEtebar"":3,""shahr"":701,""maalek"":false}],""moredEstefadehID"":1,""kilometrDarzamanSodoor"":null,""tarikhKharidKhodro"":null,""tarikhTahvilKhodro"":null,""taahodJaani"":6.4E9,""taahodMaali"":1.6E8,""taahodSarneshin"":3.6E9,""mashmoolTakhfif"":0,""darsadTakhfifSalesBG"":40.0,""darsadTakhfifSales"":null,""tedaadSaalSalesBG"":8,""tedaadSaalSales"":null,""darsadTakhfifHavadesBG"":40.0,""darsadTakhfifHavades"":null,""tedaadSaalHavadesBG"":0,""tedaadSaalHavades"":null,""vaziatKhesaratSalesBGID"":7,""vaziatKhesaratHavadesBGID"":62,""shomarehBimehnamehEnteghali"":null,""sherkatBimehEnteghaliID"":null},""vahedPooli"":""ريال"",""shomarehBimehnameh"":null,""shomarehBimehnamehMarkazi"":null,""id"":null,""karshnasiID"":null,""tarhSodoorIDList"":[],""asnadMaaliList"":[],""haghbimehKhales"":3.3721643E7,""maaliat"":1377768.0,""avarez"":688884.0,""haghbimeh"":3.5788295E7,""haghBimehDetailList"":[{""haghBimeh"":-6528200.0,""haghBimehGheyrNesbi"":-6528200.0,""haghBimehNesbi"":0.0,""haghBimehEzafiBargashti"":0.0,""naam"":""تخفيف عدم خسارت پايه"",""code"":""takhfif_adam_khesarat"",""baModdat"":0,""olaviat"":7},{""haghBimeh"":1.0758843E7,""haghBimehGheyrNesbi"":1.0758843E7,""haghBimehNesbi"":0.0,""haghBimehEzafiBargashti"":0.0,""naam"":""سهم صندوق موضوع بند ب ماده 24"",""code"":""jarimeh_dirkard"",""baModdat"":1,""olaviat"":15},{""haghBimeh"":2.9491E7,""haghBimehGheyrNesbi"":2.9491E7,""haghBimehNesbi"":0.0,""haghBimehEzafiBargashti"":0.0,""naam"":""حق بيمه پايه ثالث"",""code"":""haghe_bimeh_payeh"",""baModdat"":0,""olaviat"":1}],""darsadTakhfifSales"":0.0,""darsadTakhfifHavades"":0.0,""tedaadSaalAdamKhesaratSales"":4,""tedaadSaalAdamKhesaratHavades"":9},""codeShenaseh"":""00001300608701265"",""shenasehPardakht"":null,""mablagh"":3.5788295E7,""refID"":""2c436c6b-08da-4c09-abfa-88de0a029766""}";
            }
            private string GenerateUnSuccessResponse()
            {
                return @"{""success"":false,""hasError"":true,""validations"":[{""name"":""اطلاعات پایه فعال برای اطلاعات پیکربندی واحد های بیمه گری صدور برخط وارد نشده است."",""errMsgKey"":""اطلاعات پایه فعال برای اطلاعات پیکربندی واحد های بیمه گری صدور برخط وارد نشده است."",""parameters"":[""اطلاعات پیکربندی واحد های بیمه گری صدور برخط""],""warning"":false}],""result"":{""success"":true,""hasError"":false,""validations"":[],""parameter"":{""success"":true,""hasError"":false,""validations"":[],""tarafGharardadList"":[{""haghighiHoghooghi"":0,""codeMelli"":""2063470782"",""naam"":""سيدحسين"",""naamKhanevadegi"":""مرتضوي اميري"",""naamPedar"":null,""jensiat"":0,""tarikhTavalod"":-369081000000,""melliatID"":29,""madrakTahsili"":null,""vaziatTaahol"":null,""mahalSodoor"":null,""mahalTavalod"":null,""shomarehSazman"":null,""noeSegmentSazman"":null,""noeTarafGharardad"":9,""isTarafAsli"":false,""isBimehgozar"":true,""isPardakhtKonandeh"":false,""shenasehMelliHoghooghi"":null,""darsadSahmZinafAmval"":null,""isZinafAmval"":null}],""karshenasi"":{""success"":true,""hasError"":false,""validations"":[],""shomarehDarkhast"":null,""shomarehBazdid"":null,""noeBimehID"":null,""mahaleEzam"":null,""tarikhEzam"":null,""sharh"":null,""address"":null,""ellatBazdidID"":null,""karshenasID"":null},""address"":{""mobile"":""09354606986"",""tel"":null,""neshani"":""ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17"",""email"":null,""codePosti"":""3193647975"",""shahrID"":701},""noeSystem"":1,""shomarehPishnevis"":null,""shomarehUniqueGB"":""123"",""sequencePishnevis"":null,""noeMarketing"":null,""tarikhShoroo"":1638757800000,""tarikhPayan"":1670293800000,""noeBimehID"":43,""vahedSodoorID"":32,""marketerID"":null,""movafeghatNamehID"":null,""tarhSodoorIDList"":null,""mohlatBazdid"":null,""codeShenaseh"":null,""shenasehPardakht"":null,""shomarehBimehnameh"":null,""sherkatBimehGhabl"":{""success"":true,""hasError"":false,""validations"":[],""tarikhEnghezaBimehnameh"":1654587000000,""shomarehBimehnameh"":""1399/1010/410/5293/64"",""sherkatBimehID"":213593166,""shomarehElhaghieh"":null},""vasilehNaghlieh"":{""success"":true,""hasError"":false,""validations"":[],""tipID"":158,""otaghBarID"":null,""saleSakht"":1393,""sefrKiloometr"":1,""noePelakID"":1,""serialPelakID"":1,""rangID"":21,""taghvimSaleSakht"":0,""shomarehEntezami1"":""398"",""shomarehEntezami2"":""ن"",""shomarehEntezami3"":""99"",""shomarehShasi"":""NAACJ1JC2EF166268"",""shomarehMotor"":""147H0076144"",""vin"":""IRFC931V1TC166268"",""keshvarSazandehID"":1},""ranandehList"":[{""haghighiHoghooghi"":0,""codeMelli"":""2063470782"",""naam"":""سيدحسين"",""naamKhanevadegi"":""مرتضوي اميري"",""naamPedar"":null,""jensiat"":0,""tarikhTavalod"":-369081000000,""melliatID"":29,""madrakTahsili"":null,""vaziatTaahol"":null,""mahalSodoor"":null,""mahalTavalod"":null,""shomarehSazman"":null,""noeSegmentSazman"":null,""noeTarafGharardad"":5,""isTarafAsli"":true,""isBimehgozar"":true,""isPardakhtKonandeh"":true,""shenasehMelliHoghooghi"":null,""darsadSahmZinafAmval"":null,""isZinafAmval"":null,""shomarehGovahinameh"":""9856312547"",""tarikhSodoor"":1640068200000,""tarikhSodoorAvalieh"":1640068200000,""noeGovahinameh"":2,""sharayetRanandegi"":3,""moddatEtebar"":3,""shahr"":701,""maalek"":false}],""moredEstefadehID"":1,""kilometrDarzamanSodoor"":null,""tarikhKharidKhodro"":null,""tarikhTahvilKhodro"":null,""taahodJaani"":6.4E9,""taahodMaali"":1.6E8,""taahodSarneshin"":3.6E9,""mashmoolTakhfif"":0,""darsadTakhfifSalesBG"":40.0,""darsadTakhfifSales"":null,""tedaadSaalSalesBG"":8,""tedaadSaalSales"":null,""darsadTakhfifHavadesBG"":40.0,""darsadTakhfifHavades"":null,""tedaadSaalHavadesBG"":0,""tedaadSaalHavades"":null,""vaziatKhesaratSalesBGID"":7,""vaziatKhesaratHavadesBGID"":62,""shomarehBimehnamehEnteghali"":null,""sherkatBimehEnteghaliID"":null},""vahedPooli"":null,""shomarehBimehnameh"":null,""shomarehBimehnamehMarkazi"":null,""id"":null,""karshnasiID"":null,""tarhSodoorIDList"":[],""asnadMaaliList"":[],""haghbimehKhales"":null,""maaliat"":null,""avarez"":null,""haghbimeh"":null,""haghBimehDetailList"":[],""darsadTakhfifSales"":null,""darsadTakhfifHavades"":null,""tedaadSaalAdamKhesaratSales"":null,""tedaadSaalAdamKhesaratHavades"":null},""codeShenaseh"":null,""shenasehPardakht"":null,""mablagh"":null,""refID"":null}";
            }
            #endregion
        }
    }
}

