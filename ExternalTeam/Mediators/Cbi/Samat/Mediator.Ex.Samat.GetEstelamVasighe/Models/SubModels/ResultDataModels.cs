using Mediator.Ex.Samat.GetEstelamVasighe.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Samat.GetEstelamVasighe.Models.SubModels
{
    public class ResultData
    {
        public string BankCode { get; set; }

        public string DateEstlm { get; set; }

        public List<EstelamVasigheRowResult> EstelamVasigheRows { get; set; }

        public string RequestNum { get; set; }

        public string ShenaseEstlm { get; set; }

        public string ShenaseRes { get; set; }

        public string ShobeCode { get; set; }

        public static ResultData Set(ReturnValueResponse returnValue)
        {
            if (returnValue is null ||
               (
               returnValue.BankCode is null &&
               returnValue.DateEstlm is null &&
               (returnValue.EstelamVasigheRows?.EstelamVasigheRow is null || !returnValue.EstelamVasigheRows.EstelamVasigheRow.Any()) &&
               returnValue.RequestNum is null &&
               returnValue.ShenaseEstlm is null &&
               returnValue.ShenaseRes is null &&
               returnValue.ShobeCode is null
               ))
                return null;

            return new ResultData
            {
                BankCode = returnValue.BankCode?.ToNull(),
                DateEstlm = returnValue.DateEstlm?.ToNull(),
                EstelamVasigheRows = returnValue.EstelamVasigheRows?.EstelamVasigheRow != null && returnValue.EstelamVasigheRows.EstelamVasigheRow.Any() ? returnValue.EstelamVasigheRows.EstelamVasigheRow.Select(EstelamVasigheRowResult.Set).ToList() : null,
                RequestNum = returnValue.RequestNum?.ToNull(),
                ShenaseEstlm = returnValue.ShenaseEstlm?.ToNull(),
                ShenaseRes = returnValue.ShenaseRes?.ToNull(),
                ShobeCode = returnValue.ShobeCode?.ToNull()
            };
        }
    }
}
