using Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;
namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResultModels
{
    public class ResultEdrses
    {
		public string CarGroupCode { get; set; }

		public string CountryCode { get; set; }

		public string DiscountBodyYearNumber { get; set; }

		public string DiscountFinancialYearNumber { get; set; }

		public string DiscountFinancialYearPercent { get; set; }

		public string DiscountLifeYearNumber { get; set; }

		public string DiscountLifeYearPercent { get; set; }

		public string DiscountPersonYearNumber { get; set; }

		public string DiscountPersonYearPercent { get; set; }

		public string SupplementaryNumber { get; set; }

		public string SupplementaryType { get; set; }

		public string MotorNumber { get; set; }

		public string Plaque { get; set; }

		public string ChasisNumber { get; set; }

		public string UsageCode { get; set; }

		public string VIN { get; set; }

		public string VehicleStandardCode { get; set; }

		public static List<ResultEdrses> Set(List<Edrses> data)
		{
			if (data == null)
				return null;
			var results = data.Select(e => new ResultEdrses
			{
				CarGroupCode = e.Edrs?.CarGrpCod,
				CountryCode = e.Edrs?.CntryCod,
				DiscountBodyYearNumber = e.Edrs?.DisBdnYrNum,
				DiscountFinancialYearNumber = e.Edrs?.DisFnYrNum,
				DiscountFinancialYearPercent = e.Edrs?.DisFnYrPrcnt,
				DiscountLifeYearNumber = e.Edrs?.DisLfYrNum,
				DiscountLifeYearPercent = e.Edrs?.DisLfYrPrcnt,
				DiscountPersonYearNumber = e.Edrs?.DisFnYrNum,
				DiscountPersonYearPercent = e.Edrs?.DisPrsnYrPrcnt,
				SupplementaryNumber = e.Edrs?.EdrsCmpDocNo,
				SupplementaryType = e.Edrs?.EdrsTyp,
				MotorNumber = e.Edrs?.Mtrnum,
				Plaque = e.Edrs?.Plk,
				ChasisNumber = e.Edrs?.ShsNam,
				UsageCode = e.Edrs?.UsgCod,
				VehicleStandardCode = e.Edrs?.VehSysCod,
				VIN = e.Edrs?.VIN
			}).ToList();
			return results;
		}
	}
}
