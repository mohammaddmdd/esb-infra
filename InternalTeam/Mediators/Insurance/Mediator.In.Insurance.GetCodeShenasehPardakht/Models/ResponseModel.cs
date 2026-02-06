using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Insurance.GetCodeShenasehPardakht.Models
{
    public class TarafGharardadListItem
    {
        public string haghighiHoghooghi { get; set; }
        public string codeMelli { get; set; }
        public string naam { get; set; }
        public string naamKhanevadegi { get; set; }
        public string naamPedar { get; set; }
        public string jensiat { get; set; }
        public string tarikhTavalod { get; set; }
        public string melliatID { get; set; }
        public string madrakTahsili { get; set; }
        public string vaziatTaahol { get; set; }
        public string mahalSodoor { get; set; }
        public string mahalTavalod { get; set; }
        public string shomarehSazman { get; set; }
        public string noeSegmentSazman { get; set; }
        public string noeTarafGharardad { get; set; }
        public string isTarafAsli { get; set; }
        public string isBimehgozar { get; set; }
        public string isPardakhtKonandeh { get; set; }
        public string shenasehMelliHoghooghi { get; set; }
        public string darsadSahmZinafAmval { get; set; }
        public string isZinafAmval { get; set; }
    }

    public class Karshenasi
    {
        public string success { get; set; }
        public string hasError { get; set; }
        public List<Validation> validations { get; set; }
        public string shomarehDarkhast { get; set; }
        public string shomarehBazdid { get; set; }
        public string noeBimehID { get; set; }
        public string mahaleEzam { get; set; }
        public string tarikhEzam { get; set; }
        public string sharh { get; set; }
        public string address { get; set; }
        public string ellatBazdidID { get; set; }
        public string karshenasID { get; set; }
    }

    public class ContactDetails

    {
        public string mobile { get; set; }
        public string tel { get; set; }
        public string address { get; set; }
        public string email { get; set; }
        public string codePosti { get; set; }
        public string shahrID { get; set; }
    }

    public class SherkatBimehGhabl
    {
        public string success { get; set; }
        public string hasError { get; set; }
        public List<Validation> validations { get; set; }
        public string tarikhEnghezaBimehnameh { get; set; }
        public string shomarehBimehnameh { get; set; }
        public string sherkatBimehID { get; set; }
        public string shomarehElhaghieh { get; set; }
    }

    public class VasilehNaghlieh
    {
        public string success { get; set; }
        public string hasError { get; set; }
        public List<Validation> validations { get; set; }
        public string tipID { get; set; }
        public string otaghBarID { get; set; }
        public string saleSakht { get; set; }
        public string sefrKiloometr { get; set; }
        public string noePelakID { get; set; }
        public string serialPelakID { get; set; }
        public string rangID { get; set; }
        public string taghvimSaleSakht { get; set; }
        public string shomarehEntezami1 { get; set; }
        public string shomarehEntezami2 { get; set; }
        public string shomarehEntezami3 { get; set; }
        public string shomarehShasi { get; set; }
        public string shomarehMotor { get; set; }
        public string vin { get; set; }
        public string keshvarSazandehID { get; set; }
    }

    public class RanandehListItem
    {
        public string haghighiHoghooghi { get; set; }
        public string codeMelli { get; set; }
        public string naam { get; set; }
        public string naamKhanevadegi { get; set; }
        public string naamPedar { get; set; }
        public string jensiat { get; set; }
        public string tarikhTavalod { get; set; }
        public string melliatID { get; set; }
        public string madrakTahsili { get; set; }
        public string vaziatTaahol { get; set; }
        public string mahalSodoor { get; set; }
        public string mahalTavalod { get; set; }
        public string shomarehSazman { get; set; }
        public string noeSegmentSazman { get; set; }
        public string noeTarafGharardad { get; set; }
        public string isTarafAsli { get; set; }
        public string isBimehgozar { get; set; }
        public string isPardakhtKonandeh { get; set; }
        public string shenasehMelliHoghooghi { get; set; }
        public string darsadSahmZinafAmval { get; set; }
        public string isZinafAmval { get; set; }
        public string shomarehGovahinameh { get; set; }
        public string tarikhSodoor { get; set; }
        public string tarikhSodoorAvalieh { get; set; }
        public string noeGovahinameh { get; set; }
        public string sharayetRanandegi { get; set; }
        public string moddatEtebar { get; set; }
        public string shahr { get; set; }
        public string maalek { get; set; }
    }

    public class Parameter
    {
        public string success { get; set; }
        public string hasError { get; set; }
        public List<Validation> validations { get; set; }
        public List<TarafGharardadListItem> tarafGharardadList { get; set; }
        public Karshenasi karshenasi { get; set; }
        public ContactDetails address { get; set; }
        public string noeSystem { get; set; }
        public string shomarehPishnevis { get; set; }
        public string shomarehUniqueGB { get; set; }
        public string sequencePishnevis { get; set; }
        public string noeMarketing { get; set; }
        public string tarikhShoroo { get; set; }
        public string tarikhPayan { get; set; }
        public string noeBimehID { get; set; }
        public string vahedSodoorID { get; set; }
        public string marketerID { get; set; }
        public string movafeghatNamehID { get; set; }
        public List<int> tarhSodoorIDList { get; set; }
        public string mohlatBazdid { get; set; }
        public string codeShenaseh { get; set; }
        public string shenasehPardakht { get; set; }
        public string shomarehBimehnameh { get; set; }
        public SherkatBimehGhabl sherkatBimehGhabl { get; set; }
        public VasilehNaghlieh vasilehNaghlieh { get; set; }
        public List<RanandehListItem> ranandehList { get; set; }
        public string moredEstefadehID { get; set; }
        public string kilometrDarzamanSodoor { get; set; }
        public string tarikhKharidKhodro { get; set; }
        public string tarikhTahvilKhodro { get; set; }
        public string taahodJaani { get; set; }
        public string taahodMaali { get; set; }
        public string taahodSarneshin { get; set; }
        public string mashmoolTakhfif { get; set; }
        public string darsadTakhfifSalesBG { get; set; }
        public string darsadTakhfifSales { get; set; }
        public string tedaadSaalSalesBG { get; set; }
        public string tedaadSaalSales { get; set; }
        public string darsadTakhfifHavadesBG { get; set; }
        public string darsadTakhfifHavades { get; set; }
        public string tedaadSaalHavadesBG { get; set; }
        public string tedaadSaalHavades { get; set; }
        public string vaziatKhesaratSalesBGID { get; set; }
        public string vaziatKhesaratHavadesBGID { get; set; }
        public string shomarehBimehnamehEnteghali { get; set; }
        public string sherkatBimehEnteghaliID { get; set; }
    }

    public class HaghBimehDetailListItem
    {
        public string haghBimeh { get; set; }
        public string haghBimehGheyrNesbi { get; set; }
        public string haghBimehNesbi { get; set; }
        public string haghBimehEzafiBargashti { get; set; }
        public string naam { get; set; }
        public string code { get; set; }
        public string baModdat { get; set; }
        public string olaviat { get; set; }
    }

    public class AnyResult
    {
        public string success { get; set; }
        public string hasError { get; set; }
        public List<Validation> validations { get; set; }
        public Parameter parameter { get; set; }
        public string vahedPooli { get; set; }
        public string shomarehBimehnameh { get; set; }
        public string shomarehBimehnamehMarkazi { get; set; }
        public string id { get; set; }
        public string karshnasiID { get; set; }
        public List<int> tarhSodoorIDList { get; set; }
        public List<AsnadMaaliList> asnadMaaliList { get; set; }
        public string haghbimehKhales { get; set; }
        public string maaliat { get; set; }
        public string avarez { get; set; }
        public string haghbimeh { get; set; }
        public List<HaghBimehDetailListItem> haghBimehDetailList { get; set; }
        public string darsadTakhfifSales { get; set; }
        public string darsadTakhfifHavades { get; set; }
        public string tedaadSaalAdamKhesaratSales { get; set; }
        public string tedaadSaalAdamKhesaratHavades { get; set; }
    }

    public class ResponseModel
    {
        public bool success { get; set; }
        public string hasError { get; set; }
        public List<Validation> validations { get; set; }
        public AnyResult result { get; set; }
        public string codeShenaseh { get; set; }
        public string shenasehPardakht { get; set; }
        public double? mablagh { get; set; }
        public string refID { get; set; }
    }
    public class Validation
    {
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("errMsgKey")]
        public string ErrMsgKey { get; set; }
        [JsonProperty("parameters")]
        public string[] Parameters { get; set; }
        [JsonProperty("warning")]
        public bool Warning { get; set; }
    }

    public class AsnadMaaliList
    {
        [JsonProperty("noeMostanad")]
        public string NoeMostanad { get; set; }
        [JsonProperty("codehenaseh")]
        public string Codehenaseh { get; set; }
        [JsonProperty("shenasehPardakht")]
        public string ShenasehPardakht { get; set; }
        [JsonProperty("tarikhSarresid")]
        public string? TarikhSarresid { get; set; }
        [JsonProperty("mablagh")]
        public double? Mablagh { get; set; }
        [JsonProperty("vahedPooli")]
        public string VahedPooli { get; set; }
        [JsonProperty("hesabBimeh")]
        public string HesabBimeh { get; set; }
        [JsonProperty("baank")]
        public string Baank { get; set; }
    }
}