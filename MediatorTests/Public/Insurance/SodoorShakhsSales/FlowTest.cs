using Mediator.In.Insurance.SodoorShakhsSales.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Insurance.SodoorShakhsSales
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Insurance.SodoorShakhsSales.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object inputReq)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(inputReq.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }
        public class OutflowTest : MediatorInitializer<Mediator.In.Insurance.SodoorShakhsSales.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessResponse();
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenDataIsInvalid_ReturnUnsuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessResponse();
                DispatcherMessage.ApiOptions.Add("InsuranceSessionIdExpireDate", "90");
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
            }
            #region
            private string GenerateSuccessResponse()
            {
                return @"{""success"":true,""hasError"":true,""validations"":[{""name"":""nullی با مشخصات مورد نظر موجود نیست."",""errMsgKey"": ""entity_not_found_exception"", ""parameters"":[ ""null""], ""warning"":false}], ""parameter"":{ ""success"":true, ""hasError"":false, ""validations"":[], ""tarafGharardadList"":[{ ""haghighiHoghooghi"":0, ""codeMelli"": ""2281865819"", ""naam"": ""محمدصادق "", ""naamKhanevadegi"": ""دبستاني "", ""naamPedar"":null, ""jensiat"":0, ""tarikhTavalod"":790806600000, ""melliatID"":1, ""madrakTahsili"":null, ""vaziatTaahol"":null, ""mahalSodoor"":null,
""mahalTavalod"":null, ""shomarehSazman"":null, ""noeSegmentSazman"":null, ""noeTarafGharardad"":9, ""isTarafAsli"":true, ""isBimehgozar"":true, ""isPardakhtKonandeh"":true, ""shenasehMelliHoghooghi"": "" "", ""darsadSahmZinafAmval"":null, ""isZinafAmval"":null}], ""karshenasi"":{ ""success"":true, ""hasError"":false, ""validations"":[], ""shomarehDarkhast"":null, ""shomarehBazdid"":null, ""noeBimehID"":null, ""mahaleEzam"":null, ""tarikhEzam"":null, ""sharh"":null, ""address"":null, ""ellatBazdidID"":null, ""karshenasID"":null}, ""address"":{ ""mobile"": ""09121083222"", ""tel"": ""22584746"", ""neshani"": ""پاسداران بالاتر از دولت انتهاي بهارستان2 نبش ش غياثوتد پ26و1 "", ""email"":null,
""codePosti"": ""1958633113"", ""shahrID"":701}, ""noeSystem"":1, ""shomarehPishnevis"": ""1401/1010/3210/6087/12"", ""shomarehUniqueGB"": ""10060871000012"", ""sequencePishnevis"":12, ""noeMarketing"":null, ""tarikhShoroo"":1649216640000, ""tarikhPayan"":1676755861000, ""noeBimehID"":43,""vahedSodoorID"":4849,""marketerID"":7184,""movafeghatNamehID"":null,""tarhSodoorIDList"":[],""mohlatBazdid"":null,""codeShenaseh"":""00000120608701263"",""shenasehPardakht"":null,""shomarehBimehnameh"":null,""sherkatBimehGhabl"":{""success"":true,""hasError"":false,""validations"":[],""tarikhEnghezaBimehnameh"":1645219861000,""shomarehBimehnameh"":""1/44179/0-0/99/762"",""sherkatBimehID"":108,""shomarehElhaghieh"":null},""vasilehNaghlieh"":{""success"":true,""hasError"":false,""validations"":[],""tipID"":9163,""otaghBarID"":null,""saleSakht"":1383,""sefrKiloometr"":null,""noePelakID"":1,""serialPelakID"":74,""rangID"":84,""taghvimSaleSakht"":0,""shomarehEntezami1"":""819"",""shomarehEntezami2"":""ه"",""shomarehEntezami3"":""89"",""shomarehShasi"":""NAS411100G3462871"",""shomarehMotor"":""M135543483"",""vin"":""IROO831V6979972912"",""keshvarSazandehID"":1},""ranandehList"":[{""haghighiHoghooghi"":0,""codeMelli"":""0061935735"",""naam"":""امير"",""naamKhanevadegi"":""لطفيكلاه"",""naamPedar"":""هادي"",""jensiat"":0,""tarikhTavalod"":297804600000,""melliatID"":1,""madrakTahsili"":0,""vaziatTaahol"":null,""mahalSodoor"":""0"",""mahalTavalod"":""0"",""shomarehSazman"":null,""noeSegmentSazman"":null,""noeTarafGharardad"":5,""isTarafAsli"":false,""isBimehgozar"":true,""isPardakhtKonandeh"":false,""shenasehMelliHoghooghi"":"""",""darsadSahmZinafAmval"":null,""isZinafAmval"":null,""shomarehGovahinameh"":""9600422572"",""tarikhSodoor"":1492284600000,""tarikhSodoorAvalieh"":1130445000000,""noeGovahinameh"":2,""sharayetRanandegi"":2,""moddatEtebar"":4,""shahr"":701,""maalek"":false}],""moredEstefadehID"":1,""kilometrDarzamanSodoor"":null,""tarikhKharidKhodro"":null,""tarikhTahvilKhodro"":null,""taahodJaani"":8.0E9,""taahodMaali"":3.0E8,""taahodSarneshin"":4.8E9,""mashmoolTakhfif"":0,""darsadTakhfifSalesBG"":5.0,""darsadTakhfifSales"":0.0,""tedaadSaalSalesBG"":1,""tedaadSaalSales"":2,""darsadTakhfifHavadesBG"":5.0,""darsadTakhfifHavades"":0.0,""tedaadSaalHavadesBG"":1,""tedaadSaalHavades"":2,""vaziatKhesaratSalesBGID"":2,""vaziatKhesaratHavadesBGID"":62,""shomarehBimehnamehEnteghali"":null,""sherkatBimehEnteghaliID"":null},""vahedPooli"":""ريال"",""shomarehBimehnameh"":""1401/1010/3210/6087/4"",""shomarehBimehnamehMarkazi"":null,""id"":16766,""karshnasiID"":null,""tarhSodoorIDList"":[],""asnadMaaliList"":[{""noeMostanad"":""واریزنقدیبهحساب"",""codehenaseh"":""00000120608701263"",""shenasehPardakht"":null,""tarikhSarresid"":1649492322323,""mablagh"":4.2411E7,""vahedPooli"":""ريال"",""hesabBimeh"":""8699343547"",""baank"":""ملت""}],""haghbimehKhales"":3.9163138E7,""maaliat"":2165573.0,""avarez"":1082786.0,""haghbimeh"":4.2411E7,""haghBimehDetailList"":[{""haghBimeh"":3070260.0,""haghBimehGheyrNesbi"":3070260.0,""haghBimehNesbi"":0.0,""haghBimehEzafiBargashti"":0.0,""naam"":""سهمصندوقموضوعبندبماده24"",""code"":""jarimeh_dirkard"",""baModdat"":1,""olaviat"":15},{""haghBimeh"":-4010320.0,""haghBimehGheyrNesbi"":-4010320.0,""haghBimehNesbi"":0.0,""haghBimehEzafiBargashti"":0.0,""naam"":""تخفيفعدمخسارتپايه"",""code"":""takhfif_adam_khesarat"",""baModdat"":0,""olaviat"":7},{""haghBimeh"":3.7833206E7,""haghBimehGheyrNesbi"":3.7833206E7,""haghBimehNesbi"":0.0,""haghBimehEzafiBargashti"":0.0,""naam"":""حقبيمهپايهثالث"",""code"":""haghe_bimeh_payeh"",""baModdat"":0,""olaviat"":1},{""haghBimeh"":2269992.0,""haghBimehGheyrNesbi"":2269992.0,""haghBimehNesbi"":0.0,""haghBimehEzafiBargashti"":0.0,""naam"":""سالساختثالث"",""code"":""haghe_bimeh_saal_sakht"",""baModdat"":0,""olaviat"":2}],""darsadTakhfifSales"":0.0,""darsadTakhfifHavades"":0.0,""tedaadSaalAdamKhesaratSales"":2,""tedaadSaalAdamKhesaratHavades"":2}";
            }
            private string GenerateUnSuccessResponse()
            {
                return @"{
    ""success"": false,
    ""hasError"": true,
    ""validations"": [
        {
            ""name"": ""sodoorShakhsSalesParameterDTO_tedaadSaalHavadesBG_required"",
            ""errMsgKey"": ""sodoorShakhsSalesParameterDTO_tedaadSaalHavadesBG_required"",
            ""parameters"": [],
            ""warning"": false
        },
        {
            ""name"": ""sodoorShakhsSalesParameterDTO_darsadTakhfifSalesBG_required"",
            ""errMsgKey"": ""sodoorShakhsSalesParameterDTO_darsadTakhfifSalesBG_required"",
            ""parameters"": [],
            ""warning"": false
        },
        {
            ""name"": ""sodoorShakhsSalesParameterDTO_darsadTakhfifHavadesBG_required"",
            ""errMsgKey"": ""sodoorShakhsSalesParameterDTO_darsadTakhfifHavadesBG_required"",
            ""parameters"": [],
            ""warning"": false
        },
        {
            ""name"": ""sodoorShakhsSalesParameterDTO_tedaadSaalSalesBG_required"",
            ""errMsgKey"": ""sodoorShakhsSalesParameterDTO_tedaadSaalSalesBG_required"",
            ""parameters"": [],
            ""warning"": false
        }
    ],
    ""result"": {
        ""success"": true,
        ""hasError"": false,
        ""validations"": [],
        ""parameter"": {
            ""success"": true,
            ""hasError"": false,
            ""validations"": [],
            ""tarafGharardadList"": [
                {
                    ""haghighiHoghooghi"": 0,
                    ""codeMelli"": ""4560124566"",
                    ""naam"": ""كيارا"",
                    ""naamKhanevadegi"": ""اعتصام"",
                    ""naamPedar"": null,
                    ""jensiat"": 1,
                    ""tarikhTavalod"": 764726400000,
                    ""melliatID"": 29,
                    ""madrakTahsili"": null,
                    ""vaziatTaahol"": null,
                    ""mahalSodoor"": ""سمنان"",
                    ""mahalTavalod"": """",
                    ""shomarehSazman"": ""86586586"",
                    ""noeSegmentSazman"": 1,
                    ""noeTarafGharardad"": null,
                    ""isTarafAsli"": false,
                    ""isBimehgozar"": true,
                    ""isPardakhtKonandeh"": true,
                    ""shenasehMelliHoghooghi"": null,
                    ""darsadSahmZinafAmval"": null,
                    ""isZinafAmval"": null,
                },
                {
                    ""haghighiHoghooghi"": 0,
                    ""codeMelli"": ""2281865819"",
                    ""naam"": ""محمدصادق"",
                    ""naamKhanevadegi"": ""دبستاني"",
                    ""naamPedar"": null,
                    ""jensiat"": 0,
                    ""tarikhTavalod"": 790806600000,
                    ""melliatID"": 29,
                    ""madrakTahsili"": 1,
                    ""vaziatTaahol"": 1,
                    ""mahalSodoor"": ""تهران"",
                    ""mahalTavalod"": """",
                    ""shomarehSazman"": """",
                    ""noeSegmentSazman"": null,
                    ""noeTarafGharardad"": 9,
                    ""isTarafAsli"": true,
                    ""isBimehgozar"": true,
                    ""isPardakhtKonandeh"": false,
                    ""shenasehMelliHoghooghi"": null,
                    ""darsadSahmZinafAmval"": null,
                    ""isZinafAmval"": null,
                }
            ],
            ""karshenasi"": {
                ""success"": true,
                ""hasError"": false,
                ""validations"": [],
                ""shomarehDarkhast"": null,
                ""shomarehBazdid"": null,
                ""noeBimehID"": null,
                ""mahaleEzam"": null,
                ""tarikhEzam"": null,
                ""sharh"": null,
                ""address"": null,
                ""ellatBazdidID"": null,
                ""karshenasID"": null
            },
            ""address"": {
                ""mobile"": ""09354606986"",
                ""tel"": ""34443328"",
                ""neshani"": ""ميان جاده - خيابان عدل - كوچه حر - ساختمان - ناجي 2 پلاك 22 واحد 17"",
                ""email"": """",
                ""codePosti"": ""3193647975"",
                ""shahrID"": 350
            },
            ""noeSystem"": 1,
            ""shomarehPishnevis"": null,
            ""shomarehUniqueGB"": ""10278031016"",
            ""sequencePishnevis"": null,
            ""noeMarketing"": null,
            ""tarikhShoroo"": 1641501001000,
            ""tarikhPayan"": 1673037001000,
            ""noeBimehID"": 43,
            ""vahedSodoorID"": 2721,
            ""marketerID"": null,
            ""movafeghatNamehID"": null,
            ""tarhSodoorIDList"": [
                10644621
            ],
            ""mohlatBazdid"": null,
            ""codeShenaseh"": null,
            ""shenasehPardakht"": null,
            ""shomarehBimehnameh"": null,
            ""sherkatBimehGhabl"": {
                ""success"": true,
                ""hasError"": false,
                ""validations"": [],
                ""tarikhEnghezaBimehnameh"": 10278030966,
                ""shomarehBimehnameh"": ""1/48393/0-0/99/813"",
                ""sherkatBimehID"": 115,
                ""shomarehElhaghieh"": null
            },
            ""vasilehNaghlieh"": {
                ""success"": true,
                ""hasError"": false,
                ""validations"": [],
                ""tipID"": 158,
                ""otaghBarID"": null,
                ""saleSakht"": 1383,
                ""sefrKiloometr"": 1,
                ""noePelakID"": 1,
                ""serialPelakID"": 1,
                ""rangID"": 21,
                ""taghvimSaleSakht"": 0,
                ""shomarehEntezami1"": ""672"",
                ""shomarehEntezami2"": ""ش"",
                ""shomarehEntezami3"": ""77"",
                ""shomarehShasi"": ""THK7478585478989"",
                ""shomarehMotor"": ""58321988989"",
                ""vin"": ""THK7478585478989"",
                ""keshvarSazandehID"": 29
            },
            ""ranandehList"": [
                {
                    ""haghighiHoghooghi"": 0,
                    ""codeMelli"": ""0063913887"",
                    ""naam"": ""فاطمه"",
                    ""naamKhanevadegi"": ""شرافت جهرمي"",
                    ""naamPedar"": null,
                    ""jensiat"": 1,
                    ""tarikhTavalod"": 481321800000,
                    ""melliatID"": 29,
                    ""madrakTahsili"": 1,
                    ""vaziatTaahol"": 1,
                    ""mahalSodoor"": ""سمنان"",
                    ""mahalTavalod"": """",
                    ""shomarehSazman"": """",
                    ""noeSegmentSazman"": null,
                    ""noeTarafGharardad"": 5,
                    ""isTarafAsli"": false,
                    ""isBimehgozar"": true,
                    ""isPardakhtKonandeh"": false,
                    ""shenasehMelliHoghooghi"": null,
                    ""darsadSahmZinafAmval"": null,
                    ""isZinafAmval"": null,
                    ""shomarehGovahinameh"": ""9856312547"",
                    ""tarikhSodoor"": 1459625400000,
                    ""tarikhSodoorAvalieh"": 1270236600000,
                    ""noeGovahinameh"": 2,
                    ""sharayetRanandegi"": 3,
                    ""moddatEtebar"": 3,
                    ""shahr"": 350,
                    ""maalek"": false
                }
            ],
            ""moredEstefadehID"": 24,
            ""kilometrDarzamanSodoor"": null,
            ""tarikhKharidKhodro"": null,
            ""tarikhTahvilKhodro"": null,
            ""taahodJaani"": 6.4E9,
            ""taahodMaali"": 1.6E8,
            ""taahodSarneshin"": 4.8E9,
            ""mashmoolTakhfif"": 0,
            ""darsadTakhfifSalesBG"": null,
            ""darsadTakhfifSales"": null,
            ""tedaadSaalSalesBG"": null,
            ""tedaadSaalSales"": null,
            ""darsadTakhfifHavadesBG"": null,
            ""darsadTakhfifHavades"": null,
            ""tedaadSaalHavadesBG"": null,
            ""tedaadSaalHavades"": null,
            ""vaziatKhesaratSalesBGID"": 1,
            ""vaziatKhesaratHavadesBGID"": 107,
            ""shomarehBimehnamehEnteghali"": """",
            ""sherkatBimehEnteghaliID"": null
        },
        ""vahedPooli"": null,
        ""shomarehBimehnameh"": null,
        ""shomarehBimehnamehMarkazi"": null,
        ""id"": null,
        ""karshnasiID"": null,
        ""tarhSodoorIDList"": [],
        ""asnadMaaliList"": [],
        ""haghbimehKhales"": null,
        ""maaliat"": null,
        ""avarez"": null,
        ""haghbimeh"": null,
        ""haghBimehDetailList"": [],
        ""darsadTakhfifSales"": null,
        ""darsadTakhfifHavades"": null,
        ""tedaadSaalAdamKhesaratSales"": null,
        ""tedaadSaalAdamKhesaratHavades"": null
    },
    ""codeShenaseh"": null,
    ""shenasehPardakht"": null,
    ""mablagh"": null,
    ""refID"": null
}";
            }
            #endregion
        }
    }
}
