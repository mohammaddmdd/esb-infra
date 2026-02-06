using Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResultModels
{
    public class ResultCheque
    {
        public ResultChequeRequirement Requirement { get; set; }

        public ResultChequeValue Value { get; set; }

        public static ResultCheque Create(ResponseCheque data)
        {
            if (data == null)
                return null;

            return new ResultCheque()
            {
                Requirement = ResultChequeRequirement.Create(data.Requirement),

                Value = ResultChequeValue.Create(data.Value),

            };
        }
    }
}
