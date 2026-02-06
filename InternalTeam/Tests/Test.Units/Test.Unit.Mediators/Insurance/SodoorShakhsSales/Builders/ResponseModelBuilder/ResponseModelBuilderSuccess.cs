using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Insurance.SodoorShakhsSales.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public  InputTest OutFlowValidData
        {
            get
            {
                return new InputTest
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel()
                };
            }
        }

        public  InputTest OutFlowValidDataSuccessBefore
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModelSuccessBefore()
                };
            }
        }

        #region PrivateMethods
        private static string BuildValidModel()
        {
            return $@"{{
 ""success"": true,
 ""hasError"": true,
 ""validations"": [
 {{
 ""name"": ""{RandomGenerator.StringMaker.Get()}"",
 ""errMsgKey"": ""{RandomGenerator.StringMaker.Get()}"",
 ""parameters"": [
 ""null""
 ],
 ""warning"": false
 }}
 ],
 ""parameter"": {{
 ""success"": true,
 ""hasError"": false,
 ""validations"": [],
 ""tarafGharardadList"": [
 {{
 ""haghighiHoghooghi"": {RandomGenerator.IntegerMaker.Get()},
 ""codeMelli"": ""{RandomGenerator.StringMaker.Get()}"",
 ""naam"": ""{RandomGenerator.StringMaker.Get()}"",
 ""naamKhanevadegi"": ""{RandomGenerator.StringMaker.Get()}"",
 ""naamPedar"": null,
 ""jensiat"": {RandomGenerator.IntegerMaker.Get()},
 ""tarikhTavalod"": {RandomGenerator.LongMaker.Get()},
 ""melliatID"": {RandomGenerator.IntegerMaker.Get()},
 ""madrakTahsili"": null,
 ""vaziatTaahol"": null,
 ""mahalSodoor"": null,
 ""mahalTavalod"": null,
 ""shomarehSazman"": null,
 ""noeSegmentSazman"": null,
 ""noeTarafGharardad"": {RandomGenerator.IntegerMaker.Get()},
 ""isTarafAsli"": true,
 ""isBimehgozar"": true,
 ""isPardakhtKonandeh"": true,
 ""shenasehMelliHoghooghi"": """",
 ""darsadSahmZinafAmval"": null,
 ""isZinafAmval"": null
 }}
 ],
 ""karshenasi"": {{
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
 }},
 ""address"": {{
 ""mobile"": ""{RandomGenerator.StringMaker.Get()}"",
 ""tel"": ""{RandomGenerator.StringMaker.Get()}"",
 ""neshani"": ""{RandomGenerator.StringMaker.Get()}"",
 ""email"": null,
 ""codePosti"": ""{RandomGenerator.StringMaker.Get()}"",
 ""shahrID"": {RandomGenerator.IntegerMaker.Get()}
 }},
 ""noeSystem"": {RandomGenerator.IntegerMaker.Get()},
 ""shomarehPishnevis"": ""{RandomGenerator.StringMaker.Get()}"",
 ""shomarehUniqueGB"": ""{RandomGenerator.StringMaker.Get()}"",
 ""sequencePishnevis"": {RandomGenerator.IntegerMaker.Get()},
 ""noeMarketing"": null,
 ""tarikhShoroo"": {RandomGenerator.LongMaker.Get()},
 ""tarikhPayan"": {RandomGenerator.LongMaker.Get()},
 ""noeBimehID"": {RandomGenerator.IntegerMaker.Get()},
 ""vahedSodoorID"": {RandomGenerator.IntegerMaker.Get()},
 ""marketerID"": {RandomGenerator.IntegerMaker.Get()},
 ""movafeghatNamehID"": null,
 ""tarhSodoorIDList"": [],
 ""mohlatBazdid"": null,
 ""codeShenaseh"": ""{RandomGenerator.StringMaker.Get()}"",
 ""shenasehPardakht"": null,
 ""shomarehBimehnameh"": null,
 ""sherkatBimehGhabl"": {{
 ""success"": true,
 ""hasError"": false,
 ""validations"": [],
 ""tarikhEnghezaBimehnameh"": {RandomGenerator.LongMaker.Get()},
 ""shomarehBimehnameh"": ""{RandomGenerator.StringMaker.Get()}"",
 ""sherkatBimehID"": {RandomGenerator.IntegerMaker.Get()},
 ""shomarehElhaghieh"": null
 }},
 ""vasilehNaghlieh"": {{
 ""success"": true,
 ""hasError"": false,
 ""validations"": [],
 ""tipID"": {RandomGenerator.IntegerMaker.Get()},
 ""otaghBarID"": null,
 ""saleSakht"": {RandomGenerator.IntegerMaker.Get()},
 ""sefrKiloometr"": null,
 ""noePelakID"": {RandomGenerator.IntegerMaker.Get()},
 ""serialPelakID"": {RandomGenerator.IntegerMaker.Get()},
 ""rangID"": {RandomGenerator.IntegerMaker.Get()},
 ""taghvimSaleSakht"": {RandomGenerator.IntegerMaker.Get()},
 ""shomarehEntezami1"": ""{RandomGenerator.IntegerMaker.Get()}"",
 ""shomarehEntezami2"": ""{RandomGenerator.StringMaker.Get()}"",
 ""shomarehEntezami3"": ""{RandomGenerator.IntegerMaker.Get()}"",
 ""shomarehShasi"": ""{RandomGenerator.IntegerMaker.Get()}"",
 ""shomarehMotor"": ""{RandomGenerator.IntegerMaker.Get()}"",
 ""vin"": ""{RandomGenerator.StringMaker.Get()}"",
 ""keshvarSazandehID"": {RandomGenerator.IntegerMaker.Get()}
 }},
 ""ranandehList"": [
 {{
 ""haghighiHoghooghi"": {RandomGenerator.IntegerMaker.Get()},
 ""codeMelli"": ""{RandomGenerator.StringMaker.Get()}"",
 ""naam"": ""{RandomGenerator.StringMaker.Get()}"",
 ""naamKhanevadegi"": ""{RandomGenerator.StringMaker.Get()}"",
 ""naamPedar"": ""{RandomGenerator.StringMaker.Get()}"",
 ""jensiat"": {RandomGenerator.IntegerMaker.Get()},
 ""tarikhTavalod"": {RandomGenerator.LongMaker.Get()},
 ""melliatID"": {RandomGenerator.IntegerMaker.Get()},
 ""madrakTahsili"": {RandomGenerator.IntegerMaker.Get()},
 ""vaziatTaahol"": null,
 ""mahalSodoor"": ""{RandomGenerator.StringMaker.Get()}"",
 ""mahalTavalod"": ""{RandomGenerator.StringMaker.Get()}"",
 ""shomarehSazman"": null,
 ""noeSegmentSazman"": null,
 ""noeTarafGharardad"": {RandomGenerator.IntegerMaker.Get()},
 ""isTarafAsli"": false,
 ""isBimehgozar"": true,
 ""isPardakhtKonandeh"": false,
 ""shenasehMelliHoghooghi"": """",
 ""darsadSahmZinafAmval"": null,
 ""isZinafAmval"": null,
 ""shomarehGovahinameh"": ""{RandomGenerator.LongMaker.Get()}"",
 ""tarikhSodoor"": {RandomGenerator.LongMaker.Get()},
 ""tarikhSodoorAvalieh"": {RandomGenerator.LongMaker.Get()},
 ""noeGovahinameh"": {RandomGenerator.IntegerMaker.Get()},
 ""sharayetRanandegi"": {RandomGenerator.IntegerMaker.Get()},
 ""moddatEtebar"": {RandomGenerator.IntegerMaker.Get()},
 ""shahr"": {RandomGenerator.IntegerMaker.Get()},
 ""maalek"": false
 }}
 ],
 ""moredEstefadehID"": {RandomGenerator.IntegerMaker.Get()},
 ""kilometrDarzamanSodoor"": null,
 ""tarikhKharidKhodro"": null,
 ""tarikhTahvilKhodro"": null,
 ""taahodJaani"": {RandomGenerator.DoubleMaker.Get()},
 ""taahodMaali"": {RandomGenerator.DoubleMaker.Get()},
 ""taahodSarneshin"": {RandomGenerator.DoubleMaker.Get()},
 ""mashmoolTakhfif"": {RandomGenerator.IntegerMaker.Get()},
 ""darsadTakhfifSalesBG"": {RandomGenerator.DoubleMaker.Get()},
 ""darsadTakhfifSales"": {RandomGenerator.DoubleMaker.Get()},
 ""tedaadSaalSalesBG"": {RandomGenerator.IntegerMaker.Get()},
 ""tedaadSaalSales"": {RandomGenerator.IntegerMaker.Get()},
 ""darsadTakhfifHavadesBG"": {RandomGenerator.DoubleMaker.Get()},
 ""darsadTakhfifHavades"": {RandomGenerator.DoubleMaker.Get()},
 ""tedaadSaalHavadesBG"": {RandomGenerator.IntegerMaker.Get()},
 ""tedaadSaalHavades"": {RandomGenerator.IntegerMaker.Get()},
 ""vaziatKhesaratSalesBGID"": {RandomGenerator.IntegerMaker.Get()},
 ""vaziatKhesaratHavadesBGID"": {RandomGenerator.IntegerMaker.Get()},
 ""shomarehBimehnamehEnteghali"": null,
 ""sherkatBimehEnteghaliID"": null
 }},
 ""vahedPooli"": ""{RandomGenerator.IntegerMaker.Get()}"",
 ""shomarehBimehnameh"": ""{RandomGenerator.StringMaker.Get()}"",
 ""shomarehBimehnamehMarkazi"": null,
 ""id"": {RandomGenerator.IntegerMaker.Get()},
 ""karshnasiID"": null,
 ""tarhSodoorIDList"": [],
 ""asnadMaaliList"": [
 {{
 ""noeMostanad"": ""{RandomGenerator.StringMaker.Get()}"",
 ""codehenaseh"": ""{RandomGenerator.StringMaker.Get()}"",
 ""shenasehPardakht"": null,
 ""tarikhSarresid"": {RandomGenerator.LongMaker.Get()},
 ""mablagh"": {RandomGenerator.DoubleMaker.Get()},
 ""vahedPooli"": ""{RandomGenerator.StringMaker.Get()}"",
 ""hesabBimeh"": ""{RandomGenerator.StringMaker.Get()}"",
 ""baank"": ""{RandomGenerator.StringMaker.Get()}""
 }}
 ],
 ""haghbimehKhales"": {RandomGenerator.DoubleMaker.Get()},
 ""maaliat"": {RandomGenerator.DoubleMaker.Get()},
 ""avarez"": {RandomGenerator.DoubleMaker.Get()},
 ""haghbimeh"": {RandomGenerator.DoubleMaker.Get()},
 ""haghBimehDetailList"": [
 {{
 ""haghBimeh"": {RandomGenerator.DoubleMaker.Get()},
 ""haghBimehGheyrNesbi"": {RandomGenerator.DoubleMaker.Get()},
 ""haghBimehNesbi"": {RandomGenerator.DoubleMaker.Get()},
 ""haghBimehEzafiBargashti"": {RandomGenerator.DoubleMaker.Get()},
 ""naam"": ""{RandomGenerator.StringMaker.Get()}"",
 ""code"": ""{RandomGenerator.StringMaker.Get()}"",
 ""baModdat"": {RandomGenerator.IntegerMaker.Get()},
 ""olaviat"": {RandomGenerator.IntegerMaker.Get()}
 }},
 {{
 ""haghBimeh"":{RandomGenerator.DoubleMaker.Get()},
 ""haghBimehGheyrNesbi"": {RandomGenerator.DoubleMaker.Get()},
 ""haghBimehNesbi"": {RandomGenerator.DoubleMaker.Get()},
 ""haghBimehEzafiBargashti"": {RandomGenerator.DoubleMaker.Get()},
 ""naam"": ""{RandomGenerator.StringMaker.Get()}"",
 ""code"": ""{RandomGenerator.StringMaker.Get()}"",
 ""baModdat"": {RandomGenerator.IntegerMaker.Get()},
 ""olaviat"": {RandomGenerator.IntegerMaker.Get()}
 }},
 {{
 ""haghBimeh"": {RandomGenerator.DoubleMaker.Get()},
 ""haghBimehGheyrNesbi"": {RandomGenerator.DoubleMaker.Get()},
 ""haghBimehNesbi"": {RandomGenerator.DoubleMaker.Get()},
 ""haghBimehEzafiBargashti"": {RandomGenerator.DoubleMaker.Get()},
 ""naam"": ""{RandomGenerator.StringMaker.Get()}"",
 ""code"": ""{RandomGenerator.StringMaker.Get()}"",
 ""baModdat"": {RandomGenerator.IntegerMaker.Get()},
 ""olaviat"": {RandomGenerator.IntegerMaker.Get()}
 }},
 {{
 ""haghBimeh"": {RandomGenerator.DoubleMaker.Get()},
 ""haghBimehGheyrNesbi"": {RandomGenerator.DoubleMaker.Get()},
 ""haghBimehNesbi"": {RandomGenerator.DoubleMaker.Get()},
 ""haghBimehEzafiBargashti"": {RandomGenerator.DoubleMaker.Get()},
 ""naam"": ""{RandomGenerator.StringMaker.Get()}"",
 ""code"": ""{RandomGenerator.StringMaker.Get()}"",
 ""baModdat"": {RandomGenerator.IntegerMaker.Get()},
 ""olaviat"": {RandomGenerator.IntegerMaker.Get()}
 }}
 ],
 ""darsadTakhfifSales"": {RandomGenerator.DoubleMaker.Get()},
 ""darsadTakhfifHavades"": {RandomGenerator.DoubleMaker.Get()},
 ""tedaadSaalAdamKhesaratSales"": {RandomGenerator.IntegerMaker.Get()},
 ""tedaadSaalAdamKhesaratHavades"": {RandomGenerator.IntegerMaker.Get()}
}}";
        }

        private static string BuildValidModelSuccessBefore()
        {
            return $@"{{""success"":false,
""hasError"":true,
""validations"":[{{""name"":""{RandomGenerator.StringMaker.Get()}"",
""errMsgKey"":""sodoorGharardadBimehParameterDTO_uuid_sader_shodeh"",
""parameters"":[""{RandomGenerator.StringMaker.Get()}""],
""warning"":false}}],
""parameter"":null,
""vahedPooli"":null,
""shomarehBimehnameh"":null,
""shomarehBimehnamehMarkazi"":null,
""id"":null,
""karshnasiID"":null,
""tarhSodoorIDList"":[],
""asnadMaaliList"":[],
""haghbimehKhales"":null,
""maaliat"":null,
""avarez"":null,
""haghbimeh"":null,
""haghBimehDetailList"":[],
""darsadTakhfifSales"":null,
""darsadTakhfifHavades"":null,
""tedaadSaalAdamKhesaratSales"":null,
""tedaadSaalAdamKhesaratHavades"":null}}";
        }
        #endregion
    }
}
