using Mediator.In.Insurance.EstelamSales.Convertor;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Insurance.EstelamSales.Models
{
    public class Parameter
    {
       
        public bool Success { get; set; }
        public bool HasError { get; set; }
        public List<Validation> Validations { get; set; }
        public int NoeSystem { get; set; }
        private string startDate;
        public string TarikhShoroo
        {
            get { return startDate; }
            set { startDate = string.IsNullOrEmpty(value) ? null : DateTimeConvertor.UnixTimeStampToDateTime(value); }
        }
        private string endDate;
        public string TarikhPayan
        {
            get { return endDate; }
            set { endDate = string.IsNullOrEmpty(value) ? null : DateTimeConvertor.UnixTimeStampToDateTime(value); }
        }
        public int NoeBimehID { get; set; }
        public string MovafeghatNamehID { get; set; }
        public List<int> TarhSodoorIDList { get; set; }
        public int TipID { get; set; }
        public int MoredEstefadehID { get; set; }
        public int? OtaghBarID { get; set; }
        public int NoePelakID { get; set; }
        public int SaleSakht { get; set; }
        public int TaghvimSaleSakht { get; set; }
        public int SefrKiloometr { get; set; }
      
        private string buyDate;
        public string TarikhKharidKhodro
        {
            get { return buyDate; }
            set { buyDate = string.IsNullOrEmpty(value) ? null : DateTimeConvertor.UnixTimeStampToDateTime(value); }
        }
      
        private string receiveDate;

        public string TarikhTahvilKhodro
        {
            get { return receiveDate; }
            set { receiveDate = string.IsNullOrEmpty(value) ? null : DateTimeConvertor.UnixTimeStampToDateTime(value); }
        }
        public double TaahodJaani { get; set; }
        public double TaahodMaali { get; set; }
        public double TaahodSarneshin { get; set; }
      
        private string validityDate;

        public string TarikhSarresidGhabli
        {
            get { return validityDate; }
            set { validityDate = string.IsNullOrEmpty(value) ? null : DateTimeConvertor.UnixTimeStampToDateTime(value); }
        }
        public int MashmoolTakhfif { get; set; }
        public int VaziatKhesaratSalesBGID { get; set; }
        public int VaziatKhesaratHavadesBGID { get; set; }
        public double DarsadTakhfifSalesBG { get; set; }
        public double DarsadTakhfifHavadesBG { get; set; }
        public int TedaadSaalSalesBG { get; set; }
        public int TedaadSaalHavadesBG { get; set; }
        public double DarsadTakhfifSales { get; set; }
        public int TedaadSaalSales { get; set; }
        public double DarsadTakhfifHavades { get; set; }
        public int TedaadSaalHavades { get; set; }
        public bool Template { get; set; }
    }
    public class HaghBimehDetailList
    {
        public bool Success { get; set; }
        public bool HasError { get; set; }
        public List<Validation> Validations { get; set; }
        public double HaghBimeh { get; set; }
        public double HaghBimehGheyrNesbi { get; set; }
        public double HaghBimehNesbi { get; set; }
        public double HaghBimehEzafiBargashti { get; set; }
        public string Naam { get; set; }
        public string Code { get; set; }
        public int BaModdat { get; set; }
        public int Olaviat { get; set; }
    }
    public class HaghBimehList
    {
        public bool Success { get; set; }
        public bool HasError { get; set; }
        public List<Validation> Validations { get; set; }
        public Parameter Parameter { get; set; }
        public double HaghbimehKhales { get; set; }
        public double Maaliat { get; set; }
        public double Avarez { get; set; }
        public double Haghbimeh { get; set; }
        public string VahedPooli { get; set; }
        public List<HaghBimehDetailList> HaghBimehDetailList { get; set; }
        public List<int> TarhSodoorIDList { get; set; }
    }
    public class ResponseModel
    {
        public bool Success { get; set; }
        public bool HasError { get; set; }
        public List<Validation> Validations { get; set; }
        public List<HaghBimehList> HaghBimehList { get; set; }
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
}
