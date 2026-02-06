using System.Linq;
using System.Collections.Generic;
using Mediator.Ex.Samat.GetEstelamAsli.Extensions;

namespace Mediator.Ex.Samat.GetEstelamAsli.Models.SubModels
{
    public class BaseResultData
    {
        public string BadHesabiDate { get; set; }

        public string CustomerType { get; set; }

        public string DateEstlm { get; set; }

        public string FName { get; set; }

        public string LName { get; set; }

        public string LegalId { get; set; }

        public string NationalCd { get; set; }

        public string ShenaseEstlm { get; set; }

        public string ShenaseRes { get; set; }
    }

    public class ResultData : BaseResultData
    {
        public List<ResultEstelamAsli> EstelamAsliRows { get; set; }

        public string Country { get; set; }

        public static ResultData Set(ReturnValueResponse returnValueResponse)
        {
            if (returnValueResponse is null ||
               returnValueResponse.BadHesabiDate is null &&
               returnValueResponse.Country is null &&
               returnValueResponse.CustomerType is null &&
               returnValueResponse.DateEstlm is null &&
               (returnValueResponse.EstelamAsliRows is null || !returnValueResponse.EstelamAsliRows.EstelamAsliRow.Any()) &&
               returnValueResponse.FName is null &&
               returnValueResponse.LegalId is null &&
               returnValueResponse.LName is null &&
               returnValueResponse.NationalCd is null &&
               returnValueResponse.ShenaseEstlm is null &&
               returnValueResponse.ShenaseRes is null
               )
                return null;

            return new ResultData()
            {
                BadHesabiDate = returnValueResponse.BadHesabiDate?.ToNull(),
                Country = returnValueResponse.Country?.ToNull(),
                CustomerType = returnValueResponse.CustomerType?.ToNull(),
                DateEstlm = returnValueResponse.DateEstlm?.ToNull(),
                EstelamAsliRows = returnValueResponse.EstelamAsliRows?.EstelamAsliRow != null && returnValueResponse.EstelamAsliRows.EstelamAsliRow.Any() ? returnValueResponse.EstelamAsliRows.EstelamAsliRow.Select(ResultEstelamAsli.Set).ToList() : null,
                FName = returnValueResponse.FName?.ToNull(),
                LegalId = returnValueResponse.LegalId?.ToNull(),
                LName = returnValueResponse.LName?.ToNull(),
                NationalCd = returnValueResponse.NationalCd?.ToNull(),
                ShenaseEstlm = returnValueResponse.ShenaseEstlm?.ToNull(),
                ShenaseRes = returnValueResponse.ShenaseRes?.ToNull()
            };
        }
    }

    public class NewResultData : BaseResultData
    {
        public List<NewResultEstelamAsli> EstelamAsliRows { get; set; }

        public static NewResultData Set(ReturnValueResponse returnValueResponse)
        {
            if (returnValueResponse is null ||
               returnValueResponse.BadHesabiDate is null &&
               returnValueResponse.CustomerType is null &&
               returnValueResponse.DateEstlm is null &&
               (returnValueResponse.EstelamAsliRows is null || !returnValueResponse.EstelamAsliRows.EstelamAsliRow.Any()) &&
               returnValueResponse.FName is null &&
               returnValueResponse.LegalId is null &&
               returnValueResponse.LName is null &&
               returnValueResponse.NationalCd is null &&
               returnValueResponse.ShenaseEstlm is null &&
               returnValueResponse.ShenaseRes is null
               )
                return null;

            return new NewResultData()
            {
                BadHesabiDate = returnValueResponse.BadHesabiDate?.ToNull(),
                CustomerType = returnValueResponse.CustomerType?.ToNull(),
                DateEstlm = returnValueResponse.DateEstlm?.ToNull(),
                EstelamAsliRows = returnValueResponse.EstelamAsliRows?.EstelamAsliRow != null && returnValueResponse.EstelamAsliRows.EstelamAsliRow.Any() ? returnValueResponse.EstelamAsliRows.EstelamAsliRow.Select(NewResultEstelamAsli.Set).ToList() : null,
                FName = returnValueResponse.FName?.ToNull(),
                LegalId = returnValueResponse.LegalId?.ToNull(),
                LName = returnValueResponse.LName?.ToNull(),
                NationalCd = returnValueResponse.NationalCd?.ToNull(),
                ShenaseEstlm = returnValueResponse.ShenaseEstlm?.ToNull(),
                ShenaseRes = returnValueResponse.ShenaseRes?.ToNull()
            };
        }
    }
}
