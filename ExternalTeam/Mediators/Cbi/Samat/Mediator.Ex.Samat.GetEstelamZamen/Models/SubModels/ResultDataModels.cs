using System.Linq;
using System.Collections.Generic;
using Mediator.Ex.Samat.GetEstelamZamen.Extensions;

namespace Mediator.Ex.Samat.GetEstelamZamen.Models.SubModels
{
    public class BaseResultData
    {
        public string CustomerType { get; set; }

        public string DateEstlm { get; set; }

        public string FName { get; set; }

        public string LName { get; set; }

        public string LegalId { get; set; }

        public string NationalCd { get; set; }

        public string ShenaseEstlm { get; set; }

        public string ShenaseRes { get; set; }
    }

    public class EsbResultData : BaseResultData
    {
        public List<EsbEstelamZamenRowResult> EstelamZamenRows { get; set; }

        public static EsbResultData Set(ReturnValueResponse returnValue)
        {
            if (returnValue is null ||
               (
               returnValue.CustomerType is null &&
               returnValue.DateEstlm is null &&
               (returnValue.EstelamZamenRows is null || !returnValue.EstelamZamenRows.EstelamZamenRow.Any()) &&
               returnValue.FName is null &&
               returnValue.LegalId is null &&
               returnValue.LName is null &&
               returnValue.NationalCd is null &&
               returnValue.ShenaseEstlm is null &&
               returnValue.ShenaseRes is null
               ))
                return null;

            return new EsbResultData
            {
                CustomerType = returnValue.CustomerType?.ToNull(),
                DateEstlm = returnValue.DateEstlm?.ToNull(),
                EstelamZamenRows = returnValue.EstelamZamenRows != null && returnValue.EstelamZamenRows.EstelamZamenRow.Any() ? returnValue.EstelamZamenRows.EstelamZamenRow.Select(EsbEstelamZamenRowResult.Set).ToList() : null,
                FName = returnValue.FName?.ToNull(),
                LegalId = returnValue.LegalId?.ToNull(),
                LName = returnValue.LName?.ToNull(),
                NationalCd = returnValue.NationalCd?.ToNull(),
                ShenaseEstlm = returnValue.ShenaseEstlm?.ToNull(),
                ShenaseRes = returnValue.ShenaseRes?.ToNull()
            };
        }
    }
}
