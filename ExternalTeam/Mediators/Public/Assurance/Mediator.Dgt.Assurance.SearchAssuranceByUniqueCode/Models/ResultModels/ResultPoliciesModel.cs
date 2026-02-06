using Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResultModels
{
    public class ResultPolicies
    {
        public string CarGroupCode { get; set; }

        public string CompanyName { get; set; }

        public string CompanyCode { get; set; }

        public string CountryCode { get; set; }

        public string DiscountFinancialYearNumber { get; set; }

        public string DiscountFinancialYearPercent { get; set; }

        public string DiscountLifeYearNumber { get; set; }

        public string DiscountLifeYearPercent { get; set; }

        public string DiscountPersonYearNumber { get; set; }

        public string DiscountPersonYearPercent { get; set; }

        public string DiscountBodyYearNumber { get; set; }

        public List<ResultEdrses> Supplements { get; set; }

        public string ForefeitDelayCost { get; set; }

        public string BeginDate { get; set; }

        public string EndDate { get; set; }

        public string IssueDate { get; set; }

        public string InsurerName { get; set; }

        public string LastCompanyDocumentNumber { get; set; }

        public string LastCompanyCode { get; set; }

        public List<ResultLosses> Losses { get; set; }

        public string MotorNumber { get; set; }

        public string NationalId { get; set; }

        public string UniqueCenteralInsuarnceCode { get; set; }

        public string Plaque { get; set; }

        public string ProduceDate { get; set; }

        public string PrintCompanyDocumentNumber { get; set; }

        public string ChasisNumber { get; set; }

        public string PolicyType { get; set; }

        public string UsageCode { get; set; }

        public string UsageName { get; set; }

        public string VIN { get; set; }

        public string VehicleName { get; set; }

        public string VehicleStandardCode { get; set; }

        public static List<ResultPolicies> Set(List<Policy> data)
        {
            if (data == null)
                return null;

            var results = data.Select(e => new ResultPolicies
            {
                CarGroupCode = e.CarGrpCod,
                CompanyCode = e.CmpCod,
                CompanyName = e.CmpNam,
                CountryCode = e.CntryCod,
                DiscountBodyYearNumber = e.DiscBdnYrNum,
                DiscountFinancialYearNumber = e.DisFnYrNum,
                DiscountFinancialYearPercent = e.DisFnYrPrcnt,
                DiscountLifeYearNumber = e.DisLfYrNum,
                DiscountLifeYearPercent = e.DisLfYrPrcnt,
                DiscountPersonYearNumber = e.DisPrsnYrNum,
                DiscountPersonYearPercent = e.DisPrsnYrPrcnt,
                Supplements = ResultEdrses.Set(e.Edrses),
                ForefeitDelayCost = e.FndCst,
                BeginDate = e.HBgnDte,
                EndDate = e.HEndDte,
                IssueDate = e.HIsuDte,
                InsurerName = e.InsNam,
                LastCompanyCode = e.LastCmpCod,
                LastCompanyDocumentNumber = e.LastCmpDocNo,
                Losses = ResultLosses.Set(e.Losses),
                MotorNumber = e.MtrNum,
                NationalId = e.NtnlId,
                UniqueCenteralInsuarnceCode = e.PlcyUnqCod,
                Plaque = e.Plk,
                ProduceDate = e.PrdDte,
                PrintCompanyDocumentNumber = e.PrntCmpDocNo,
                ChasisNumber = e.ShsNum,
                PolicyType = e.TypPlcy,
                UsageCode = e.UsgCod,
                UsageName = e.UsgNam,
                VehicleName = e.VehNam,
                VehicleStandardCode = e.VehSysCod,
                VIN = e.VIN
            }).ToList();
            return results;
        }
    }
}
