using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Insurance.EstelamSales.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Result> ResultData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = isSuccess ? Result.Set(responseModel) : null,
                ErrorList = isSuccess ? null: Result.GenerateErrorListItem(responseModel?.Validations)
            }.ToJson();
        }
    }

    public class Result
    {
        public string SystemType { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string PreviousInsuranceEndDate { get; set; }
        public string DiscountQualify { get; set; }
        public string LastInsuranceDamageStatus { get; set; }
        public string LastInsuranceDriverDamageStatus { get; set; }
        public string LastInsuranceDiscountPercent { get; set; }
        public string LastInsuranceDriverDiscountPercent { get; set; }
        public string LastInsuranceDiscountYears { get; set; }
        public string LastInsuranceDriverDiscountYears { get; set; }
        public string DiscountPercent { get; set; }
        public string DiscountYears { get; set; }
        public string DriverDiscountPercent { get; set; }
        public string DriverDiscountYears { get; set; }
        public string Template { get; set; }
        public string NetInsuranceCost { get; set; }
        public string Tax { get; set; }
        public string Toll { get; set; }
        public string InsuranceCost { get; set; }
        public string Currency { get; set; }
        public List<InsuranceCostDetail> InsuranceCostDetails { get; set; }
        public List<int> FinalIssuancePlanList { get; set; }
        public static List<Result> Set(ResponseModel responseModel)
        {
            
            return responseModel == null ? null : responseModel?.HaghBimehList?.Select(item => new Result
            {
                SystemType = item?.Parameter?.NoeSystem.ToString(),
                StartDate = item?.Parameter?.TarikhShoroo,
                EndDate = item?.Parameter?.TarikhPayan,
                DiscountQualify = item?.Parameter?.MashmoolTakhfif.ToString(),
                PreviousInsuranceEndDate = item?.Parameter?.TarikhSarresidGhabli.ToString(),
                LastInsuranceDamageStatus = item?.Parameter?.VaziatKhesaratSalesBGID.ToString(),
                LastInsuranceDriverDamageStatus = item?.Parameter?.VaziatKhesaratHavadesBGID.ToString(),
                LastInsuranceDiscountPercent = item?.Parameter?.DarsadTakhfifSalesBG.ToString(),
                LastInsuranceDriverDiscountPercent = item?.Parameter?.DarsadTakhfifHavadesBG.ToString(),
                LastInsuranceDiscountYears = item?.Parameter?.TedaadSaalSalesBG.ToString(),
                LastInsuranceDriverDiscountYears = item?.Parameter?.TedaadSaalHavadesBG.ToString(),
                DiscountPercent = item?.Parameter?.DarsadTakhfifSales.ToString(),
                DiscountYears = item?.Parameter?.TedaadSaalSales.ToString(),
                DriverDiscountPercent = item?.Parameter?.DarsadTakhfifHavades.ToString(),
                DriverDiscountYears = item?.Parameter?.TedaadSaalHavades.ToString(),
                Template = item?.Parameter?.Template.ToString(),
                NetInsuranceCost = item?.HaghbimehKhales.DoubleToNonExponential().ToString(),
                Tax = item?.Maaliat.DoubleToNonExponential().ToString(),
                Toll = item?.Avarez.DoubleToNonExponential().ToString(),
                InsuranceCost = item?.Haghbimeh.DoubleToNonExponential().ToString(),
                Currency = item?.VahedPooli?.ToString(),
                FinalIssuancePlanList = item?.TarhSodoorIDList,
                InsuranceCostDetails = item.HaghBimehDetailList?.Select(x => new InsuranceCostDetail
                {
                    Name = x.Naam,
                    Code = x.Code,
                    Priority = x.Olaviat.ToString(),
                    InsuranceCost = x.HaghBimeh.DoubleToNonExponential().ToString(),
                    NonRelative = x.HaghBimehGheyrNesbi.DoubleToNonExponential().ToString(),
                    Relative = x.HaghBimehNesbi.DoubleToNonExponential().ToString(),
                    Additional = x.HaghBimehEzafiBargashti.DoubleToNonExponential().ToString(),
                    WithTime = x.BaModdat.ToString(),
                }).ToList()
            }).ToList();
        }
        public static List<ErrorItem> GenerateErrorListItem(List<Validation> validations)
        {
            if (validations == null || validations?.Count == 0) return null;
            var errorList = new List<ErrorItem>();

            foreach (var validation in validations)
                errorList.Add(new ErrorItem { Code = 0, Desc = validation.Name, ParamPath = null, ParamName = null });
            return errorList;

        }
    }
    public class InsuranceCostDetail
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Priority { get; set; }
        public string InsuranceCost { get; set; }
        public string NonRelative { get; set; }
        public string Relative { get; set; }
        public string Additional { get; set; }
        public string WithTime { get; set; }
    }
}
