using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Insurance.EstelamBadaneh.Models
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
                ResultData = isSuccess? Result.Set(responseModel):null,
                ErrorList = Result.GenerateErrorListItem(responseModel?.Validations)
            }.ToJson();
        }
    }

    public class Result
    {
        public string Premium { get; set; }
        public string Tax { get; set; }
        public string Complications { get; set; }
        public string AssuranceCost { get; set; }
        public string Currency { get; set; }
        public int[] IssuancePlanList { get; set; }
        public string[] PremiumDetails { get; set; }
        public Results Results { get; set; }
        

        public static List<Result> Set(ResponseModel responseModel)
        {
            return responseModel?.HaghBimehList?.Select(x => new Result
            {
                Premium = !string.IsNullOrEmpty(x.HaghbimehKhales)? x.HaghbimehKhales.DoubleToNonExponential().ToString():string.Empty,
                Tax = !string.IsNullOrEmpty(x.Maaliat) ? x.Maaliat.DoubleToNonExponential().ToString() : string.Empty,
                Complications = !string.IsNullOrEmpty(x.Avarez) ? x.Avarez.DoubleToNonExponential().ToString() : string.Empty,
                AssuranceCost = !string.IsNullOrEmpty(x.Haghbimeh) ? x.Haghbimeh.DoubleToNonExponential().ToString() : string.Empty,
                Currency = x.VahedPooli,
                IssuancePlanList = x.TarhSodoorIDList,
                PremiumDetails = x.HaghBimehDetailList,
                Results = new Results
                {
                    Template = x.parameter?.Template.ToString(),
                    SystemType = x.parameter?.NoeSystem,
                    StartDate = x.parameter?.TarikhShoroo,
                    EndDate = x.parameter?.TarikhPayan,
                    InsuranceType = x.parameter?.NoeBimehID,
                    AggreementCode = x.parameter?.MovafeghatNamehID,
                    IssuancePlanList = x.parameter?.TarhSodoorIDList,
                    TypeId = x.parameter?.TipID,
                    UsedType = x.parameter?.MoredEstefadehID,
                    Truck = x.parameter?.OtaghBarID,
                    PlaqueType = x.parameter?.NoePelakID,
                    ManufactoringYear = x.parameter?.SaleSakht,
                    ManufactoringCalenderType = x.parameter?.TaghvimSaleSakht,
                    ZeroKilometer = x.parameter?.SefrKiloometr,
                    BuyDate = x.parameter?.TarikhKharidKhodro,
                    DeliverDate = x.parameter?.TarikhTahvilKhodro,
                    VehicleValue = !string.IsNullOrEmpty(x.parameter?.ArzeshVasileh) ? x.parameter?.ArzeshVasileh.DoubleToNonExponential().ToString() : string.Empty ,
                    EquipmentValueEquipmentValue = x.parameter?.ArzeshYadak,
                    Feranchise = x.parameter?.FeranshizID,
                    NonDamagedDiscount = x.parameter?.TakhfifAdamKhesID,
                    MainCover = x.parameter?.PoosheshAsliID,
                    ExtraEquipment = x.parameter?.VasilehEzafiList?.Select(y => new ExtraEquipmentResult
                    {
                        ExtraEquipmentId = y.VasilehID,
                        Value = !string.IsNullOrEmpty(y.Arzesh) ? y.Arzesh.DoubleToNonExponential().ToString() : string.Empty,
                        Fabric = y.IsFabric,
                    }).ToList(),
                    SupplementaryCoverage = x.parameter?.PoosheshTakmiliList?.Select(y => new SupplementaryCoverageResult
                    {
                        SupplementaryCoverageId = y.PoosheshID,
                        SubjectOfDiscount = y.MashmoolTakhfif,
                        NonDamagedDiscountOfSupplementary = y.TakhfifAdamKhesID
                    }).ToList()
                }
            }).ToList();
        }

        public static List<ErrorItem> GenerateErrorListItem(List<Validation> validations )
        {
            if (validations == null || validations?.Count == 0) return null; 
            var errorList = new List<ErrorItem>();
            
                foreach (var validation in validations)
                errorList.Add(new ErrorItem { Code = 0, Desc = validation.Name, ParamPath = null, ParamName = null });
                return errorList;   

        }
    }

    public class Results
    {
        public string Template { get; set; }
        public string SystemType { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string InsuranceType { get; set; }
        public string AggreementCode { get; set; }
        public int[] IssuancePlanList { get; set; }
        public string TypeId { get; set; }
        public string UsedType { get; set; }
        public string Truck { get; set; }
        public string PlaqueType { get; set; }
        public string ManufactoringYear { get; set; }
        public string ManufactoringCalenderType { get; set; }
        public string ZeroKilometer { get; set; }
        public string BuyDate { get; set; }
        public string DeliverDate { get; set; }
        public string VehicleValue { get; set; }
        public string EquipmentValueEquipmentValue { get; set; }
        public string Feranchise { get; set; }
        public string NonDamagedDiscount { get; set; }
        public string MainCover { get; set; }
        public List<ExtraEquipmentResult> ExtraEquipment { get; set; }
        public List<SupplementaryCoverageResult> SupplementaryCoverage { get; set; }

    }

    public class ExtraEquipmentResult
    {
        public string ExtraEquipmentId { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public string Fabric { get; set; }
    }

    public class SupplementaryCoverageResult
    {
        public string NonDamagedDiscountOfSupplementary { get; set; }
        public string SubjectOfDiscount { get; set; }
        public string SupplementaryCoverageId { get; set; }
    }
}

