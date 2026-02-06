using Mediator.In.Insurance.SodoorShakhsSales.Convertor;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Insurance.SodoorShakhsSales.Models
{
    public class ResponseModel
    {
        [JsonProperty("success")]
        public bool Success { get; set; }
        [JsonProperty("hasError")]
        public bool HasError { get; set; }
        [JsonProperty("validations")]
        public List<Validation> Validations { get; set; }
        [JsonProperty("parameter")]
        public Parameter Parameter { get; set; }
        [JsonProperty("vahedPooli")]
        public string VahedPooli { get; set; }
        [JsonProperty("shomarehBimehnameh")]
        public string ShomarehBimehnameh { get; set; }
        [JsonProperty("shomarehBimehnamehMarkazi")]
        public string ShomarehBimehnamehMarkazi { get; set; }
        [JsonProperty("id")]
        public string Id { get; set; }
        [JsonProperty("karshnasiID")]
        public string KarshnasiID { get; set; }
        [JsonProperty("tarhSodoorIDList")]
        public List<string> TarhSodoorIDList { get; set; }
        [JsonProperty("AsnadMaaliList")]
        public List<AsnadMaaliList> AsnadMaaliList { get; set; }
        [JsonProperty("haghbimehKhales")]
        public double? HaghbimehKhales { get; set; }
        [JsonProperty("maaliat")]
        public double? Maaliat { get; set; }
        [JsonProperty("avarez")]
        public double? Avarez { get; set; }
        [JsonProperty("haghbimeh")]
        public string Haghbimeh { get; set; }
        [JsonProperty("haghBimehDetailList")]
        public List<HaghBimehDetailList> HaghBimehDetailList { get; set; }
        [JsonProperty("darsadTakhfifSales")]
        public string DarsadTakhfifSales { get; set; }
        [JsonProperty("darsadTakhfifHavades")]
        public string DarsadTakhfifHavades { get; set; }
        [JsonProperty("tedaadSaalAdamKhesaratSales")]
        public string TedaadSaalAdamKhesaratSales { get; set; }
        [JsonProperty("tedaadSaalAdamKhesaratHavades")]
        public string TedaadSaalAdamKhesaratHavades { get; set; }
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
    public class TarafGharardadList
    {
        [JsonProperty("haghighiHoghooghi")]
        public string HaghighiHoghooghi { get; set; }
        [JsonProperty("codeMelli")]
        public string CodeMelli { get; set; }
        [JsonProperty("naam")]
        public string Naam { get; set; }
        [JsonProperty("naamKhanevadegi")]
        public string NaamKhanevadegi { get; set; }
        [JsonProperty("naamPedar")]
        public string NaamPedar { get; set; }
        [JsonProperty("jensiat")]
        public string Jensiat { get; set; }
        [JsonProperty("tarikhTavalod")]
        public string TarikhTavalod { get; set; }
        [JsonProperty("melliatID")]
        public string MelliatID { get; set; }
        [JsonProperty("madrakTahsili")]
        public string MadrakTahsili { get; set; }
        [JsonProperty("vaziatTaahol")]
        public string VaziatTaahol { get; set; }
        [JsonProperty("mahalSodoor")]
        public string MahalSodoor { get; set; }
        [JsonProperty("mahalTavalod")]
        public string MahalTavalod { get; set; }
        [JsonProperty("shomarehSazman")]
        public string ShomarehSazman { get; set; }
        [JsonProperty("noeSegmentSazman")]
        public string NoeSegmentSazman { get; set; }
        [JsonProperty("noeTarafGharardad")]
        public string NoeTarafGharardad { get; set; }
        [JsonProperty("isTarafAsli")]
        public bool IsTarafAsli { get; set; }
        [JsonProperty("isBimehgozar")]
        public bool IsBimehgozar { get; set; }
        [JsonProperty("isPardakhtKonandeh")]
        public bool IsPardakhtKonandeh { get; set; }
        [JsonProperty("shenasehMelliHoghooghi")]
        public string ShenasehMelliHoghooghi { get; set; }
        [JsonProperty("darsadSahmZinafAmval")]
        public string DarsadSahmZinafAmval { get; set; }
        [JsonProperty("isZinafAmval")]
        public string IsZinafAmval { get; set; }
    }
    public class Karshenasi
    {
        [JsonProperty("success")]
        public bool Success { get; set; }
        [JsonProperty("hasError")]
        public bool HasError { get; set; }
        [JsonProperty("validations")]
        public List<Validation> Validations { get; set; }
        [JsonProperty("shomarehDarkhast")]
        public string ShomarehDarkhast { get; set; }
        [JsonProperty("shomarehBazdid")]
        public string ShomarehBazdid { get; set; }
        [JsonProperty("noeBimehID")]
        public string NoeBimehID { get; set; }
        [JsonProperty("mahaleEzam")]
        public string MahaleEzam { get; set; }
        [JsonProperty("tarikhEzam")]
        public string TarikhEzam { get; set; }
        [JsonProperty("sharh")]
        public string Sharh { get; set; }
        [JsonProperty("address")]
        public string Address { get; set; }
        [JsonProperty("ellatBazdidID")]
        public string EllatBazdidID { get; set; }
        [JsonProperty("karshenasID")]
        public string KarshenasID { get; set; }
    }
    public class Address
    {
        [JsonProperty("mobile")]
        public string Mobile { get; set; }
        [JsonProperty("tel")]
        public string Tel { get; set; }
        [JsonProperty("neshani")]
        public string Neshani { get; set; }
        [JsonProperty("email")]
        public string Email { get; set; }
        [JsonProperty("codePosti")]
        public string CodePosti { get; set; }
        [JsonProperty("ShahrID")]
        public string shahrID { get; set; }
    }
    public class SherkatBimehGhabl
    {
        [JsonProperty("success")]
        public bool Success { get; set; }
        [JsonProperty("hasError")]
        public bool HasError { get; set; }
        [JsonProperty("validations")]
        public List<Validation> Validations { get; set; }
        [JsonProperty("tarikhEnghezaBimehnameh")]
        public string TarikhEnghezaBimehnameh { get; set; }
        [JsonProperty("shomarehBimehnameh")]
        public string ShomarehBimehnameh { get; set; }
        [JsonProperty("sherkatBimehID")]
        public string SherkatBimehID { get; set; }
        [JsonProperty("shomarehElhaghieh")]
        public string ShomarehElhaghieh { get; set; }
    }
    public class VasilehNaghlieh
    {
        [JsonProperty("success")]
        public bool Success { get; set; }
        [JsonProperty("hasError")]
        public bool HasError { get; set; }
        [JsonProperty("validations")]
        public List<Validation> Validations { get; set; }
        [JsonProperty("tipID")]
        public string TipID { get; set; }
        [JsonProperty("otaghBarID")]
        public string OtaghBarID { get; set; }
        [JsonProperty("saleSakht")]
        public string SaleSakht { get; set; }
        [JsonProperty("sefrKiloometr")]
        public string SefrKiloometr { get; set; }
        [JsonProperty("noePelakID")]
        public string NoePelakID { get; set; }
        [JsonProperty("serialPelakID")]
        public string SerialPelakID { get; set; }
        [JsonProperty("rangID")]
        public string RangID { get; set; }
        [JsonProperty("taghvimSaleSakht")]
        public string TaghvimSaleSakht { get; set; }
        [JsonProperty("shomarehEntezami1")]
        public string ShomarehEntezami1 { get; set; }
        [JsonProperty("shomarehEntezami2")]
        public string ShomarehEntezami2 { get; set; }
        [JsonProperty("shomarehEntezami3")]
        public string ShomarehEntezami3 { get; set; }
        [JsonProperty("shomarehShasi")]
        public string ShomarehShasi { get; set; }
        [JsonProperty("shomarehMotor")]
        public string ShomarehMotor { get; set; }
        [JsonProperty("vin")]
        public string Vin { get; set; }
        [JsonProperty("keshvarSazandehID")]
        public string KeshvarSazandehID { get; set; }
    }
    public class RanandehList
    {
        [JsonProperty("haghighiHoghooghi")]
        public string HaghighiHoghooghi { get; set; }
        [JsonProperty("codeMelli")]
        public string CodeMelli { get; set; }
        [JsonProperty("naam")]
        public string Naam { get; set; }
        [JsonProperty("naamKhanevadegi")]
        public string NaamKhanevadegi { get; set; }
        [JsonProperty("naamPedar")]
        public string NaamPedar { get; set; }
        [JsonProperty("jensiat")]
        public string Jensiat { get; set; }
        [JsonProperty("tarikhTavalod")]
        public string TarikhTavalod { get; set; }
        [JsonProperty("melliatID")]
        public string MelliatID { get; set; }
        [JsonProperty("madrakTahsili")]
        public string MadrakTahsili { get; set; }
        [JsonProperty("vaziatTaahol")]
        public string VaziatTaahol { get; set; }
        [JsonProperty("mahalSodoor")]
        public string MahalSodoor { get; set; }
        [JsonProperty("mahalTavalod")]
        public string MahalTavalod { get; set; }
        [JsonProperty("shomarehSazman")]
        public string ShomarehSazman { get; set; }
        [JsonProperty("noeSegmentSazman")]
        public string NoeSegmentSazman { get; set; }
        [JsonProperty("noeTarafGharardad")]
        public string NoeTarafGharardad { get; set; }
        [JsonProperty("isTarafAsli")]
        public bool IsTarafAsli { get; set; }
        [JsonProperty("isBimehgozar")]
        public bool IsBimehgozar { get; set; }
        [JsonProperty("isPardakhtKonandeh")]
        public bool IsPardakhtKonandeh { get; set; }
        [JsonProperty("shenasehMelliHoghooghi")]
        public string ShenasehMelliHoghooghi { get; set; }
        [JsonProperty("darsadSahmZinafAmval")]
        public string DarsadSahmZinafAmval { get; set; }
        [JsonProperty("isZinafAmval")]
        public string IsZinafAmval { get; set; }
        [JsonProperty("shomarehGovahinameh")]
        public string ShomarehGovahinameh { get; set; }
        [JsonProperty("tarikhSodoor")]
        public string TarikhSodoor { get; set; }
        [JsonProperty("tarikhSodoorAvalieh")]
        public string TarikhSodoorAvalieh { get; set; }
        [JsonProperty("noeGovahinameh")]
        public string NoeGovahinameh { get; set; }
        [JsonProperty("sharayetRanandegi")]
        public string SharayetRanandegi { get; set; }
        [JsonProperty("moddatEtebar")]
        public string ModdatEtebar { get; set; }
        [JsonProperty("shahr")]
        public string Shahr { get; set; }
        [JsonProperty("maalek")]
        public bool Maalek { get; set; }
    }
    public class Parameter
    {
        [JsonProperty("success")]
        public bool Success { get; set; }
        [JsonProperty("hasError")]
        public bool HasError { get; set; }
        [JsonProperty("validations")]
        public List<Validation> Validations { get; set; }
        [JsonProperty("tarafGharardadList")]
        public List<TarafGharardadList> TarafGharardadList { get; set; }
        [JsonProperty("karshenasi")]
        public Karshenasi Karshenasi { get; set; }
        [JsonProperty("address")]
        public Address Address { get; set; }
        [JsonProperty("noeSystem")]
        public string NoeSystem { get; set; }
        [JsonProperty("shomarehPishnevis")]
        public string ShomarehPishnevis { get; set; }
        [JsonProperty("shomarehUniqueGB")]
        public string ShomarehUniqueGB { get; set; }
        [JsonProperty("sequencePishnevis")]
        public string SequencePishnevis { get; set; }
        [JsonProperty("noeMarketing")]
        public string NoeMarketing { get; set; }
        private string startDate;
        [JsonProperty("tarikhShoroo")]
        public string TarikhShoroo {
            get { return startDate; }
            set { startDate = string.IsNullOrEmpty(value) ? null : DateTimeConvertor.UnixTimeStampToDateTime(value); }
        }
        private string endDate;

        [JsonProperty("tarikhPayan")]
        public string TarikhPayan {
            get { return endDate; }
            set { endDate = string.IsNullOrEmpty(value) ? null : DateTimeConvertor.UnixTimeStampToDateTime(value); }
        }
        [JsonProperty("noeBimehID")]
        public string NoeBimehID { get; set; }
        [JsonProperty("vahedSodoorID")]
        public string VahedSodoorID { get; set; }
        [JsonProperty("marketerID")]
        public string MarketerID { get; set; }
        [JsonProperty("movafeghatNamehID")]
        public string MovafeghatNamehID { get; set; }
        [JsonProperty("tarhSodoorIDList")]
        public List<string> TarhSodoorIDList { get; set; }
        [JsonProperty("mohlatBazdid")]
        public string MohlatBazdid { get; set; }
        [JsonProperty("codeShenaseh")]
        public string CodeShenaseh { get; set; }
        [JsonProperty("shenasehPardakht")]
        public string ShenasehPardakht { get; set; }
        [JsonProperty("shomarehBimehnameh")]
        public string ShomarehBimehnameh { get; set; }
        [JsonProperty("sherkatBimehGhabl")]
        public SherkatBimehGhabl SherkatBimehGhabl { get; set; }
        [JsonProperty("vasilehNaghlieh")]
        public VasilehNaghlieh VasilehNaghlieh { get; set; }
        [JsonProperty("ranandehList")]
        public List<RanandehList> RanandehList { get; set; }
        [JsonProperty("moredEstefadehID")]
        public string MoredEstefadehID { get; set; }
        [JsonProperty("kilometrDarzamanSodoor")]
        public string KilometrDarzamanSodoor { get; set; }
        [JsonProperty("tarikhKharidKhodro")]
        public string TarikhKharidKhodro { get; set; }
        [JsonProperty("tarikhTahvilKhodro")]
        public string TarikhTahvilKhodro { get; set; }
        [JsonProperty("taahodJaani")]
        public string TaahodJaani { get; set; }
        [JsonProperty("taahodMaali")]
        public string TaahodMaali { get; set; }
        [JsonProperty("taahodSarneshin")]
        public string TaahodSarneshin { get; set; }
        [JsonProperty("mashmoolTakhfif")]
        public string MashmoolTakhfif { get; set; }
        [JsonProperty("darsadTakhfifSalesBG")]
        public string DarsadTakhfifSalesBG { get; set; }
        [JsonProperty("darsadTakhfifSales")]
        public string DarsadTakhfifSales { get; set; }
        [JsonProperty("tedaadSaalSalesBG")]
        public string TedaadSaalSalesBG { get; set; }
        [JsonProperty("tedaadSaalSales")]
        public string TedaadSaalSales { get; set; }
        [JsonProperty("darsadTakhfifHavadesBG")]
        public string DarsadTakhfifHavadesBG { get; set; }
        [JsonProperty("darsadTakhfifHavades")]
        public string DarsadTakhfifHavades { get; set; }
        [JsonProperty("tedaadSaalHavadesBG")]
        public string TedaadSaalHavadesBG { get; set; }
        [JsonProperty("tedaadSaalHavades")]
        public string TedaadSaalHavades { get; set; }
        [JsonProperty("vaziatKhesaratSalesBGID")]
        public string VaziatKhesaratSalesBGID { get; set; }
        [JsonProperty("vaziatKhesaratHavadesBGID")]
        public string VaziatKhesaratHavadesBGID { get; set; }
        [JsonProperty("shomarehBimehnamehEnteghali")]
        public string ShomarehBimehnamehEnteghali { get; set; }
        [JsonProperty("SherkatBimehEnteghaliID")]
        public string SherkatBimehEnteghaliID { get; set; }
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
        public string TarikhSarresid { get; set; }
       
        [JsonProperty("mablagh")]
        public double? Mablagh { get; set; }
        [JsonProperty("vahedPooli")]
        public string VahedPooli { get; set; }
        [JsonProperty("hesabBimeh")]
        public string HesabBimeh { get; set; }
        [JsonProperty("baank")]
        public string Baank { get; set; }
    }
    public class HaghBimehDetailList
    {
        [JsonProperty("haghBimeh")]
        public double? HaghBimeh { get; set; }
        [JsonProperty("haghBimehGheyrNesbi")]
        public string HaghBimehGheyrNesbi { get; set; }
        [JsonProperty("haghBimehNesbi")]
        public string HaghBimehNesbi { get; set; }
        [JsonProperty("haghBimehEzafiBargashti")]
        public string HaghBimehEzafiBargashti { get; set; }
        [JsonProperty("naam")]
        public string Naam { get; set; }
        [JsonProperty("code")]
        public string Code { get; set; }
        [JsonProperty("baModdat")]
        public string BaModdat { get; set; }
        [JsonProperty("olaviat")]
        public string Olaviat { get; set; }
    }
}




